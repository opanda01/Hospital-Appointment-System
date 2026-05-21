using System.Xml.Linq;

namespace Hastane_Randevu
{
    public partial class Form1 : Form
    {
        private readonly string xmlDosyaYolu = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "randevular.xml");

        private readonly Dictionary<string, List<string>> poliklinikDoktorlar = new()
        {
            { "Kardiyoloji",    new List<string> { "Dr. Ahmet Yılmaz", "Dr. Fatma Kaya" } },
            { "Nöroloji",       new List<string> { "Dr. Mehmet Demir", "Dr. Ayşe Çelik" } },
            { "Ortopedi",       new List<string> { "Dr. Ali Şahin",    "Dr. Zeynep Arslan" } },
            { "Göz Hastalıkları", new List<string> { "Dr. Hasan Öztürk", "Dr. Elif Koç" } },
            { "Dahiliye",       new List<string> { "Dr. Mustafa Aydın", "Dr. Selin Güneş" } },
        };

        public Form1()
        {
            InitializeComponent();
            XmlDosyaOlustur();
            PoliklinikleriYukle();
            SaatleriYukle();
            DataGridiYenile();
            SiraNoGuncelle();

            randevuAl.Click += RandevuAl_Click;
        }

        private void XmlDosyaOlustur()
        {
            if (!File.Exists(xmlDosyaYolu))
            {
                new XDocument(new XElement("Randevular")).Save(xmlDosyaYolu);
            }
        }

        private void PoliklinikleriYukle()
        {
            cmbPoliklinik.Items.Clear();
            foreach (var p in poliklinikDoktorlar.Keys)
                cmbPoliklinik.Items.Add(p);
            cmbPoliklinik.SelectedIndexChanged += CmbPoliklinik_SelectedIndexChanged;
        }

        private void SaatleriYukle()
        {
            cmbSaat.DrawMode = DrawMode.OwnerDrawFixed;
            cmbSaat.DrawItem += CmbSaat_DrawItem;

            cmbSaat.Items.Clear();
            var baslangic = new TimeSpan(8, 0, 0);
            var bitis     = new TimeSpan(17, 0, 0);
            for (var t = baslangic; t <= bitis; t = t.Add(TimeSpan.FromMinutes(10)))
                cmbSaat.Items.Add(t.ToString(@"hh\:mm"));
            cmbSaat.SelectedIndex = 0;
        }

        private void SaatleriGuncelle(string poliklinik, string doktor)
        {
            var doc = XDocument.Load(xmlDosyaYolu);
            var doluSaatler = doc.Root!.Elements("Randevu")
                .Where(r => (string)r.Element("Poliklinik")! == poliklinik &&
                            (string)r.Element("Doktor")!     == doktor)
                .Select(r => (string)r.Element("RandevuSaati")!)
                .ToHashSet();

            string? mevcutSecim = cmbSaat.SelectedItem?.ToString()
                                         ?.Replace(" (Dolu)", "");

            cmbSaat.Items.Clear();
            var baslangic = new TimeSpan(8, 0, 0);
            var bitis     = new TimeSpan(17, 0, 0);
            for (var t = baslangic; t <= bitis; t = t.Add(TimeSpan.FromMinutes(10)))
            {
                string saat = t.ToString(@"hh\:mm");
                cmbSaat.Items.Add(doluSaatler.Contains(saat) ? $"{saat} (Dolu)" : saat);
            }

            int hedefIndex = 0;
            for (int i = 0; i < cmbSaat.Items.Count; i++)
            {
                string item = cmbSaat.Items[i]!.ToString()!;
                if (item == mevcutSecim || item.StartsWith(mevcutSecim + " "))
                {
                    hedefIndex = i;
                    break;
                }
            }
            cmbSaat.SelectedIndex = hedefIndex;
        }

        private void CmbSaat_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            string text    = cmbSaat.Items[e.Index]!.ToString()!;
            bool   dolu    = text.EndsWith(" (Dolu)");
            bool   secili  = (e.State & DrawItemState.Selected) != 0;

            Color arkaplan = secili ? SystemColors.Highlight : SystemColors.Window;
            Color yazi     = dolu ? Color.Red : (secili ? SystemColors.HighlightText : SystemColors.WindowText);

            Font? olusturulanFont = dolu
                ? new Font(e.Font!, e.Font!.Style | FontStyle.Strikeout)
                : null;

            Font font = olusturulanFont ?? e.Font!;

            try
            {
                e.Graphics.FillRectangle(new SolidBrush(arkaplan), e.Bounds);
                e.Graphics.DrawString(text, font, new SolidBrush(yazi),
                    e.Bounds, StringFormat.GenericDefault);
            }
            finally
            {
                olusturulanFont?.Dispose();
            }
        }

        private void CmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoktor.Items.Clear();
            if (cmbPoliklinik.SelectedItem is string secilen &&
                poliklinikDoktorlar.TryGetValue(secilen, out var doktorlar))
            {
                foreach (var d in doktorlar)
                    cmbDoktor.Items.Add(d);
                if (cmbDoktor.Items.Count > 0)
                    cmbDoktor.SelectedIndex = 0;
            }
            cmbDoktor.SelectedIndexChanged += CmbDoktor_SelectedIndexChanged;
        }

        private void CmbDoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPoliklinik.SelectedItem is string poliklinik &&
                cmbDoktor.SelectedItem is string doktor)
                SaatleriGuncelle(poliklinik, doktor);
        }

        private int SonrakiId()
        {
            var doc = XDocument.Load(xmlDosyaYolu);
            var ids = doc.Root!
                         .Elements("Randevu")
                         .Select(r => (int?)r.Element("SiraNo"))
                         .Where(id => id.HasValue)
                         .Select(id => id!.Value)
                         .ToList();
            return ids.Count == 0 ? 1 : ids.Max() + 1;
        }

        private void SiraNoGuncelle()
        {
            lblSiraNo.Text = SonrakiId().ToString();
        }

        private void RandevuAl_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen adınızı ve soyadınızı giriniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbPoliklinik.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir poliklinik seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbDoktor.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir doktor seçiniz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenPoliklinik = cmbPoliklinik.SelectedItem.ToString()!;
            string secilenDoktor    = cmbDoktor.SelectedItem.ToString()!;
            string secilenSaatRaw   = cmbSaat.SelectedItem?.ToString() ?? "--";

            if (secilenSaatRaw.EndsWith(" (Dolu)"))
            {
                MessageBox.Show("Seçilen saat dolu. Lütfen müsait bir saat seçiniz.",
                    "Randevu Çakışması", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string secilenSaat = secilenSaatRaw;

            int yeniId = SonrakiId();

            var doc = XDocument.Load(xmlDosyaYolu);
            doc.Root!.Add(new XElement("Randevu",
                new XElement("SiraNo", yeniId),
                new XElement("Ad", txtAd.Text.Trim()),
                new XElement("Soyad", txtSoyad.Text.Trim()),
                new XElement("Poliklinik", secilenPoliklinik),
                new XElement("Doktor", secilenDoktor),
                new XElement("RandevuSaati", secilenSaat)
            ));
            doc.Save(xmlDosyaYolu);

            MessageBox.Show($"Randevunuz alındı!\nSıra Numaranız: {yeniId}",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            FormTemizle();
            DataGridiYenile();
            SiraNoGuncelle();
            SaatleriYukle();
        }

        private void DataGridiYenile()
        {
            var doc = XDocument.Load(xmlDosyaYolu);
            var liste = doc.Root!.Elements("Randevu").Select(r => new
            {
                SıraNo = (int)r.Element("SiraNo")!,
                Ad = (string)r.Element("Ad")!,
                Soyad = (string)r.Element("Soyad")!,
                Poliklinik = (string)r.Element("Poliklinik")!,
                Doktor = (string)r.Element("Doktor")!,
                RandevuSaati = (string)r.Element("RandevuSaati")!,
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        private void FormTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            cmbPoliklinik.SelectedIndex = -1;
            cmbDoktor.Items.Clear();
            cmbSaat.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

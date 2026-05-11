using System.Xml.Linq;

namespace Hastane_Randevu
{
    public partial class Form1 : Form
    {
        private readonly string xmlDosyaYolu = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "randevular.xml");

        // Poliklinik → Doktor eşleşmeleri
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

        // ── XML dosyası yoksa oluştur ──────────────────────────────────────────
        private void XmlDosyaOlustur()
        {
            if (!File.Exists(xmlDosyaYolu))
            {
                new XDocument(new XElement("Randevular")).Save(xmlDosyaYolu);
            }
        }

        // ── Poliklinikleri ComboBox'a yükle ───────────────────────────────────
        private void PoliklinikleriYukle()
        {
            cmbPoliklinik.Items.Clear();
            foreach (var p in poliklinikDoktorlar.Keys)
                cmbPoliklinik.Items.Add(p);
            cmbPoliklinik.SelectedIndexChanged += CmbPoliklinik_SelectedIndexChanged;
        }

        // ── 08:00 – 17:00 arası 10'ar dakikalık randevu saatlerini yükle ──────
        private void SaatleriYukle()
        {
            cmbSaat.Items.Clear();
            var baslangic = new TimeSpan(8, 0, 0);
            var bitis     = new TimeSpan(17, 0, 0);
            for (var t = baslangic; t <= bitis; t = t.Add(TimeSpan.FromMinutes(10)))
                cmbSaat.Items.Add(t.ToString(@"hh\:mm"));
            cmbSaat.SelectedIndex = 0;
        }

        // ── Poliklinik değişince doktorları filtrele ───────────────────────────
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
        }

        // ── Sonraki sıra numarasını hesapla ve göster ─────────────────────────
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

        // ── Randevu Al butonu ──────────────────────────────────────────────────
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

            int yeniId = SonrakiId();

            var doc = XDocument.Load(xmlDosyaYolu);
            doc.Root!.Add(new XElement("Randevu",
                new XElement("SiraNo",      yeniId),
                new XElement("Ad",          txtAd.Text.Trim()),
                new XElement("Soyad",       txtSoyad.Text.Trim()),
                new XElement("Poliklinik",  cmbPoliklinik.SelectedItem.ToString()),
                new XElement("Doktor",      cmbDoktor.SelectedItem.ToString()),
                new XElement("RandevuSaati", cmbSaat.SelectedItem?.ToString() ?? "--")
            ));
            doc.Save(xmlDosyaYolu);

            MessageBox.Show($"Randevunuz alındı!\nSıra Numaranız: {yeniId}",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            FormTemizle();
            DataGridiYenile();
            SiraNoGuncelle();
        }

        // ── DataGridView'i XML'den doldur ──────────────────────────────────────
        private void DataGridiYenile()
        {
            var doc = XDocument.Load(xmlDosyaYolu);
            var liste = doc.Root!.Elements("Randevu").Select(r => new
            {
                SıraNo        = (int)r.Element("SiraNo")!,
                Ad            = (string)r.Element("Ad")!,
                Soyad         = (string)r.Element("Soyad")!,
                Poliklinik    = (string)r.Element("Poliklinik")!,
                Doktor        = (string)r.Element("Doktor")!,
                RandevuSaati  = (string)r.Element("RandevuSaati")!,
            }).ToList();

            dataGridView1.DataSource = liste;
        }

        // ── Formu temizle ─────────────────────────────────────────────────────
        private void FormTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            cmbPoliklinik.SelectedIndex = -1;
            cmbDoktor.Items.Clear();
            cmbSaat.SelectedIndex = 0;
        }

        // ── Designer tarafından bağlanan olaylar ──────────────────────────────
        private void label1_Click(object sender, EventArgs e) { }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}

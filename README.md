# Hospital Appointment System

A desktop application built with C# and Windows Forms (.NET 8) that allows patients to schedule hospital appointments. Appointment data is persisted locally using XML.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Running the Application](#running-the-application)
- [Usage](#usage)
- [Data Storage](#data-storage)
- [Screenshots](#screenshots)
- [Author](#author)

---

## Overview

The Hospital Appointment System is a Windows Forms desktop application designed to streamline the process of booking outpatient clinic appointments. Patients can enter their personal information, select a clinic and a doctor, choose an available time slot, and receive a unique queue number. All records are stored persistently in a structured XML file.

This project was developed as a practical exercise in C# application development, covering UI design, event-driven programming, and file-based data persistence.

---

## Features

- Patient registration with first name and last name input
- Clinic selection via dropdown menu (ComboBox)
- Doctor selection dynamically filtered based on the chosen clinic
- Appointment time selection from predefined 10-minute interval slots (08:00 - 17:00)
- Automatic sequential queue number assignment per appointment
- Persistent storage of all appointments in a local XML file
- Real-time display of all existing appointments in a data grid
- Input validation with informative warning messages
- Form reset after each successful appointment submission

---

## Technology Stack

| Layer | Technology |
|---|---|
| Language | C# 12.0 |
| Framework | .NET 8 |
| UI | Windows Forms (WinForms) |
| Data Storage | XML via System.Xml.Linq (LINQ to XML) |
| IDE | Visual Studio 2022 |

---

## Project Structure

```
Hastane_Randevu/
??? Form1.cs                  # Main form logic and event handlers
??? Form1.Designer.cs         # Auto-generated UI layout code
??? Form1.resx                # Form resource file
??? Program.cs                # Application entry point
??? Hastane_Randevu.csproj    # Project configuration file
??? randevular.xml            # Auto-generated appointment data file (runtime)
```

---

## Getting Started

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the **.NET Desktop Development** workload installed
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

### Installation

1. Clone the repository:

```
git clone https://github.com/opanda01/Hospital-Appointment-System.git
```

2. Open the solution in Visual Studio 2022:

```
File > Open > Project/Solution > Hastane_Randevu.sln
```

3. Build the solution:

```
Build > Build Solution  (Ctrl + Shift + B)
```

### Running the Application

Press **F5** in Visual Studio to build and run the application, or use:

```
Debug > Start Debugging
```

The application can also be run directly from the compiled output:

```
Hastane_Randevu\bin\Debug\net8.0-windows\Hastane_Randevu.exe
```

---

## Usage

1. Enter your **first name** and **last name** in the corresponding fields.
2. Select a **clinic** from the dropdown list. The doctor list will automatically update based on your selection.
3. Select a **doctor** from the filtered dropdown.
4. Choose an **appointment time** from the available 10-minute interval slots between 08:00 and 17:00.
5. Click the **"Randevu Al"** (Book Appointment) button.
6. A confirmation dialog will display your assigned queue number.
7. The appointment table at the top of the screen will refresh to include your new record.

---

## Data Storage

Appointments are saved to a file named `randevular.xml`, automatically created in the application's output directory on first run. Each record is stored as a structured XML element:

```xml
<Randevular>
  <Randevu>
    <SiraNo>1</SiraNo>
    <Ad>John</Ad>
    <Soyad>Doe</Soyad>
    <Poliklinik>Kardiyoloji</Poliklinik>
    <Doktor>Dr. Ahmet Yilmaz</Doktor>
    <RandevuSaati>09:30</RandevuSaati>
  </Randevu>
</Randevular>
```

Queue numbers are assigned by reading the highest existing ID in the XML file and incrementing by one, ensuring uniqueness across sessions.

---

## Screenshots

> Screenshots can be added here after the application is run for the first time.

---

## Author

Developed by [opanda01](https://github.com/opanda01)

This project was created as part of a software development internship application to demonstrate practical skills in C# desktop application development, UI design, and data persistence.

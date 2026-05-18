# 🧮 KalkulatorApp

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge&logo=csharp)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge&logo=windows)
![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)

> Kalkulator desktop modern dengan tampilan elegan dark mode,
> dibangun menggunakan C# WinForms — simpel, cepat, dan ringan.

---

## ✨ Fitur Unggulan

- 🌑 **Dark Mode Elegan** — Tampilan modern ala iOS Calculator yang nyaman di mata
- ⚡ **Ringan & Cepat** — Tidak membutuhkan instalasi berat, langsung jalan
- ⌨️ **Keyboard Support** — Bisa dipakai full keyboard, tidak harus klik tombol
- 🔢 **Operasi Lengkap** — Penjumlahan, pengurangan, perkalian, pembagian, persen
- 📐 **Tampilan Responsif** — Font angka otomatis menyesuaikan panjang hasil
- 🛡️ **Error Handling** — Tidak crash saat dibagi 0, tampil pesan yang jelas
- 🎨 **Tombol Membulat** — Desain tombol modern dengan efek hover & klik

---

## 📸 Preview

*Tampilan aplikasi saat minimal size*

![demo_with_minimalSize](docs/images/demo_with_minimalSize.png)

---

## 🚀 Cara Menjalankan

### Prasyarat
- Windows 10 / 11
- [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (untuk development)

### Langkah-langkah

```bash
# 1. Clone repository ini
git clone https://github.com/username/KalkulatorApp.git

# 2. Masuk ke folder project
cd KalkulatorApp

# 3. Build project
dotnet build

# 4. Jalankan aplikasi
dotnet run
```

Atau buka file `KalkulatorApp.sln` langsung di **Visual Studio**, lalu tekan **F5**.

---

## ⌨️ Shortcut Keyboard

| Tombol | Fungsi |
|---|---|
| `0` – `9` | Input angka |
| `+` `-` `*` `/` | Operator hitung |
| `Enter` | Sama dengan tombol `=` |
| `Escape` | Clear / AC |
| `Backspace` | Hapus angka terakhir |
| `.` | Input desimal |

---

## 🗂️ Struktur Project

```
KalkulatorApp/
├── 📄 Program.cs            # Entry point aplikasi
├── 📄 Form1.cs              # UI & logika tampilan
├── 📄 Form1.Designer.cs     # Konfigurasi form
├── 📄 CalculatorLogic.cs    # Logika perhitungan
└── 📁 public/
    └── 📁 icon/
        └── 🖼️ logo.ico      # Icon aplikasi
```

---

## 🛠️ Dibangun Dengan

| Teknologi | Kegunaan |
|---|---|
| **C# .NET 8.0** | Bahasa pemrograman utama |
| **Windows Forms** | Framework UI desktop |
| **GDI+** | Rendering tombol membulat |
| **WinAPI (Gdi32)** | Region tombol custom |

---

## 📌 Roadmap

- [x] Operasi dasar (+, −, ×, ÷)
- [x] Dark mode
- [x] Keyboard support
- [x] Error handling
- [ ] Mode ilmiah (sin, cos, log)
- [ ] Riwayat kalkulasi
- [ ] Theme switcher terang/gelap
- [ ] Kalkulator mata uang

---

## 👨‍💻 Developer

Dibuat dengan ❤️ oleh **[Nama Kamu]**

[![GitHub](https://img.shields.io/badge/GitHub-Follow-181717?style=for-the-badge&logo=github)](https://github.com/username)

---

## 📄 Lisensi

Project ini menggunakan lisensi **MIT** —
bebas digunakan, dimodifikasi, dan didistribusikan.

---

<p align="center">
  Kalau project ini bermanfaat, jangan lupa kasih ⭐ ya!
</p>
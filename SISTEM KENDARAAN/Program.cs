using System;
using System.Collections.Generic;

namespace SistemKendaraan
{
    // =============================================
    // KELAS DASAR: Kendaraan
    // =============================================
    class Kendaraan
    {
        public string Nama { get; set; }
        public int Kecepatan { get; set; }

        public Kendaraan(string nama, int kecepatan)
        {
            Nama = nama;
            Kecepatan = kecepatan;
        }

        public virtual void Bergerak()
        {
            Console.WriteLine($"[Kendaraan] {Nama} sedang bergerak dengan kecepatan {Kecepatan} km/h.");
        }

        public virtual void InfoKendaraan()
        {
            Console.WriteLine($"  Nama       : {Nama}");
            Console.WriteLine($"  Kecepatan  : {Kecepatan} km/h");
        }
    }

    // =============================================
    // KELAS DARAT (turunan Kendaraan)
    // =============================================
    class Darat : Kendaraan
    {
        public int JumlahRoda { get; set; }

        public Darat(string nama, int kecepatan, int jumlahRoda)
            : base(nama, kecepatan)
        {
            JumlahRoda = jumlahRoda;
        }

        public void HitungRoda()
        {
            Console.WriteLine($"[Darat] {Nama} memiliki {JumlahRoda} roda.");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Darat] {Nama} melaju di jalan darat dengan kecepatan {Kecepatan} km/h.");
        }

        public override void InfoKendaraan()
        {
            base.InfoKendaraan();
            Console.WriteLine($"  Jumlah Roda: {JumlahRoda}");
        }
    }

    // =============================================
    // KELAS AIR (turunan Kendaraan)
    // =============================================
    class Air : Kendaraan
    {
        public string JenisAir { get; set; }

        public Air(string nama, int kecepatan, string jenisAir)
            : base(nama, kecepatan)
        {
            JenisAir = jenisAir;
        }

        public void CekKondisiAir()
        {
            Console.WriteLine($"[Air] {Nama} beroperasi di perairan {JenisAir}. Kondisi air aman.");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Air] {Nama} melaju di {JenisAir} dengan kecepatan {Kecepatan} knot.");
        }

        public override void InfoKendaraan()
        {
            base.InfoKendaraan();
            Console.WriteLine($"  Jenis Air  : {JenisAir}");
        }
    }

    // =============================================
    // KELAS MOBIL (turunan Darat)
    // =============================================
    class Mobil : Darat
    {
        public Mobil(string nama, int kecepatan)
            : base(nama, kecepatan, 4) { }

        public void Klakson()
        {
            Console.WriteLine($"[Mobil] {Nama}: BEEP BEEP!");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Mobil] {Nama} melaju kencang di jalanan dengan kecepatan {Kecepatan} km/h!");
        }

        public override void InfoKendaraan()
        {
            Console.WriteLine("  --- Info Mobil ---");
            base.InfoKendaraan();
        }
    }

    // =============================================
    // KELAS MOTOR (turunan Darat)
    // =============================================
    class Motor : Darat
    {
        public Motor(string nama, int kecepatan)
            : base(nama, kecepatan, 2) { }

        public void GasPol()
        {
            Console.WriteLine($"[Motor] {Nama}: VROOOOM! Gas pol sampai {Kecepatan} km/h!");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Motor] {Nama} melibas jalanan dengan kecepatan {Kecepatan} km/h!");
        }

        public override void InfoKendaraan()
        {
            Console.WriteLine("  --- Info Motor ---");
            base.InfoKendaraan();
        }
    }

    // =============================================
    // KELAS KAPAL (turunan Air)
    // =============================================
    class Kapal : Air
    {
        public Kapal(string nama, int kecepatan, string jenisAir)
            : base(nama, kecepatan, jenisAir) { }

        public void Berlayar()
        {
            Console.WriteLine($"[Kapal] {Nama} berlayar megah membelah {JenisAir}!");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Kapal] {Nama} berlayar di {JenisAir} dengan kecepatan {Kecepatan} knot!");
        }

        public override void InfoKendaraan()
        {
            Console.WriteLine("  --- Info Kapal ---");
            base.InfoKendaraan();
        }
    }

    // =============================================
    // KELAS PERAHU (turunan Air)
    // =============================================
    class Perahu : Air
    {
        public Perahu(string nama, int kecepatan, string jenisAir)
            : base(nama, kecepatan, jenisAir) { }

        public void Dayung()
        {
            Console.WriteLine($"[Perahu] {Nama} didayung perlahan di {JenisAir}. Splash! Splash!");
        }

        public override void Bergerak()
        {
            Console.WriteLine($"[Perahu] {Nama} meluncur pelan di {JenisAir} dengan kecepatan {Kecepatan} knot.");
        }

        public override void InfoKendaraan()
        {
            Console.WriteLine("  --- Info Perahu ---");
            base.InfoKendaraan();
        }
    }

    // =============================================
    // KELAS GARASI
    // =============================================
    class Garasi
    {
        private List<Kendaraan> daftarKendaraan = new List<Kendaraan>();

        public void TambahKendaraan(Kendaraan kendaraan)
        {
            daftarKendaraan.Add(kendaraan);
            Console.WriteLine($"  >> {kendaraan.Nama} berhasil ditambahkan ke garasi.");
        }

        public void DaftarKendaraan()
        {
            Console.WriteLine($"\n  Total kendaraan di garasi: {daftarKendaraan.Count}");
            Console.WriteLine("  ==========================================");
            foreach (var k in daftarKendaraan)
            {
                k.InfoKendaraan();
                Console.WriteLine("  ------------------------------------------");
            }
        }
    }

    // =============================================
    // MAIN PROGRAM
    // =============================================
    class Program
    {
        static void Separator(string judul)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine($"  {judul}");
            Console.WriteLine("==========================================");
        }

        static void Main(string[] args)
        {
            // a. Buat objek garasi
            Garasi garasi = new Garasi();

            // b. Buat beberapa objek kendaraan
            Mobil mobil = new Mobil("Toyota Avanza", 120);
            Motor motor = new Motor("Honda CBR", 150);
            Kapal kapal = new Kapal("KM Borokotok", 25, "laut");
            Perahu perahu = new Perahu("Perahu Pekok", 8, "sungai");

            // c. Tambahkan ke garasi
            Separator("MENAMBAHKAN KENDARAAN KE GARASI");
            garasi.TambahKendaraan(mobil);
            garasi.TambahKendaraan(motor);
            garasi.TambahKendaraan(kapal);
            garasi.TambahKendaraan(perahu);

            // d. Tampilkan semua data
            Separator("DAFTAR SEMUA KENDARAAN DI GARASI");
            garasi.DaftarKendaraan();

            // e. Demonstrasikan polymorphism
            Separator("DEMONSTRASI POLYMORPHISM");
            Kendaraan k1 = mobil;
            Kendaraan k2 = motor;
            Kendaraan k3 = kapal;
            Kendaraan k4 = perahu;
            k1.Bergerak();
            k2.Bergerak();
            k3.Bergerak();
            k4.Bergerak();

            // f. Panggil method khusus
            Separator("METHOD KHUSUS");
            mobil.Klakson();
            motor.GasPol();
            kapal.Berlayar();
            perahu.Dayung();

        }
    }
}


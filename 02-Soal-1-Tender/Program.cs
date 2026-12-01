using System;

namespace TenderBangunan
{
    // ===================== CLASS INDUK =====================
    class Bangun
    {
        private double panjang;      // private  = enkapsulasi
        private double lebar;        // private  = enkapsulasi
        protected double jariJari;   // protected = dipakai class turunan

        // ---- enkapsulasi: data private hanya boleh diisi lewat method ----
        public void IsiPanjang(double p)
        {
            panjang = p;
        }

        public void IsiLebar(double l)
        {
            lebar = l;
        }

        public void IsiJariJari(double j)
        {
            jariJari = j;
        }

        public double AmbilPanjang()
        {
            return panjang;
        }

        public double AmbilLebar()
        {
            return lebar;
        }

        // ---- 2 method yang mengandung polimorfisme ----
        public virtual double Luas()
        {
            return panjang * lebar;
        }

        public virtual double Volume()
        {
            return 0;
        }
    }

    // ===================== TURUNAN LUAS =====================
    class Persegi : Bangun
    {
        public override double Luas()
        {
            return AmbilPanjang() * AmbilLebar();
        }
    }

    class LayangLayang : Bangun
    {
        public override double Luas()
        {
            return (AmbilPanjang() * AmbilLebar()) / 2;
        }
    }

    class Lingkaran : Bangun
    {
        public override double Luas()
        {
            return 3.14 * jariJari * jariJari;
        }
    }

    // ===================== TURUNAN VOLUME =====================
    class Balok : Bangun
    {
        private double tinggi;

        public void IsiTinggi(double t)
        {
            tinggi = t;
        }

        public override double Volume()
        {
            return AmbilPanjang() * AmbilLebar() * tinggi;
        }
    }

    class Kubus : Bangun
    {
        public override double Volume()
        {
            return AmbilPanjang() * AmbilPanjang() * AmbilPanjang();
        }
    }

    class PrismaSegiLima : Bangun
    {
        private double sisi;
        private double tinggi;

        public void IsiSisi(double s)
        {
            sisi = s;
        }

        public void IsiTinggi(double t)
        {
            tinggi = t;
        }

        public override double Luas()
        {
            // luas alas segi lima = 1.72 x sisi x sisi
            return 1.72 * sisi * sisi;
        }

        public override double Volume()
        {
            return Luas() * tinggi;
        }
    }

    // ===================== PROGRAM UTAMA =====================
    class Program
    {
        static void Main(string[] args)
        {
            int pilihan = 0;

            do
            {
                Console.Clear();
                Garis();
                Console.WriteLine("APLIKASI PERHITUNGAN TENDER BANGUNAN");
                Garis();
                Console.WriteLine("Jenis Tender :");
                Console.WriteLine("1. Tender Bentuk Luas Bangunan");
                Console.WriteLine("2. Tender Bentuk Volume Bangunan");
                Console.WriteLine("3. Keluar");
                Console.Write("Masukan Pilihan Anda : ");

                if (int.TryParse(Console.ReadLine(), out pilihan) == false)
                {
                    pilihan = 0;
                }

                switch (pilihan)
                {
                    case 1:
                        MenuLuas();
                        break;
                    case 2:
                        MenuVolume();
                        break;
                    case 3:
                        Console.WriteLine("Terima kasih...");
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak tersedia, silahkan ulangi!");
                        Console.ReadLine();
                        break;
                }
            }
            while (pilihan != 3);
        }

        // ---------------- menu luas bangunan ----------------
        static void MenuLuas()
        {
            int pilih = 0;

            Console.Clear();
            Garis();
            Console.WriteLine("1. Persegi");
            Console.WriteLine("2. Layang-layang");
            Console.WriteLine("3. Lingkaran");
            Garis();
            Console.Write("Masukan pilihan anda : ");

            if (int.TryParse(Console.ReadLine(), out pilih) == false)
            {
                pilih = 0;
            }

            // polimorfisme: variabel induk diisi objek turunan
            Bangun bangun = null;

            if (pilih == 1)
            {
                bangun = new Persegi();
                Console.WriteLine("Anda memilih persegi panjang");
                bangun.IsiPanjang(InputAngka("Masukan Panjang : "));
                bangun.IsiLebar(InputAngka("Masukan Lebar   : "));
            }
            else if (pilih == 2)
            {
                bangun = new LayangLayang();
                Console.WriteLine("Anda memilih layang-layang");
                bangun.IsiPanjang(InputAngka("Masukan Diagonal 1 : "));
                bangun.IsiLebar(InputAngka("Masukan Diagonal 2 : "));
            }
            else if (pilih == 3)
            {
                bangun = new Lingkaran();
                Console.WriteLine("Anda memilih lingkaran");
                bangun.IsiJariJari(InputAngka("Masukan Jari-jari : "));
            }
            else
            {
                Console.WriteLine("Pilihan tidak tersedia, silahkan ulangi!");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Luas Bangunnya adalah " + bangun.Luas());
            Console.ReadLine();
        }

        // ---------------- menu volume bangunan ----------------
        static void MenuVolume()
        {
            int pilih = 0;

            Console.Clear();
            Garis();
            Console.WriteLine("1. Balok");
            Console.WriteLine("2. Kubus");
            Console.WriteLine("3. Prisma segi lima");
            Garis();
            Console.Write("Masukan pilihan anda : ");

            if (int.TryParse(Console.ReadLine(), out pilih) == false)
            {
                pilih = 0;
            }

            Bangun bangun = null;

            if (pilih == 1)
            {
                bangun = new Balok();
                Console.WriteLine("Anda memilih Balok");
                bangun.IsiPanjang(InputAngka("Masukan Panjang : "));
                bangun.IsiLebar(InputAngka("Masukan Lebar   : "));
                ((Balok)bangun).IsiTinggi(InputAngka("Masukan Tinggi  : "));
            }
            else if (pilih == 2)
            {
                bangun = new Kubus();
                Console.WriteLine("Anda memilih Kubus");
                double sisi = InputAngka("Masukan Sisi    : ");
                bangun.IsiPanjang(sisi);
                bangun.IsiLebar(sisi);
            }
            else if (pilih == 3)
            {
                bangun = new PrismaSegiLima();
                Console.WriteLine("Anda memilih Prisma segi lima");
                ((PrismaSegiLima)bangun).IsiSisi(InputAngka("Masukan Sisi    : "));
                ((PrismaSegiLima)bangun).IsiTinggi(InputAngka("Masukan Tinggi  : "));
            }
            else
            {
                Console.WriteLine("Pilihan tidak tersedia, silahkan ulangi!");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Volume Bangunnya adalah " + bangun.Volume());
            Console.ReadLine();
        }

        // ---------------- validasi input angka ----------------
        static double InputAngka(string pesan)
        {
            double nilai;

            Console.Write(pesan);

            while (double.TryParse(Console.ReadLine(), out nilai) == false)
            {
                Console.Write("Input harus berupa angka, ulangi : ");
            }

            return nilai;
        }

        static void Garis()
        {
            Console.WriteLine("===========================");
        }
    }
}

using System;

namespace BELAJAR{

    class bangun{
        private double panjang;
        private double lebar;
        protected double jarijari;

        public void isipanjang(double p){
            panjang = p;
        }

        public void ilebar(double l){
            lebar = l;
        }public void ijari(double j){
            jarijari = j;
        }public double apanjang() {
            return panjang;
        }public double alebar(){
            return lebar;
        }public virtual double luas(){
            return panjang * lebar;
        }public virtual double volume(){
            return 0;
        }
    } class persegi : bangun {
        public override double luas(){
            return apanjang() * alebar();
        }
    } class layang : bangun{
        public override double luas(){
            return (apanjang() * alebar()) / 2;
        }
    } class lingkaran : bangun{
        public override double luas(){
            return 3.14 * jarijari * jarijari;
        }

    } class balok : bangun {
        private double tinggi;
        
        public void itinggi(double t){
            tinggi = t;
        }
        public override double volume(){
            return apanjang() * alebar() * tinggi;
        }a
    } class kubuss : bangun {
        public override double volume() {
            return apanjang() * apanjang() * apanjang();
        }
    } class prismasegilima : bangun{
        private double sisi;
        private double tinggi;

        public void isisisi(double s){
            sisi = s;
        }

        public void itinggi(double t){
            tinggi = t;
        }

        public override double luas(){
            return 1.72 * sisi * sisi;
        }public override double volume(){

            return luas() * tinggi;
        }
    } class program[
        static void Main(string[ args]){
            int pilihan = 0;
do
{
    Console.Clear();

    Console.WriteLine("APLIKASI PERHITUNGAN TENDER BANGUNAN");
    Console.WriteLine("1. Tender Bentuk Luas Bangunan");
    Console.WriteLine("2. Tender Bentuk Volume Bangunan");
    Console.WriteLine("3. Keluar");

    Console.Write("Masukan pilihan : ");
    if (int.TryParse(Console.ReadLine(), out pilihan) == false){
        pilihan = 0;
    } switch (pilihan){
        case 1: 
        mluas();
        break;

        case 2:
        mvolume();
        break;

        case 3:
        Console.WriteLine("terimakasih");
        break;

        default:
        Console.WriteLine("Pilihan tidak tersedia");
        Console.ReadLine();
        break;
    }

}
while (pilihan != 3);
        }
    ]
}
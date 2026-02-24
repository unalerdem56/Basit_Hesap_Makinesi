using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basit_Hesap_Makinesi
{
    internal class Menu
    {
        public static object Topla { get; private set; }

        public static void Islemler(ConsoleKey key) 
        {
            switch (key)
            {
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                    Toplama("Toplama işlemi seçildi.");
                    break;
                case ConsoleKey.NumPad2:
                case ConsoleKey.D2:
                    Cıkar("Çıkarma işlemi seçildi.");
                    break;
                case ConsoleKey.NumPad3:
                case ConsoleKey.D3:
                    Carp("Çarpma İşlemi Seçildi.");
                    break;
                case ConsoleKey.NumPad4:
                case ConsoleKey.D4:
                    Bol("Bölme İşlemi Seçildi.");
                    break;

            }
        }

        private static void Toplama(string v)
        {
            BaslikYazdir(v);
            Console.Write("Birinci sayıyı giriniz: ");
            double sayi1 = double.Parse(Console.ReadLine());
            Console.Write("İkinci sayıyı giriniz: ");
            double sayi2 = double.Parse(Console.ReadLine());
            double sonuc = sayi1 + sayi2;
            Console.WriteLine("Sonuç:" + sonuc);
            AnaMenuDon("Toplama işlemi tamamlandı.");
        }

        private static void Bol(string v)
        {
            BaslikYazdir(v);
            Console.Write("Birinci sayıyı giriniz: ");
            double sayi1=double.Parse(Console.ReadLine());
            Console.Write("İkinci sayıyı giriniz: ");
            double sayi2=double.Parse(Console.ReadLine());
            double sonuc=sayi1 / sayi2;
            Console.WriteLine("Sonuç:"+sonuc);
            AnaMenuDon("Bölme işlemi tamamlandı.");
        }

        private static void Carp(string v)
        {
            BaslikYazdir(v);
            Console.Write("Birinci sayıyı giriniz: ");
            double sayi1=double.Parse(Console.ReadLine());
            Console.Write("İkinci sayıyı giriniz: ");
            double sayi2=double.Parse(Console.ReadLine());
            double sonuc=sayi1 * sayi2;
            Console.WriteLine("Sonuç:"+sonuc);
            AnaMenuDon("Çarpma işlemi tamamlandı.");

        }

        private static void Cıkar(string v)
        {
            BaslikYazdir(v);
            Console.Write("Birinci sayıyı giriniz: ");
            double sayi1=double.Parse(Console.ReadLine());
            Console.Write("İkinci sayıyı giriniz: ");
            double sayi2=double.Parse(Console.ReadLine());
            double sonuc=sayi1 - sayi2;
            Console.WriteLine("Sonuç:"+sonuc);
            AnaMenuDon("Çıkarma işlemi tamamlandı.");
        }

       




        private static void BaslikYazdir(string v)
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(v);
            Console.WriteLine("-----------------------");

        }
        private static void AnaMenuDon(string v)
        {
            Console.WriteLine();
            Console.WriteLine(v);
            Console.WriteLine("Ana Menuye Dönmek İçin Bir Tuşa Basınız");
            Console.ReadKey();
        }
    }
}

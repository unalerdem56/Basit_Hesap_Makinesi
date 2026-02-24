namespace Basit_Hesap_Makinesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleKey cevap;
            do
            {
                Console.Clear();
                Console.WriteLine("Basit Hesap Makinesi");
                Console.WriteLine("----------------------- ");
                Console.WriteLine("1-Topla");
                Console.WriteLine("2-Çıkar");
                Console.WriteLine("3-Çarp");
                Console.WriteLine("4-Böl");
                Console.WriteLine("0-Çıkış");
                Console.Write("Seçiminiz: ");
                
                cevap = Console.ReadKey().Key;
                Menu.Islemler(cevap);
            }
            while (cevap != ConsoleKey.NumPad0 && cevap != ConsoleKey.D0);
            Console.WriteLine("Çıkış yapılıyor...");
            Console.WriteLine("Teşekkürler!");

        }
    }
}

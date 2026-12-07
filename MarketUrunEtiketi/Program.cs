using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketUrunEtiketi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Ürün Adı: ");
            string urunAdi = Console.ReadLine();

            Console.WriteLine("Ürün Kodunu Giriniz: ");
            int urunKodu =int.Parse(Console.ReadLine());

            Console.WriteLine("Ürün Katagorisini Giriniz: ");
            char urunKatagorisi = char.Parse(Console.ReadLine());

            Console.WriteLine("Ürün Fiyatını Giriniz: ");
            decimal urunFiyati = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Ürün Ağırlığı : " );
            double urunAgirligi = double.Parse(Console.ReadLine());

            Console.WriteLine("Stok Adedi: " );
            int stokAdedi = int.Parse(Console.ReadLine());

            Console.WriteLine("Satışa Açık MI? (true/false) ");
            bool satisAcikMi = bool.Parse(Console.ReadLine());

            Console.WriteLine(" ===== ÜRÜN ETİKETİ =====  ");
            Console.WriteLine();

            Console.WriteLine("Ürün Adı: " + urunAdi);
            Console.WriteLine("Ürün Kodu: " + urunKodu);
            Console.WriteLine("Ürün Katagorisi: " + urunKatagorisi);
            Console.WriteLine("Ürün Fiyatı: " + urunFiyati);
            Console.WriteLine("Ürün Ağırlığı: " + urunAgirligi);
            Console.WriteLine("Stok Adedi: " + stokAdedi);
            Console.WriteLine("Satışa Açık Mı? = " + satisAcikMi);
            Console.WriteLine();
            Console.WriteLine("==============================");




            Console.ReadLine();

        }
    }
}

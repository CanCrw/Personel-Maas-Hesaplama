using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Personel_maaş_hesaplama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int fazlaMesaiParası = 250;
            Console.Write("Adınızı Girin : ");
            string ad = Console.ReadLine();
            
            Console.Write("Aylık maaşınızı girin : ");
            int maas = Convert.ToInt32(Console.ReadLine());
           
            Console.Write("Bu ay kaç saat fazla measi yaptınız  : ");
            byte fazlaMesai = Convert.ToByte(Console.ReadLine());

            int falzaMesaiTutarı = fazlaMesai * fazlaMesaiParası;
            


            Console.WriteLine(" ");

            Console.WriteLine("Adınız : " + ad);
            Console.WriteLine("Normal Maaşınız  "+ maas);
            Console.WriteLine("Fazla Mesai Tutarınız : " + falzaMesaiTutarı);
            if (maas >= 50000)
            {
                Console.WriteLine("Vergi Kesintisi : "+ (maas / 10));
                maas = maas  - (maas / 10 );
                maas += falzaMesaiTutarı;
                Console.WriteLine("Ödencecek Maaş :  "+ maas);
            }
            else
            {
                maas += falzaMesaiTutarı;
                Console.WriteLine("Ödenecek Maaş : " + maas);
            }

        }
    }
}

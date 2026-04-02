using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nyp_ifelseif_Hafta7ü
{
    internal class Program
    {
        void ifelse1()
        {
            //karar yapıları 
            //bir koşul sonucunda tek bir durum sözkonusu ise;
            double gno = 3.5;
            int kredi = 30;
            if (gno >= 3)
                kredi += 4;

            //bir koşul sonucunda 2 durum sözkonusu ise;
            //gno'su 3 ve üzerinde ise krediyi 4 artır, değilse krediyi 2 artır

            if (gno >= 3)
                kredi += 4;
            else
                kredi += 2;

            //bir koşul sonucunda 3 ve daha fazla durum sözkonusu ise;
            //gno'su 3,5 ve üzerinde ise krediyi 6 artırsın,
            // 3 ile 3,5 arsında ise krediyi 4 artırsın, 3'ün //altında ise krediyi 2 artırsın

            if (gno >= 3.5)
                kredi += 6;
            //else if(gno>=3)
            else if (gno >= 3 && gno < 3.5) //arasında mı?
                kredi += 4;
            else
                kredi += 2;
        }
        void brutmaas()
        {
            //Brüt maaşı; 12500’den büyük veya eşitse %20 vergi oranı,
            //10000 ile 12500 arasında ise %15 vergi oranı,
            //5.000 ile 10000 arasında ise 10
            //5000 den küçük olanlara ise  %5 vergi oranı uygulanarak net maaşı hesaplayan programı yazınız.

            double brutMaas = 0, vergi = 0, netMaas = 0;
            Console.Write("Brüt maaşı giriniz: ");
            brutMaas = Convert.ToDouble(Console.ReadLine());
            if (brutMaas >= 12500)
                vergi = brutMaas * 0.20;
            else if (brutMaas >= 10000 && brutMaas < 12500)
                vergi = brutMaas * 0.15;
            else if (brutMaas >= 5000 && brutMaas < 10000)
                vergi = brutMaas * 0.10;
            else
                vergi = brutMaas * 0.05;

            netMaas = brutMaas - vergi;
            Console.WriteLine($"Brüt Maaş : {brutMaas:N1}");
            Console.WriteLine($"Vergi  : {vergi:N2}");
            Console.WriteLine($"Net Maaş : {netMaas:N3}");

        }
        void vki()
        {
            // double boy = 1.80;
            //int kilo = 88;
            //  string sonuc = "";
            //  double vki = kilo / (boy * boy);
            //  Console.WriteLine("Vücut kitle endeksiniz :" + vki);
            //  Console.WriteLine($"Vücut kitle endeksiniz : {vki}" );
            //  Console.WriteLine("Vücut kitle endeksiniz :{0}" , vki);

            //  if (vki < 18.5)
            //     sonuc = "zayıf";
            //  else if (vki < 25)
            //      sonuc = "normal";
            //   else if (vki < 30)
            //      sonuc = "kilolu";
            //   else
            //     sonuc = "obez";
            //  Console.WriteLine("sonuç : " + sonuc);

        }
        static void Main(string[] args)
        {
            //ternary operator (üçlü operatör)  ? : kullanımı
            //koşul ? koşul doğruysa yapılacak işlem : koşul yanlışsa yapılacak işlem
            //if else yerine tek satırda koşul kontrolü yapmamızı sağlar.
            //if else if yapısında çok fazla durum varsa kod karmaşıklaşır, okunması zorlaşır. Ternary operator ile daha okunabilir kod yazabiliriz.


            //satış değeri 1000 TL'den büyükse 100 Tl, değilse 50 Tl indirim uygulayan programı yazınız.'
            double satisTutari = 1200;
            double indirimliFiyat = 0;
            if (satisTutari > 1000)
                indirimliFiyat = satisTutari - 100;
            else
                indirimliFiyat = satisTutari - 50;
            //ternary operator ile yapalım
            //? :  soru işareti koşul doğruysa demek, iki nokta üst üste ise koşul yanlışsa demek
            indirimliFiyat = satisTutari > 1000 ? satisTutari - 100 : satisTutari - 50;
            Console.WriteLine($"indirimli satış tutarı : {indirimliFiyat}");

            //ödevnotu 0 ise ödev vermedi, değilse verdi anlamında olsun,
            //ödev verenlerin final notunu 20 puan artıran değilse eksilten programı yazınız.
            double odevNotu = 0;
            double finalNotu = 70;

            if (odevNotu == 0)
                finalNotu -= 20;
            else
                finalNotu += 20;

            //ternary operator ile yapalım
            finalNotu = (odevNotu == 0) ? finalNotu - 20 : finalNotu + 20;
            double gno = 2.2;
            if (gno >= 3)
                Console.WriteLine("geçtiniz");
            else
                Console.WriteLine("kaldınız");
            //ternary operator ile yapalım
            string sonuc = (gno >= 3) ? "geçtiniz" : "kaldınız";
            Console.WriteLine((gno >= 3) ? "geçtiniz" : "kaldınız");



            //ctrl + K + C  yorum satırı yapar
            //ctrl + K + U  yorum satırını kaldırır
            //F5 yada başlat butonu programı debug/hata ayıklama modunda çalıştırır. F10 ile adım adım ilerleyebiliriz.
            //ctrl + F5 yada ctrl + alt + F5  programı hata ayıklama modu olmadan çalıştırır.
            //CTRL + SHIFT + B  derleme yapar, hataları gösterir.




        }
    }
}

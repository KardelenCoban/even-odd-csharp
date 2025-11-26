using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soru1

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" LÜTFEN BİR SAYI GİRİRNİZ :))))");  // Burda kullanıcıdan bir sayı girmesini istiyoruz.
            int sayı =Convert.ToInt32(Console.ReadLine());         // Dışarıdan veri gigrişi yapılan değerin türü stringtir o yüzden bu satırdaki kod ile int türüne çeviriryoruz.
            if (sayı < 0)                                           // Kullanıcının girdiği değerin  sıfırdan küçük olma durumunu değerlendirir.
            {
                Console.WriteLine("BU SAYI NEGATİF BİR SAYIDIR.");  // Eğer değer sıfırdan küçğk ise sayıyı ekrana negatif olarak yazar.
            }
            else if (sayı > 0)                                      // Kullanıcını girdiği değerin sıfırdan büyük olma durumunu değerlendirir.
            {
                Console.WriteLine("BU SAYI POZİTİTF BİR SAYIDIR.");   // Girilen değer sıfırdan büyük ise sayıyı ekrana pozitif olarak yazar.
            }
            else                                                      // Kullanıcıının girdiği değerin sıfıra eşit olma durumunun değerlendirir. 
            {
                Console.WriteLine(" BU SAYI SIFIRDIR.");             //  Girilen değer sıfıra eşit ise sayıyı ekrana sıfır olarak yazar.
            }
    }
}

        }
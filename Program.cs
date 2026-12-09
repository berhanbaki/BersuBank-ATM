using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace donguler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string kullaniciAdi;
            int dSifre = 2500, gSifre, islem, hak = 3;
            double bakiye = 8500, iMiktari;
            Console.WriteLine("=== BERSU BANK ===");
            Console.WriteLine();
            Console.WriteLine("**** hoşgeldiniz ****");
            Console.WriteLine();
            Console.Write("Müşteri adınızı giriniz: ");
            kullaniciAdi = Console.ReadLine();
            Console.WriteLine();
            for (hak = 3; hak > 0; hak--)
            {
                Console.WriteLine("lütfen şifrenizi giriniz: ");
                gSifre = Convert.ToInt32(Console.ReadLine());
                if (gSifre == dSifre)
                {
                    Console.WriteLine("Şifre Doğru Hoşgeldiniz" + kullaniciAdi);
                    break;
                }
                else
                {
                    Console.WriteLine("Şifre yanlış, kalan hakkınız: " + (hak - 1));

                }
            }
            if (hak == 0)
            {
                Console.WriteLine("Üç kez hatalı şifre girdiniz. Erişim engellendi.");
            }
            else
            {
                Console.WriteLine("ATM menüsüne yönlendiriliyorsunuz...");
            }
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("===== BERSU BANK =====");
                Console.WriteLine("1 - Bakiye Görüntüle");
                Console.WriteLine("2 - Para Yatır");
                Console.WriteLine("3 - Para Çek");
                Console.WriteLine("4 - Hesap Bilgileri");
                Console.WriteLine("5 - Çıkış Yap");

                Console.WriteLine("İşleminizi Seçiniz");
                islem = Convert.ToInt32(Console.ReadLine());
                switch (islem)
                {
                    case 1:
                        Console.WriteLine("Bakiyeniz: " + bakiye + " TL");
                        break;
                    case 2:
                        Console.WriteLine("Yatırmak istediğiniz miktarı giriniz: ");
                        iMiktari = Convert.ToDouble(Console.ReadLine());
                        bakiye += iMiktari;
                        Console.WriteLine("Yatırılan miktar: " + iMiktari + " TL");
                        Console.WriteLine("Güncel bakiyeniz: " + bakiye + " TL");
                        break;
                    case 3:
                        Console.WriteLine("Çekmek istediğiniz miktarı giriniz: ");
                        iMiktari = Convert.ToDouble(Console.ReadLine());
                        if (iMiktari <= bakiye)
                        {
                            bakiye -= iMiktari;
                            Console.WriteLine("Çekilen miktar: " + iMiktari + " TL");
                            Console.WriteLine("Güncel bakiyeniz: " + bakiye + " TL");
                        }
                        else
                        {
                            Console.WriteLine("Yetersiz bakiye.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Hesap Bilgileri:");
                        Console.WriteLine("Kullanıcı Adı: " + kullaniciAdi);
                        Console.WriteLine("Bakiye: " + bakiye + " TL");
                        break;
                    case 5:
                        Console.WriteLine("Çıkış yapılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz işlem seçtiniz. Lütfen tekrar deneyin.");
                        break;
                }
                if (islem == 5)
                {
                    break;
                }


            }

        }
    }
}

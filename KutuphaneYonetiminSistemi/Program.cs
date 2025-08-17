using KutuphaneSistemYonetimi;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KutuphaneYonetiminSistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataModel dm = new DataModel();
            Console.WriteLine("**************************************");
            Console.WriteLine("**   KÜTÜPHANEMİZE HOŞGELDİNİZ     ** ");
            Console.WriteLine("**************************************");
            Console.WriteLine();
            string devam = "E";
            while (devam.ToLower()=="e")
            {
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("    1-Üye İşlemleri");
                Console.WriteLine("    2-Kitap İşlemleri");
                Console.WriteLine("    3-Çıkış          ");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine();
                Console.Write("Lütfen yapmak İstediğiniz İşlemi Seçiniz: ");
                int sayi = Convert.ToInt32(Console.ReadLine());
                Console.Clear();
                if (sayi == 1)
                {
                    string uyedevam = "E";

                    while (uyedevam.ToLower()=="e")
                    {
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("--     ÜYE İŞLEMLERİ     --");
                        Console.WriteLine("---------------------------");
                        Console.WriteLine();
                        Console.WriteLine("1. Üye Ekle");
                        Console.WriteLine("2. Üye Sil");
                        Console.WriteLine("3. Üyeleri Listele");
                        Console.WriteLine("4. Üye Güncelle");
                        Console.WriteLine("5. Kitap Ödünç Al");
                        Console.WriteLine("6. Kitap İade Et");
                        Console.WriteLine("7. Uzatma Talebi");
                        Console.WriteLine("8. Çıkış");
                        Console.WriteLine();
                        Console.Write("Seçiminizi yapın (1-8): ");
                        if (!int.TryParse(Console.ReadLine().Trim(), out int secim) || secim < 1 || secim > 8)
                        {
                            Console.WriteLine("Hata: Geçersiz seçim. 1-8 arasında bir sayı girin.");
                            continue;
                        }
                        Console.Clear() ;
                        Console.WriteLine();
                        if (secim == 8) break; // Çıkış

                        else if (secim == 1) // Üye Ekle
                        {
                            List<Uyeler> eklenenUye=new List<Uyeler>();
                            Console.WriteLine("Lütfen üye bilgilerine giriniz..\n");
                            string eklemeyedevam = "E";
                            while (eklemeyedevam.ToLower()=="e")
                            {
                                Console.Write("Üye Adı: ");
                                string ad = Console.ReadLine().Trim();
                                Console.Write("Üye Soyadı: ");
                                string soyad = Console.ReadLine().Trim();
                                Console.Write("Telefon (isteğe bağlı): ");
                                string telefon = Console.ReadLine().Trim();
                                Console.Write("Email (isteğe bağlı): ");
                                string email = Console.ReadLine().Trim();
                                Console.Write("Kayıt Tarihi (boş bırakırsan bugünün tarihi alınır, format: dd/MM/yyyy): ");
                                string kayitTarihiStr = Console.ReadLine().Trim();
                                DateTime kayitTarihi = DateTime.TryParse(kayitTarihiStr, out DateTime dt) ? dt : DateTime.Now;

                                Uyeler uyeler = new Uyeler
                                {
                                    Ad = ad,
                                    Soyad = soyad,
                                    Telefon = string.IsNullOrEmpty(telefon) ? null : telefon,
                                    Mail = string.IsNullOrEmpty(email) ? null : email,
                                    KayitTarihi = kayitTarihi
                                };
                                if (dm.UyeEkle(uyeler))
                                {
                                    eklenenUye.Add(uyeler);
                                    Console.WriteLine("Üye başarıyla eklendi ve bilgileri görüntülendi!");
                                }
                                else
                                {
                                    Console.WriteLine("Üye eklenirken hata oluştu.");
                                }
                                // Devam etme sorusu
                                Console.Write("Başka üye eklemek ister misiniz? (E/H): ");
                                eklemeyedevam = Console.ReadLine().Trim().ToLower();
                            }
                            if (eklenenUye.Count>0)
                            {
                                if (eklenenUye != null && eklenenUye.Count > 0)
                                {
                                    Console.WriteLine("---------------------------");
                                    Console.WriteLine("Eklenen Üye Listesi:");
                                    foreach (var u in eklenenUye)
                                    {
                                        Console.WriteLine($" {u.ID} - {u.Ad} {u.Soyad} - {u.Telefon}");
                                    }
                                    Console.WriteLine("---------------------------");
                                }
                            }

                        }

                        else if (secim == 2) // Üye Sil
                        {
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            List<Uyeler> Uyeler = dm.UyeListele();
                            dm.UyeYazdir(Uyeler);
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            Console.WriteLine();
                            Console.Write("Silmek istediğiniz üyenin ID'sini girin: ");
                            if (int.TryParse(Console.ReadLine().Trim(), out int uyeId) && uyeId > 0)
                            {
                                if (dm.UyeSil(uyeId))
                                {
                                    Console.WriteLine("Üye başarıyla silindi!");
                                }
                                else
                                {
                                    Console.WriteLine("Üye silme başarısız veya üye bulunamadı.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hata: Geçersiz ID.");
                            }
                            Console.WriteLine();
                            Console.Write("Güncel Listeyi görmek ister misiniz? E/H: ");
                            string evet=Console.ReadLine();
                            if (evet.ToLower() =="e")
                            {
                                List<Uyeler> guncelUyeler = dm.UyeListele();
                                Console.WriteLine("\nGüncel Liste...");
                                Console.WriteLine("--------------------");
                                dm.UyeYazdir(guncelUyeler);
                                Console.WriteLine("--------------------");
                            }
                            else
                            {
                                break;
                            }
                        }

                        else if (secim == 3) // Üyeleri Listele
                        {
                            var uyeler = dm.UyeListele();
                            if (uyeler.Count > 0)
                            {
                                Console.WriteLine("---------------------------");
                                Console.WriteLine("Üye Listesi:");
                                foreach (var u in uyeler)
                                {
                                    Console.WriteLine($"ID: {u.ID} - Ad Soyad: {u.Ad} {u.Soyad} - Telefon: {u.Telefon}"); 
                                }
                                Console.WriteLine("---------------------------");
                            }
                            else
                            {
                                Console.WriteLine("Hiç üye bulunamadı.");
                            }
                        }

                        else if (secim == 4) // Üye Güncelle
                        {
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            List<Uyeler> Uyeler = dm.UyeListele();
                            dm.UyeYazdir(Uyeler);
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            Console.WriteLine();
                            Console.Write("Güncellemek istediğiniz üyenin ID'sini girin: ");
                            if (int.TryParse(Console.ReadLine().Trim(), out int guncelUyeId) && guncelUyeId > 0)
                            {
                                var mevcutUye = dm.UyeBul(guncelUyeId);
                                if (mevcutUye != null)
                                {
                                    Console.Write("Yeni Ad (boş bırakırsan mevcut kalır): ");
                                    string yeniAd = Console.ReadLine().Trim();
                                    Console.Write("Yeni Soyad (boş bırakırsan mevcut kalır): ");
                                    string yeniSoyad = Console.ReadLine().Trim();
                                    Console.Write("Yeni Şifre (boş bırakırsan mevcut kalır, 'rastgele' için yaz): ");
                                    string yeniSifreStr = Console.ReadLine().Trim();
                                    int? yeniSifre = null;

                                    mevcutUye.Ad = string.IsNullOrEmpty(yeniAd) ? mevcutUye.Ad : yeniAd;
                                    mevcutUye.Soyad = string.IsNullOrEmpty(yeniSoyad) ? mevcutUye.Soyad : yeniSoyad;
                                    if (yeniSifreStr == "rastgele")
                                    {
                                        Random rand = new Random();
                                        int sifreUzunluk = rand.Next(4, 6);
                                        yeniSifre = rand.Next(0, (int)Math.Pow(10, sifreUzunluk));
                                        Console.WriteLine($"Yeni şifreniz: {yeniSifre} (Lütfen not edin!)");
                                    }
                                    else if (int.TryParse(yeniSifreStr, out int sifreDeger) && sifreDeger >= 0)
                                    {
                                        yeniSifre = sifreDeger;
                                    }

                                    if (yeniSifre.HasValue)
                                    {
                                        mevcutUye.Sifre = yeniSifre.Value;
                                    }

                                    if (dm.UyeGuncelle(mevcutUye))
                                    {
                                        Console.WriteLine("Üye başarıyla güncellendi!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Üye güncellenirken hata oluştu.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Üye bulunamadı.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hata: Geçersiz ID.");
                            }
                            Console.WriteLine();
                            Console.Write("Güncel Listeyi görmek ister misiniz? E/H: ");
                            string evet = Console.ReadLine();
                            if (evet.ToLower() =="e")
                            {
                                List<Uyeler> guncelUyeler = dm.UyeListele();
                                Console.WriteLine("\nGüncel Liste...");
                                Console.WriteLine("--------------------");
                                dm.UyeYazdir(guncelUyeler);
                                Console.WriteLine("--------------------");
                            }
                            else
                            {
                                break;
                            }

                        }

                        else if (secim == 5) // Kitap Ödünç Al
                        {
                            Console.Write("Üye ID'nizi girin: ");

                            if (int.TryParse(Console.ReadLine().Trim(), out int girilenID))
                            {
                                List<Kitaplar> kitaplar = dm.KitapListele();
                                Console.WriteLine("\nKitap Listesi...");
                                Console.WriteLine("--------------------");
                                dm.KitapYazdir(kitaplar);
                                Console.WriteLine("--------------------");
                                Console.Write("Ödünç almak istediğiniz kitabın ID'sini girin: ");
                                if (int.TryParse(Console.ReadLine().Trim(), out int kitapId) && kitapId > 0)
                                {
                                    var uye = dm.UyeGetir(girilenID); // ID ile üye bulma metodun adı böyle olabilir
                                    if (uye != null)
                                    {
                                        var cezaGun = dm.GetCezaGun(uye.ID);
                                        if (cezaGun > 0)
                                        {
                                            Console.WriteLine($"Ceza: {cezaGun} gün boyunca ödünç alamazsınız.");
                                        }
                                        else if (dm.KitapOduncAl(uye.ID, kitapId))
                                        {
                                            Console.WriteLine("Kitap başarıyla ödünç alındı!");
                                            Console.WriteLine($"Kitap ID: {kitapId} şu anda {uye.Ad} {uye.Soyad}'da. İade Tarihi: {uye.IadeTarihi}");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Kitap ödünç alınamadı. Kitap zaten ödünçte olabilir.");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Hatalı ID. Üye bulunamadı.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Hata: Geçersiz kitap ID'si.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hata: ID bir sayı olmalı.");
                            }
                        }


                        else if (secim == 6) // Kitap İade Et
                        {
                            Console.Write("Üye ID'nizi girin: ");
                            if (int.TryParse(Console.ReadLine().Trim(), out int girilenID))
                            {
                                Console.Write("İade etmek istediğiniz kitabın ID'sini girin: ");
                                if (int.TryParse(Console.ReadLine().Trim(), out int kitapId) && kitapId > 0)
                                {
                                    var uye = dm.UyeGetir(girilenID); // ID ile üye bulma metodunu kullan
                                    if (uye != null)
                                    {
                                        if (dm.KitapIadeEt(uye.ID, kitapId, out int gecikmeGun))
                                        {
                                            Console.WriteLine("Kitap başarıyla iade edildi!");
                                            if (gecikmeGun > 0)
                                            {
                                                Console.WriteLine($"Gecikme: {gecikmeGun} gün. Ceza: {gecikmeGun} gün ödünç alamazsınız.");
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("Kitap iade edilemedi. Üye bu kitabı ödünç almamış olabilir.");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Hatalı ID. Üye bulunamadı.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Hata: Geçersiz kitap ID'si.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hata: ID bir sayı olmalı.");
                            }
                        }


                        else if (secim == 7) // Uzatma Talebi
                        {
                            Console.Write("Üye ID'nizi girin: ");
                            if (int.TryParse(Console.ReadLine().Trim(), out int girilenID))
                            {
                                Console.Write("Uzatmak istediğiniz kitabın ID'sini girin: ");
                                if (int.TryParse(Console.ReadLine().Trim(), out int kitapId) && kitapId > 0)
                                {
                                    var uye = dm.UyeGetir(girilenID); // ID ile üye bulma metodunu kullan
                                    if (uye != null)
                                    {
                                        if (dm.KitapUzat(uye.ID, kitapId))
                                        {
                                            Console.WriteLine("Kitap uzatma talebi kabul edildi! Yeni iade: 28 gün.");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Uzatma başarısız. Bir kez uzatma hakkınız dolmuş olabilir.");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Hatalı ID. Üye bulunamadı.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Hata: Geçersiz kitap ID'si.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hata: ID bir sayı olmalı.");
                            }
                        }


                        Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                else if (sayi==2)
                {
                    bool kitapIslemDevam = true;
                    while (kitapIslemDevam)
                    {
                        Console.WriteLine("---------------------------");
                        Console.WriteLine("--    KİTAP İŞLEMLERİ    --");
                        Console.WriteLine("---------------------------");
                        Console.WriteLine();
                        Console.WriteLine("1- Kitap Ekleme");
                        Console.WriteLine("2- Kitap Listele");
                        Console.WriteLine("3- Kitap Arama");
                        Console.WriteLine("4- Kitap Güncelle");
                        Console.WriteLine("5- Kitap Sil");
                        Console.WriteLine("6- Ödünç Verilen Kitapları Listele");
                        Console.WriteLine("7-Çıkış Yap");
                        Console.WriteLine();
                        Console.Write("Yapmak istediğiniz işlemi seçiniz: ");
                        int secim = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();
                        if (secim == 1)
                        {
                            List<Kitaplar> eklenenKitaplar = new List<Kitaplar>();
                            Console.WriteLine("Lütfen eklemek istediğiniz kitabın bilgilerine giriniz");
                            Console.WriteLine();
                            string eklemedevam = "E";
                            while (eklemedevam.ToLower()=="e")
                            {
                                Console.Write("Kitap adı: ");
                                string ad = Console.ReadLine();

                                Console.Write("Kitap Sayfası: ");
                                int sayfasayisi = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Kategori (Diğer, Bilimkurgu, Gerilim, Korku): ");
                                string kategori = Console.ReadLine();
                                if (!new[] { "Diğer", "Bilimkurgu", "Gerilim", "Korku" }.Contains(kategori))
                                {
                                    Console.WriteLine("Hata: Geçersiz kategori. Lütfen Diğer, Bilimkurgu, Gerilim veya Korku girin.");
                                    continue;
                                }
                                Console.Write("Tür (Roman, Hikaye, Masal, Şiir): ");
                                string tur = Console.ReadLine();
                                if (!new[] { "Roman", "Hikaye", "Masal", "Şiir" }.Contains(tur))
                                {
                                    Console.WriteLine("Hata: Geçersiz tür. Lütfen Roman, Hikaye, Masal veya Şiir girin.");
                                    continue;
                                }

                                // Yazar ekleme
                                Console.Write("Yazar eklemek ister misiniz? (Evet/Hayır): ");
                                string yazarCevap = Console.ReadLine().ToLower();
                                int yazarId = -1;
                                if (yazarCevap == "evet")
                                {
                                    Console.Write("Yazar Adı: ");
                                    string yazarAdi = Console.ReadLine();
                                    Console.Write("Yazar Soyadı: ");
                                    string yazarSoyad = Console.ReadLine();

                                    Yazarlar yazar = new Yazarlar { Ad = yazarAdi, Soyad = yazarSoyad };
                                    if (dm.YazarEkle(yazar))
                                    {
                                        yazarId = dm.GetYazarId(yazarAdi, yazarSoyad);
                                        Console.WriteLine($"Yazar ID: {yazarId}");
                                    }
                                }

                                // Yayınevi ekleme
                                Console.Write("Yayınevi eklemek ister misiniz? (Evet/Hayır): ");
                                string yayineviCevap = Console.ReadLine().ToLower();
                                int yayineviId = -1;
                                if (yayineviCevap == "evet")
                                {
                                    Console.Write("Yayınevi Adı: ");
                                    string yayineviAdi = Console.ReadLine();

                                    YayinEvleri yayınevi = new YayinEvleri { Isim=yayineviAdi };
                                    if (dm.YayineviEkle(yayineviAdi))
                                    {
                                        yayineviId = dm.GetYayineviId(yayineviAdi);
                                        Console.WriteLine($"Yayınevi ID: {yayineviId}");
                                    }
                                }

                                // Kitap ekleme
                                Kitaplar kitap = new Kitaplar
                                {
                                    Isim = ad,
                                    SayfaSayisi = sayfasayisi,
                                    Kategori = kategori,
                                    Tur = tur,
                                    YazarId = yazarId,
                                    YayinEviId = yayineviId
                                };

                                bool sonuc = dm.KitapEkle(kitap);

                                if (sonuc)
                                {
                                    eklenenKitaplar.Add(kitap);
                                    Console.WriteLine("Kitap başarıyla eklendi!");
                                }
                                else
                                {
                                    Console.WriteLine("Kitap eklenirken bir hata oluştu.");
                                }

                                // Yeni kitap ekleme sorusu
                                Console.Write("\nYeni bir kitap eklemek ister misiniz? (Evet/Hayır): ");
                                string devamCevap = Console.ReadLine().ToLower();
                                if (devamCevap != "evet")
                                {
                                    break;
                                }
                                // Eklenen kitapları listele
                                if (eklenenKitaplar.Count > 0)
                                {
                                    Console.WriteLine("\nEklenen Kitaplar:");
                                    foreach (var kitapItem in eklenenKitaplar)
                                    {
                                        Console.WriteLine($"Kitap Adı: {kitap.Isim}, Sayfa Sayısı: {kitap.SayfaSayisi}, Kategori: {kitap.Kategori}, Tür: {kitap.Tur}, " +
                                                         $"Yazar ID: {kitap.YazarId}, Yayınevi ID: {kitap.YayinEviId}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Hiç kitap eklenmedi.");
                                }
                                Console.Clear();
                            }
                        }

                        else if (secim == 2)
                        {
                            List<Kitaplar> kitaplar = dm.KitapListele();
                            string evet = "evet";
                            while (evet.ToLower()=="evet")
                            {


                                if (kitaplar.Count == 0)
                                {
                                    Console.WriteLine("Hiç kitap bulunamadı.");
                                }
                                else
                                {
                                    foreach (var kitap in kitaplar)
                                    {
                                        Console.WriteLine($"ID: {kitap.ID} | Ad: {kitap.Isim} | Sayfa: {kitap.SayfaSayisi} | YazarID: {kitap.YazarId} |Yazar: {kitap.YazarIsmi} {kitap.YazarSoyadi} | YayıneviID: {kitap.YayinEviId} | Yayınevi: {kitap.YayinEviIsmi} |  Kategori: {kitap.Kategori}  | Tür: {kitap.Tur}");
                                    }
                                }
                                Console.WriteLine("--------------------------------------------------------------------");
                                Console.WriteLine();
                                Console.Write("Üste Menüye çıkmak için herhangi bir tuşa basınız: ");
                                string hayır = Console.ReadLine().ToLower();
                                if (hayır!="evet")
                                {
                                    break;
                                }

                            }
                            Console.Clear();
                        }

                        else if (secim == 3)
                        {
                            Console.Write("Aranacak kitap adını girin: ");
                            string aranan = Console.ReadLine();
                            Console.WriteLine();
                            List<Kitaplar> bulunanlar = dm.KitapAra(aranan);
                            string arama = "E";
                            while (arama.ToLower()=="e")
                            {
                                if (bulunanlar.Count == 0)
                                {
                                    Console.WriteLine("Hiçbir kitap bulunamadı.");
                                }
                                else
                                {
                                    Console.WriteLine("Bulunan Kitaplar:");
                                    Console.WriteLine("---------------------------------------------------------------");
                                    foreach (var kitap in bulunanlar)
                                    {
                                        Console.WriteLine($"ID: {kitap.ID} | Ad: {kitap.Isim} | Yazar ID: {kitap.YazarId} | Yayınevi ID: {kitap.YayinEviId}");
                                    }
                                }
                                Console.WriteLine("---------------------------------------------------------------");
                                Console.Write("\nYeni bir arama yapmak İster misiniz? (Evet/Hayır): ");
                                string arama1 = Console.ReadLine().ToLower().Trim();
                                if (arama1!="evet")
                                {
                                    break;
                                }
                                
                            }
                            Console.Clear();
                            
                        }

                        else if (secim == 4)
                        {
                            List<Kitaplar> guncellenenKitaplar = new List<Kitaplar>();
                            string devamm = "E";
                            while (devamm.ToLower() == "e")
                            {
                                Console.WriteLine("-----------------------------------------------------------------------------");
                                List<Kitaplar> kitaplar = dm.KitapListele();
                                dm.KitapYazdir(kitaplar);
                                Console.WriteLine("-----------------------------------------------------------------------------");
                                Console.WriteLine();
                                Console.Write("Güncellemek istediğiniz kitabın ID’sini gir: ");
                                int id = Convert.ToInt32(Console.ReadLine());
                                //Id nin doğru girilip girilmediğii kontrol ediyor//Id kontrolu yapar
                                //if (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
                                //{
                                //    Console.WriteLine("Hata: Geçersiz ID. Lütfen pozitif bir sayı girin.");
                                //    continue;
                                //}
                                Kitaplar mevcutKitap = dm.KitapBul(id);
                                if (mevcutKitap != null)
                                {
                                    Console.WriteLine("\nMevcut bilgiler:");
                                    Console.WriteLine($"Kitap: {mevcutKitap.Isim}, Sayfa: {mevcutKitap.SayfaSayisi}, Kategori: {mevcutKitap.Kategori}, Tür: {mevcutKitap.Tur}, " +
                                     $"Yazar ID: {mevcutKitap.YazarId}, Yayınevi ID: {mevcutKitap.YayinEviId}");

                                    Console.WriteLine("\nYeni bilgileri gir (boş bırakmak için Enter’a bas, eski değer kalır):");

                                    Console.Write("Yeni kitap adı: ");
                                    string yeniIsim = Console.ReadLine();

                                    Console.Write("Yeni sayfa sayısı: ");
                                    int yeniSayfaSayisi;
                                    if (!int.TryParse(Console.ReadLine(), out yeniSayfaSayisi))
                                    {
                                        Console.WriteLine("Hata: Geçersiz sayfa sayısı. Eski değer kullanılacak.");
                                        //yeniSayfaSayisi = mevcutKitap.SayfaSayisi ?? 0; // Null ise 0 varsayılan
                                    }
                                    else if (yeniSayfaSayisi <= 0)
                                    {
                                        Console.WriteLine("Hata: Sayfa sayısı 0'dan büyük olmalı. Eski değer kullanılacak.");
                                        //yeniSayfaSayisi = mevcutKitap.SayfaSayisi ?? 0;
                                    }

                                    Console.Write("Yeni kategori: ");
                                    string yeniKategori = Console.ReadLine();

                                    Console.Write("Yeni tür: ");
                                    string yeniTur = Console.ReadLine();

                                    Kitaplar yeniBilgiler = new Kitaplar
                                    {
                                        Isim = string.IsNullOrEmpty(yeniIsim) ? mevcutKitap.Isim : yeniIsim,
                                        SayfaSayisi = yeniSayfaSayisi,
                                        Kategori = string.IsNullOrEmpty(yeniKategori) ? mevcutKitap.Kategori : yeniKategori,
                                        Tur = string.IsNullOrEmpty(yeniTur) ? mevcutKitap.Tur : yeniTur,
                                        YazarId = mevcutKitap.YazarId,
                                        YayinEviId = mevcutKitap.YayinEviId
                                    };
                                    if (dm.KitapGuncelle(id, yeniBilgiler))
                                    {
                                        // Güncellenen kitabın tüm verilerini veritabanından çek
                                        Kitaplar guncellenenKitap = dm.KitapBul(id);
                                        if (guncellenenKitap != null)
                                        {
                                            guncellenenKitaplar.RemoveAll(k => k.ID == id); // Eski kaydı kaldır
                                            guncellenenKitaplar.Add(guncellenenKitap);
                                            Console.WriteLine("Kitap başarıyla güncellendi!");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Hata: Güncellenen kitap veritabanından çekilemedi!");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Kitap güncellemesi başarısız!");
                                    }

                                    // Yazar güncellemesi (mevcut yazar_id ile)
                                    if (mevcutKitap.YazarId != 0)
                                    {
                                        Console.Write("\nYazar bilgilerini güncellemek ister misiniz? (Evet/Hayır): ");
                                        if (Console.ReadLine().ToLower() == "evet")
                                        {
                                            Console.Write("Yeni yazar adı: ");
                                            string yeniYazarAdi = Console.ReadLine();
                                            Console.Write("Yeni yazar soyadı: ");
                                            string yeniYazarSoyad = Console.ReadLine();
                                            Yazarlar yeniYazar = new Yazarlar
                                            {
                                                ID = mevcutKitap.YazarId,
                                                Ad = string.IsNullOrEmpty(yeniYazarAdi) ? null : yeniYazarAdi,
                                                Soyad = string.IsNullOrEmpty(yeniYazarSoyad) ? null : yeniYazarSoyad
                                            };
                                            if (dm.YazarGuncelle(mevcutKitap.YazarId, yeniYazar))
                                            {
                                                // Yazar güncellemesi sonrası kitabı tekrar çek
                                                Kitaplar guncellenenKitap = dm.KitapBul(id);
                                                if (guncellenenKitap != null)
                                                {
                                                    guncellenenKitaplar.RemoveAll(k => k.ID == id); // Eski kaydı kaldır
                                                    guncellenenKitaplar.Add(guncellenenKitap);
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Hata: Güncellenen kitap veritabanından çekilemedi!");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Yazar güncellemesi başarısız!");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Bu kitaba bağlı bir yazar bulunmamaktadır, güncelleme yapılamaz!");
                                    }
                                    // Yayınevi güncellemesi (mevcut yayinevi_id ile)
                                    if (mevcutKitap.YayinEviId != 0)
                                    {
                                        Console.Write("\nYayınevi bilgilerini güncellemek ister misiniz? (Evet/Hayır): ");
                                        if (Console.ReadLine().ToLower() == "evet")
                                        {
                                            Console.Write("Yeni yayınevi adı: ");
                                            string yeniYayineviAdi = Console.ReadLine();
                                            if (dm.YayineviGuncelle(mevcutKitap.YayinEviId, string.IsNullOrEmpty(yeniYayineviAdi) ? null : yeniYayineviAdi))
                                            {
                                                Console.WriteLine("Yayınevi başarıyla güncellendi!");
                                                // Yayınevi güncellemesi sonrası kitabı tekrar çek
                                                Kitaplar guncellenenKitap = dm.KitapBul(id);
                                                if (guncellenenKitap != null)
                                                {
                                                    guncellenenKitaplar.RemoveAll(k => k.ID == id); // Eski kaydı kaldır
                                                    guncellenenKitaplar.Add(guncellenenKitap);
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Hata: Güncellenen kitap veritabanından çekilemedi!");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Yayınevi güncellemesi başarısız!");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Bu kitaba bağlı bir yayınevi bulunmamaktadır, güncelleme yapılamaz!");
                                    }
                                    //yayınevi guncelleme son
                                    Console.WriteLine("\nGüncellenen kitaplar:");
                                    dm.KitapYazdir(guncellenenKitaplar);
                                }//if(mevcut!=null)
                                else
                                {
                                    Console.WriteLine("Kitap bulunamadı!");
                                }
                                Console.Write("\nYeni bir güncelleme yapmak ister misiniz? (Evet/Hayır): ");
                                string cevap = Console.ReadLine().ToLower().Trim();
                                if (cevap == "hayır")
                                {
                                    devamm = ""; // İç döngüyü kır, kitap işlemleri menüsüne dön
                                }
                                else
                                {
                                    devamm = "e"; // Evet ise devam et
                                }
                                Console.Clear();
                            }//while sonu

                        }
                        //5 ve 6 buraya yazacam
                        else if (secim == 5)
                        {
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            List<Kitaplar> kitaplar = dm.KitapListele();
                            dm.KitapYazdir(kitaplar);
                            Console.WriteLine("-----------------------------------------------------------------------------");
                            Console.WriteLine();
                            List<Kitaplar> silinenKitaplar = new List<Kitaplar>(); // Silinen kitapları tutacak liste
                            string devamsil = "E"; // Devam etmek için bayrak
                            while (devamsil.ToLower()=="e")
                            {
                                int id; // ID değişkenini tutar
                                while (true)
                                {
                                    Console.Write("Silmek istediğiniz kitabın ID’sini gir: ");
                                    string giris = Console.ReadLine().Trim();
                                    if (int.TryParse(giris, out id) && id > 0)
                                    {
                                        Console.WriteLine($"Geçerli ID girildi: {id}");
                                        break; // Geçerli ID ile döngüden çık
                                    }
                                    else
                                    {
                                        Console.WriteLine("Hata: Geçersiz ID. Lütfen pozitif bir sayı girin.");
                                    }
                                }

                                Kitaplar mevcutKitap1 = dm.KitapBul(id);
                                if (mevcutKitap1 != null)
                                {
                                    if (dm.KitapSil(mevcutKitap1))
                                    {
                                        Console.WriteLine($"ID: {id} numaralı kitap başarıyla silindi!");
                                        Kitaplar silinenKitapKopya = new Kitaplar
                                        {
                                            ID = mevcutKitap1.ID,
                                            Isim = mevcutKitap1.Isim,
                                            SayfaSayisi = mevcutKitap1.SayfaSayisi,
                                            Kategori = mevcutKitap1.Kategori,
                                            Tur = mevcutKitap1.Tur,
                                            YazarId = mevcutKitap1.YazarId,
                                            YayinEviId = mevcutKitap1.YayinEviId,
                                            YazarIsmi = mevcutKitap1.YazarIsmi,
                                            YazarSoyadi = mevcutKitap1.YazarSoyadi,
                                            YayinEviIsmi = mevcutKitap1.YayinEviIsmi
                                        };
                                        silinenKitaplar.Add(silinenKitapKopya);

                                    }
                                    else
                                    {
                                        Console.WriteLine("Kitap silme işlemi başarısız!");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Belirttiğiniz ID'ye sahip kitap bulunamadı!");
                                }
                                Console.Write("\nYeni bir silme işlemi yapmak ister misiniz? (Evet/Hayır): ");
                                string cevapsilme = Console.ReadLine().ToLower().Trim();
                                if (cevapsilme!="evet")
                                {
                                    break;
                                }
                                // Menüye geri dönmeden önce ekranı temizle
                            }
                            // Silinen kitapların listesini yazdır
                            if (silinenKitaplar.Count > 0)
                            {
                                Console.WriteLine("-----------------------------------------------------------------------------");
                                Console.WriteLine("Silinen Kitapların Listesi:");
                                Console.WriteLine("-----------------------------------------------------------------------------");
                                foreach (var kitap in silinenKitaplar)
                                {
                                    Console.WriteLine($"{kitap.ID} - {kitap.Isim} - {kitap.Tur} - {kitap.Kategori} - {kitap.YazarIsmi} {kitap.YazarSoyadi} - {kitap.YayinEviIsmi} ");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Hiç kitap silinmedi.");
                            }
                            Console.Clear(); // Menüye geri dön

                        } // if (secim == 5) sonu

                        else if (secim==6)
                        {
                            List<OduncAlma> odunc = dm.OduncKitapListele();
                            Console.WriteLine("Ödünç Alınan Kitap Listesi...");
                            Console.WriteLine("-----------------------------");
                            dm.OduncKitapYazdır(odunc);
                            Console.WriteLine("-----------------------------");
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                else
                {
                    break;
                }
                //iflerden çıkış kısmı while dönüş
                //Console.Write("Ana menüye dönmek için 'E' tuşuna basın (Çıkış için başka bir tuş): ");
                //devam = Console.ReadLine();
                //Console.Clear();
            }
            //whileden çıkış
            Console.WriteLine("Kütüphaneden çıkış yaptınız. Görüşmek üzere!");
        }
    }
}

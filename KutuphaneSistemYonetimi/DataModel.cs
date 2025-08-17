using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneSistemYonetimi
{
    public class DataModel
    {
        SqlConnection con; SqlCommand cmd; 
        // İzin verilen kategori değerleri (veritabanındaki CHECK kısıtlamasına göre)
        private readonly string[] validCategories = { "Diğer", "Bilimkurgu", "Gerilim", "Korku" };
        // İzin verilen tur değerleri (veritabanındaki CHECK kısıtlamasına göre güncelleyin)
        private readonly string[] validTypes = { "Roman", "Hikaye", "Masal", "Şiir" }; // Örnek değerler
        public DataModel()
        {
            con=new SqlConnection(ConnectionString.ConStrLocal);//local vertanını kullanıyorsun.
            cmd=con.CreateCommand();
        }
        #region Kitap İşlemleri

        public List<Kitaplar> KitapListele()
        {
            try
            {
                List<Kitaplar> Kitap = new List<Kitaplar>();
                cmd.CommandText = "SELECT K.kitap_id,K.kitap_ismi,sayfa_sayisi,U.yazar_id,U.ad,U.soyad,Y.yayinevi_id,Y.yayinevi_adi,K.kategori,K.tur FROM kitaplar AS K JOIN yazarlar AS U on K.yazar_id=U.yazar_id JOIN yayinevleri AS Y ON K.yayinevi_id=Y.yayinevi_id";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kitaplar k = new Kitaplar();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.SayfaSayisi=reader.GetInt32(2);
                    k.YazarId=reader.GetInt32(3);
                    k.YazarIsmi=reader.GetString(4);
                    k.YazarSoyadi=reader.GetString(5);
                    k.YayinEviId=reader.GetInt32(6);
                    k.YayinEviIsmi =reader.GetString(7);
                    k.Kategori = reader.GetString(8);
                    k.Tur=reader.GetString(9);
                    Kitap.Add(k);
                }
                return Kitap;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public void KitapYazdir(List<Kitaplar> Kitap)
        {

            for (int i = 0; i < Kitap.Count; i++)
            {
                Console.WriteLine($"{Kitap[i].ID} - {Kitap[i].Isim} - {Kitap[i].YazarId} - {Kitap[i].YazarIsmi} {Kitap[i].YazarSoyadi} - {Kitap[i].YayinEviId} - {Kitap[i].YayinEviIsmi} - {Kitap[i].Kategori} - {Kitap[i].Tur} ");
            }
        }

        #region Kullanmadığım kodlar 

        // k.Kategori = k.Kategori.Trim();
        // Kategori doğrulama
        //if (string.IsNullOrWhiteSpace(k.Kategori) || !validCategories.Contains(k.Kategori))
        //{
        //    Console.WriteLine("Hata: Geçersiz kategori değeri. İzin verilen kategoriler: " + string.Join("," ,validCategories));
        //    return false;
        //}
        //// Tur doğrulama
        //if (string.IsNullOrWhiteSpace(k.Tur) || !validTypes.Contains(k.Tur))
        //{
        //    Console.WriteLine("Hata: Geçersiz tur değeri. İzin verilen türler: " + string.Join(", ", validTypes));
        //    return false;
        //}
        //// Yazar kontrolü ve ekleme
        //Yazarlar yazar = new Yazarlar { Ad = k.YazarIsmi, Soyad = k.YazarSoyadi };
        //if (!YazarEkle(yazar, con))
        //{
        //    return false;
        //}

        //// Yazar ID'sini al
        //cmd.CommandText = "SELECT TOP 1 yazar_id FROM yazarlar WHERE ad = @ad AND soyad = @soyad";
        //cmd.Parameters.Clear();
        //cmd.Parameters.AddWithValue("@ad", k.YazarIsmi);
        //cmd.Parameters.AddWithValue("@soyad", k.YazarSoyadi);
        //int yazarId = Convert.ToInt32(cmd.ExecuteScalar());
        //Console.WriteLine($"Alınan yazar_id: {yazarId}");//hata ayıklamak için

        //// Yayınevi kontrolü ve ekleme
        //if (!YayineviEkle(k.YayinEviIsmi, con))
        //{
        //    return false;
        //}

        //// Yayınevi ID'sini al
        //cmd.CommandText = "SELECT TOP 1 yayinevi_id FROM yayinevleri WHERE yayinevi_adi = @yayineviAdi";
        //cmd.Parameters.Clear();
        //cmd.Parameters.AddWithValue("@yayineviAdi", k.YayinEviIsmi);
        //int yayineviId = Convert.ToInt32(cmd.ExecuteScalar());
        //Console.WriteLine($"Alınan yayinevi_id: {yayineviId}");//hata ayıklamak için
        #endregion

        public bool KitapEkle(Kitaplar k)
        {
            try
            {

                if (con.State != ConnectionState.Open)
                {
                    con.Open();// Bağlantı yalnızca burada açılır
                }

                cmd.CommandText ="INSERT INTO kitaplar (kitap_ismi, sayfa_sayisi, yazar_id, yayinevi_id, kategori, tur) " +
                         "VALUES (@isim, @sayfasayisi, @yazarID, @yayineviID, @kategori, @tur)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@isim", k.Isim);
                cmd.Parameters.AddWithValue("@sayfasayisi", (object)k.SayfaSayisi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@yazarID", k.YazarId);
                cmd.Parameters.AddWithValue("@yayineviID", k.YayinEviId);
                cmd.Parameters.AddWithValue("@kategori", k.Kategori);
                cmd.Parameters.AddWithValue("@tur", k.Tur);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"Kitap eklendi, kitap bilgileri: {k.Isim}, Yazar ID: {k.YazarId}, Yayınevi ID: {k.YayinEviId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
                return false;
            }
            finally
            {
                if (con.State != System.Data.ConnectionState.Closed)
                {
                    con.Close(); // Bağlantı açık ise kapat
                }
            }
        }
        public Kitaplar KitapGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT kitap_id,kitap_ismi FROM kitaplar WHERE kitap_ismi=id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Kitaplar k = new Kitaplar();
                while (reader.Read())
                {
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);

                }
                return k;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KitapGuncelle(int id, Kitaplar yeniBilgiler)
        {
            try
            {
                if (con.State != ConnectionState.Open) con.Open();
                cmd.CommandText = "UPDATE kitaplar SET kitap_ismi = @isim, sayfa_sayisi = @sayfasayisi, " +
                                 "kategori = @kategori, tur = @tur WHERE kitap_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@isim", yeniBilgiler.Isim);
                cmd.Parameters.AddWithValue("@sayfasayisi", (object)yeniBilgiler.SayfaSayisi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@kategori", (object)yeniBilgiler.Kategori ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tur", (object)yeniBilgiler.Tur ?? DBNull.Value);

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows == 0)
                {
                    Console.WriteLine($"Hata: ID {id} ile eşleşen kitap bulunamadı.");
                    return false;
                }
                Console.WriteLine($"Kitap ID {id} başarıyla güncellendi.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Güncelleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                if (con.State != ConnectionState.Closed) con.Close();
            }
        }

        public bool KitapSil(Kitaplar k)
        {
            try
            {
                cmd.CommandText ="DELETE FROM kitaplar WHERE kitap_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", k.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Güncelleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Kitaplar> KitapAra(string AnahtarKelime)
        {
            try
            {
                List<Kitaplar> Bulunan = new List<Kitaplar>();
                cmd.CommandText = "SELECT * FROM kitaplar Where kitap_ismi  LIKE @aranan ";
                cmd.Parameters.AddWithValue("@aranan", "%" + AnahtarKelime + "%");
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kitaplar k = new Kitaplar();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.YazarId=reader.GetInt32(2);
                    k.YayinEviId=reader.GetInt32(3);

                    Bulunan.Add(k);
                }
                return Bulunan;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public Kitaplar KitapBul(int id)
        {
            try
            {
                Kitaplar kitap = null;
                cmd.CommandText="SELECT k.kitap_id,k.kitap_ismi,k.sayfa_sayisi,y.yazar_id,y.ad,y.soyad,k.kategori,k.tur,ye.yayinevi_id,ye.yayinevi_adi FROM kitaplar k INNER JOIN yazarlar AS y ON y.yazar_id=k.yazar_id INNER JOIN yayinevleri AS ye ON k.yayinevi_id=ye.yayinevi_id  WHERE kitap_id=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    kitap = new Kitaplar();
                    kitap.ID=reader.GetInt32(0);
                    kitap.Isim=reader.GetString(1);
                    kitap.SayfaSayisi=reader.GetInt32(2);
                    kitap.YazarId = reader.GetInt32(3);
                    kitap.YazarIsmi=reader.GetString(4);
                    kitap.YazarSoyadi=reader.GetString(5);
                    kitap.Kategori=reader.GetString(6);
                    kitap.Tur=reader.GetString(7);
                    kitap.YayinEviId=reader.GetInt32(8);
                    kitap.YayinEviIsmi=reader.GetString(9);

                }
                return kitap;
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }

        }


        #endregion

        #region Üye İşlemleri

        public List<Uyeler> UyeListele()
        {
            try
            {
                List<Uyeler> Uye = new List<Uyeler>();
                cmd.CommandText = "SELECT uye_id,ad,soyad,telefon,email,kayit_tarihi,sifre FROM uyeler  ";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Uyeler u = new Uyeler();
                    u.ID = reader.GetInt32(0);
                    u.Ad = reader.GetString(1);
                    u.Soyad = reader.GetString(2);
                    u.Telefon = reader.IsDBNull(3) ? null : reader.GetString(3); // NULL kontrolü
                    u.Mail = reader.IsDBNull(4) ? null : reader.GetString(4);
                    u.KayitTarihi=reader.GetDateTime(5);
                    u.Sifre=reader.GetInt32(6);
                    Uye.Add(u);
                }
                Console.WriteLine($"UyeListele tamamlandı, eleman sayısı: {Uye.Count}");
                return Uye;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Üye ekleme hatası: {ex.Message}");
                return null;//boş döndürecek
            }
            finally
            {
                con.Close();
            }

        }
        public void UyeYazdir(List<Uyeler> Uye)
        {
            for (int i = 0; i < Uye.Count; i++)
            {
                Console.WriteLine($"{Uye[i].ID} - {Uye[i].Ad} {Uye[i].Soyad} - {Uye[i].Sifre} - {Uye[i].Telefon} - {Uye[i].KayitTarihi}");
            }
        }
        public bool UyeEkle(Uyeler uye)
        {
            try
            {
                cmd.CommandText = "INSERT INTO uyeler (ad, soyad, telefon, email, kayit_tarihi) VALUES (@ad, @soyad, @telefon, @email, @kayitTarihi); SELECT SCOPE_IDENTITY();";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ad", uye.Ad);
                cmd.Parameters.AddWithValue("@soyad", uye.Soyad);
                cmd.Parameters.AddWithValue("@telefon", (object)uye.Telefon ?? DBNull.Value); // NULL kontrolü
                cmd.Parameters.AddWithValue("@email", (object)uye.Mail ?? DBNull.Value); // NULL kontrolü
                cmd.Parameters.AddWithValue("@kayitTarihi", uye.KayitTarihi != default ? uye.KayitTarihi : DateTime.Now);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    uye.ID = Convert.ToInt32(result);
                    Console.WriteLine($"Üye başarıyla eklendi! ID: {uye.ID}");
                    return true;
                }

                Console.WriteLine("Üye eklenirken hata oluştu (ID alınamadı).");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Üye ekleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public Uyeler UyeGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT Uye_id,ad,soyad,telefon FROM uyeler WHERE uye_id=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Uyeler u = new Uyeler();
                while (reader.Read())
                {
                    u.ID = reader.GetInt32(0);
                    u.Ad = reader.GetString(1);
                    u.Soyad=reader.GetString(2);
                    u.Telefon=reader.GetString(3);

                }
                return u;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Üye ekleme hatası: {ex.Message}");
                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool UyeGuncelle(Uyeler u)
        {
            try
            {
                cmd.CommandText = "UPDATE uyeler SET ad = @Isim, soyad= @Soyad, telefon = @Telefon WHERE uye_id= @ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Isim", u.Ad);
                cmd.Parameters.AddWithValue("@Soyad", u.Soyad);
                cmd.Parameters.AddWithValue("@Telefon", u.Telefon);
                cmd.Parameters.AddWithValue("@ID", u.ID);
                con.Open();
                cmd.ExecuteNonQuery();//sadece int olarak yapılan işlemden kaç tane etkilendiğini döner ama veriyi döndürmez
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool UyeSil(int ID)
        {
            try
            {
                cmd.CommandText ="DELETE FROM Uyeler WHERE Uye_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public List<Uyeler> UyeAra(string AnahtarKelime)
        {
            try
            {
                List<Uyeler> Bulunan = new List<Uyeler>();
                cmd.CommandText = "SELECT * FROM uyeler Where ad  LIKE @aranan ";
                cmd.Parameters.AddWithValue("@aranan", "%" + AnahtarKelime + "%");
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Uyeler u = new Uyeler();
                    u.ID = reader.GetInt32(0);
                    u.Ad = reader.GetString(1);
                    u.Soyad= reader.GetString(2);
                    u.Telefon= reader.GetString(3);
                    u.Sifre=reader.GetInt32(4);
                    Bulunan.Add(u);
                }
                return Bulunan;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool UyeGirisi(int ID)
        {
            try
            {
                cmd.CommandText = "SELECT uye_id, ad, soyad FROM uyeler WHERE uye_id = @ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", ID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Console.WriteLine($"Hoşgeldiniz, {reader.GetString(1)} {reader.GetString(2)}");
                    return true;
                }

                Console.WriteLine("Geçersiz ID!");
                return false;
            }
            catch
            {
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public Uyeler UyeBul(int uyeId)
        {
            try
            {
                Uyeler uyeler = null;
                cmd.CommandText="SELECT uye_id, ad, soyad, telefon, email, kayit_tarihi, FROM uyeler WHERE uye_id = @uyeId";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uyeId", uyeId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    uyeler=new Uyeler();
                    uyeler.ID = reader.GetInt32(0);
                    uyeler.Ad = reader.GetString(1);
                    uyeler.Soyad= reader.GetString(2);
                    uyeler.Telefon= reader.GetString(3);
                    uyeler.Mail= reader.GetString(4);
                    uyeler.KayitTarihi=reader.GetDateTime(5);
                    
                }
                return uyeler;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Üye ekleme hatası: {ex.Message}");
                return null;
            }
            finally
            {
                con.Close();
            }
        }
        
        public int GetCezaGun(int uyeId)
        {
            try
            {
                cmd.CommandText = "SELECT ISNULL(SUM(ceza_gun), 0) FROM odunc_alma WHERE uye_id = @uyeId AND iade_tarihi IS NULL";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uyeId", uyeId);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ceza gün hesaplama hatası: {ex.Message}");
                return 0;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KitapOduncAl(int uyeId, int kitapId)
        {
            try
            {
                cmd.CommandText = "INSERT INTO odunc_alma (uye_id, kitap_id, odunc_tarihi, kitap_durum) VALUES (@uyeId, @kitapId, @oduncTarihi, @Ödünçte)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uyeId", uyeId);
                cmd.Parameters.AddWithValue("@kitapId", kitapId);
                cmd.Parameters.AddWithValue("@oduncTarihi", DateTime.Now);


                con.Open();
                int affectedRows = cmd.ExecuteNonQuery();
                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kitap ödünç alma hatası: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }

        public bool KitapUzat(int uyeId, int kitapId)
        {
            try
            {
                cmd.CommandText = "UPDATE odunc_alma SET uzatma_sayisi = uzatma_sayisi + 1, iade_tarihi = DATEADD(day, 14, iade_tarihi) WHERE uye_id = @uyeId AND kitap_id = @kitapId AND iade_tarihi IS NULL AND uzatma_sayisi < 1";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uyeId", uyeId);
                cmd.Parameters.AddWithValue("@kitapId", kitapId);
                con.Open();
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("Kitap uzatma talebi kabul edildi! Yeni iade: 14 gün daha (toplam 28 gün).");
                    return true;
                }
                Console.WriteLine("Uzatma başarısız. Bir kez uzatma hakkınız dolmuş olabilir.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kitap uzatma hatası: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public bool KitapIadeEt(int uyeId, int kitapId, out int gecikmeGun)
        {
            gecikmeGun = 0;
            try
            {
                cmd.CommandText = "UPDATE odunc_alma SET iade_tarihi = @iadeTarihi, Teslim_tarihi = @iadeTarihi, ceza_gun = CASE WHEN DATEDIFF(day, DATEADD(day, 14, odunc_tarihi), @iadeTarihi) > 0 THEN DATEDIFF(day, DATEADD(day, 14 + (uzatma_sayisi * 14), odunc_tarihi), @iadeTarihi) ELSE 0 END WHERE uye_id = @uyeId AND kitap_id = @kitapId AND iade_tarihi IS NULL";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@uyeId", uyeId);
                cmd.Parameters.AddWithValue("@kitapId", kitapId);
                cmd.Parameters.AddWithValue("@iadeTarihi", DateTime.Now);
                con.Open();
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    // Gecikme gününü hesapla
                    cmd.CommandText = "SELECT DATEDIFF(day, DATEADD(day, 14 + (uzatma_sayisi * 14), odunc_tarihi), @iadeTarihi) FROM odunc_alma WHERE uye_id = @uyeId AND kitap_id = @kitapId";
                    object result = cmd.ExecuteScalar();
                    gecikmeGun = result != null && result != DBNull.Value ? Convert.ToInt32(result) > 0 ? Convert.ToInt32(result) : 0 : 0;
                    Console.WriteLine("Kitap başarıyla iade edildi!");
                    if (gecikmeGun > 0)
                    {
                        Console.WriteLine($"Gecikme: {gecikmeGun} gün. Ceza: {gecikmeGun} gün ödünç alamazsınız.");
                    }
                    return true;
                }
                Console.WriteLine("Kitap iade edilemedi. Üye bu kitabı ödünç almamış olabilir.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Kitap iade hatası: {ex.Message}");
                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public int GetUyeId(string ad, string soyad)
        {
            try
            {
                cmd.CommandText = "SELECT TOP 1 uye_id  FROM uyeler WHERE ad = @ad AND soyad = @soyad";
                cmd.Parameters.Clear();
                con.Open();
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad);
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Üye ID alma hatası: {ex.Message}");
                return -1;
            }
            finally
            {
                con.Close();
            }

        }
        #endregion

        #region Ödünç İşlemleri

        // ödünç alma-İade etme
        public List<OduncAlma> OduncKitapListele()
        {
            try
            {
                //Odunc Verildi
                List<OduncAlma> OduncKitap = new List<OduncAlma>();
                cmd.CommandText = "SELECT o.odunc_id,k.kitap_ismi, (u.ad + ' ' + u.soyad) AS [Odunc Alan ], o.kitap_durum, o.Teslim_tarihi " +
                  "FROM odunc_alma AS o " +
                  "JOIN uyeler AS u ON u.uye_id = o.uye_id " +
                  "JOIN kitaplar AS k ON o.kitap_id = k.kitap_id WHERE o.kitap_durum= 'Odunc Verildi'";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    OduncAlma od = new OduncAlma();
                    od.ID=reader.GetInt32(0);
                    od.KitapAdi=reader.GetString(1);
                    od.OduncAlanKisi=reader.GetString(2);
                    od.Durum=reader.GetString(3);
                    od.TeslimTarihi=reader.GetDateTime(4);
                    OduncKitap.Add(od);

                }

                return OduncKitap;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public void OduncKitapYazdır(List<OduncAlma> OduncKitap)
        {
            for (int i = 0; i < OduncKitap.Count; i++)
            {
                Console.WriteLine($"{OduncKitap[i].ID} - {OduncKitap[i].KitapAdi} - {OduncKitap[i].OduncAlanKisi} - {OduncKitap[i].Durum} - {OduncKitap[i].TeslimTarihi}");
            }
        }

        public List<OduncAlma> AlinabilenKitapListesi()
        {
            try
            {
                List<OduncAlma> oduncAlma = new List<OduncAlma>();
                cmd.CommandText ="SELECT o.odunc_id,k.kitap_ismi FROM odunc_alma AS o JOIN kitaplar AS k ON o.kitap_id = k.kitap_id WHERE o.kitap_durum= 'Teslim Edildi'";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    OduncAlma o = new OduncAlma();
                    o.ID=reader.GetInt32(0);
                    o.KitapAdi=reader.GetString(1);
                    oduncAlma.Add(o);
                }
                return oduncAlma;

            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }

        }
        public bool OduncAL(int KitapID, int UyeID)
        {
            try
            {
                con.Open();
                //kitap ödünç alma kaydı ekle
                cmd.CommandText="INSERT INTO odunc_alma (kitap_id,uye_id,odunc_tarihi,iade_tarihi) VALUES (@kitapID,@UyeID,@OduncTarihi,@IadeTarihi) ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@kitapID", KitapID);
                cmd.Parameters.AddWithValue("@UyeID", UyeID);
                cmd.Parameters.AddWithValue("@OduncTarihi", DateTime.Now);
                cmd.Parameters.AddWithValue("@IadeTarihi", DateTime.Now.AddDays(14));
                cmd.ExecuteNonQuery();
                //kitap durumu güncelle
                cmd.CommandText="UPDATE odunc_alma SET kitap_durum= 'Odunc Verildi' WHERE kitap_id=@KitapID ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@KitapID", KitapID);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion

        #region Yazar İşlemleri

        public List<Yazarlar> YazarListesi()
        {
            try
            {
                List<Yazarlar> Yazar = new List<Yazarlar>();
                cmd.CommandText = "SELECT yazar_id,ad,soyad,dogum_yeri,dogum_tarihi FROM yazarlar ";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yazarlar ya = new Yazarlar();
                    ya.ID = reader.GetInt32(0);
                    ya.Ad = reader.GetString(1);
                    ya.Soyad=reader.GetString(3);
                    ya.Sehir_Ulke= reader.GetString(5);
                    ya.DogumTarihi=reader.GetDateTime(6);
                    Yazar.Add(ya);
                }
                return Yazar;

            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public void YazarYazdır(List<Yazarlar> Yazar)
        {
            for (int i = 0; i < Yazar.Count; i++)
            {
                Console.WriteLine($"{Yazar[i].ID} - {Yazar[i].Ad} {Yazar[i].Soyad} - {Yazar[i].Sehir_Ulke} - {Yazar[i].DogumTarihi}");
            }
        }

        public bool YazarEkle(Yazarlar ya)
        {
            try
            {
                if (con.State != ConnectionState.Open)
                {
                    con.Open();// Bağlantı yalnızca burada açılır
                }
                cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM yazarlar WHERE ad = @ad AND soyad = @soyad) " +
                             "BEGIN INSERT INTO yazarlar (ad, soyad) VALUES (@ad, @soyad); SELECT SCOPE_IDENTITY(); END " +
                             "ELSE SELECT yazar_id FROM yazarlar WHERE ad = @ad AND soyad = @soyad;";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ad", ya.Ad);
                cmd.Parameters.AddWithValue("@soyad", ya.Soyad);
                object result = cmd.ExecuteScalar();
                int yazarId = result != DBNull.Value ? Convert.ToInt32(result) : -1;
                if (yazarId == -1)
                {
                    Console.WriteLine("Yazar eklenemedi veya geçerli yazar_id alınamadı.");
                    return false;
                }
                // Console.WriteLine($"Yazar eklendi, yazar_id: {yazarId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yazar ekleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                if (con.State != System.Data.ConnectionState.Closed)
                {
                    con.Close(); // Bağlantı açık ise kapat
                }
            }
        }

        public int GetYazarId(string ad, string soyad)
        {
            try
            {
                cmd.CommandText = "SELECT TOP 1 yazar_id FROM yazarlar WHERE ad = @ad AND soyad = @soyad";
                cmd.Parameters.Clear();
                con.Open();
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad);
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yazar ID alma hatası: {ex.Message}");
                return -1;
            }
            finally
            {
                con.Close();
            }

        }
        public bool YazarGuncelle(int yazarId, Yazarlar yeniYazar)
        {
            try
            {
                if (con.State != ConnectionState.Open) con.Open();
                cmd.CommandText = "UPDATE yazarlar SET ad = @ad, soyad = @soyad WHERE yazar_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", yazarId);
                cmd.Parameters.AddWithValue("@ad", (object)yeniYazar.Ad ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@soyad", (object)yeniYazar.Soyad ?? DBNull.Value);

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows == 0)
                {
                    Console.WriteLine($"Hata: Yazar ID {yazarId} bulunamadı.");
                    return false;
                }
                Console.WriteLine($"Yazar ID {yazarId} başarıyla güncellendi.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yazar güncelleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                if (con.State != ConnectionState.Closed) con.Close();
            }
        }

        #endregion

        #region Yayinevleri İşlemleri
        public List<YayinEvleri> YayinEviListele()
        {
            try
            {
                List<YayinEvleri> YayinEvi = new List<YayinEvleri>();
                cmd.CommandText = "SELECT yayinevi_id,yayinevi_adi,irtibat_numarasi,adres,irtibat_kisisi,bulundugu_il FROM yayinevleri ";
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    YayinEvleri y = new YayinEvleri();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.Telefon=reader.GetString(3);
                    y.Adres= reader.GetString(5);
                    y.YetkiliKisi=reader.GetString(4);
                    y.Sehir=reader.GetString(6);
                    YayinEvi.Add(y);
                }
                return YayinEvi;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public void YayinEviYazdır(List<YayinEvleri> YayinEvi)
        {
            for (int i = 0; i < YayinEvi.Count; i++)
            {
                Console.WriteLine($"{YayinEvi[i].ID} - {YayinEvi[i].Isim} {YayinEvi[i].Telefon} - {YayinEvi[i].YetkiliKisi} - {YayinEvi[i].Sehir}");
            }
        }
        public bool YayineviEkle(string yayineviAdi)
        {
            try
            {
                if (string.IsNullOrEmpty(yayineviAdi))
                {
                    Console.WriteLine("Hata: Yayınevi adı boş olamaz.");
                    return false;
                }

                if (con.State != ConnectionState.Open)
                {
                    con.Open();// Bağlantı yalnızca burada açılır
                }
                cmd.CommandText = "IF NOT EXISTS (SELECT 1 FROM yayinevleri WHERE yayinevi_adi = @yayineviAdi) " +
                                "BEGIN INSERT INTO yayinevleri (yayinevi_adi) VALUES (@yayineviAdi); SELECT SCOPE_IDENTITY(); END " +
                                "ELSE SELECT yayinevi_id FROM yayinevleri WHERE yayinevi_adi = @yayineviAdi;";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@yayineviAdi", yayineviAdi);
                object result = cmd.ExecuteScalar();
                int yayineviId = result != DBNull.Value ? Convert.ToInt32(result) : -1;
                if (yayineviId == -1)
                {
                    Console.WriteLine($"Hata:Yayınevi eklenemedi veya geçerli yayinevi_id alınamadı.Girdi: {yayineviAdi}");
                    return false;
                }
                //   Console.WriteLine($"Yayınevi eklendi, yayinevi_id: {yayineviId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yayınevi ekleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                if (con.State != System.Data.ConnectionState.Closed)
                {
                    con.Close(); // Bağlantı açık ise kapat
                }
            }
        }
        public int GetYayineviId(string yayineviAdi)
        {
            try
            {
                cmd.CommandText = "SELECT TOP 1 yayinevi_id FROM yayinevleri WHERE yayinevi_adi = @yayineviAdi";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@yayineviAdi", yayineviAdi);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) : -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yayınevi ID alma hatası: {ex.Message}");
                return -1;
            }
            finally
            {
                con.Close();
            }
        }
        public YayinEvleri YayinEviGetir(int id)
        {
            try
            {
                cmd.CommandText = "SELECT yayinevi_id,yayinevi_adi,irtibat_numarasi,irtibat_kisisi FROM yayinevleri WHERE yayinevi_id=id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                YayinEvleri y = new YayinEvleri();
                while (reader.Read())
                {
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    y.Telefon = reader.GetString(2);
                    y.YetkiliKisi = reader.GetString(3);

                }
                return y;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        public bool YayineviGuncelle(int yayineviId, string yeniYayineviAdi)
        {
            try
            {
                if (con.State != ConnectionState.Open) con.Open();
                cmd.CommandText = "UPDATE yayinevleri SET yayinevi_adi = @yayineviAdi WHERE yayinevi_id = @id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", yayineviId);
                cmd.Parameters.AddWithValue("@yayineviAdi", (object)yeniYayineviAdi ?? DBNull.Value);

                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows == 0)
                {
                    Console.WriteLine($"Hata: Yayınevi ID {yayineviId} bulunamadı.");
                    return false;
                }
                Console.WriteLine($"Yayınevi ID {yayineviId} başarıyla güncellendi.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Yayınevi güncelleme hatası: {ex.Message}");
                return false;
            }
            finally
            {
                if (con.State != ConnectionState.Closed) con.Close();
            }
        }

        public bool YayinEviSil(YayinEvleri y)
        {
            try
            {
                cmd.CommandText ="DELETE FROM yayinevleri WHERE yayinevi_id=@id";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@id", y.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally
            {
                con.Close();
            }
        }
        public List<YayinEvleri> YayinEviAra(string AnahtarKelime)
        {
            try
            {
                List<YayinEvleri> Bulunan = new List<YayinEvleri>();
                cmd.CommandText = "SELECT * FROM yayinevleri  Where yayinevi_adi  LIKE @aranan ";
                cmd.Parameters.AddWithValue("@aranan", "%" + AnahtarKelime + "%");
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    YayinEvleri y = new YayinEvleri();
                    y.ID = reader.GetInt32(0);
                    y.Isim = reader.GetString(1);
                    Bulunan.Add(y);
                }
                return Bulunan;
            }
            catch
            {

                return null;
            }
            finally
            {
                con.Close();
            }
        }
        #endregion




    }
}

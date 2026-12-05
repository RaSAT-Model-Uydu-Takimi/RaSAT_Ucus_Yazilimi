using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Simulasyon_Genel_Ayarlari_t
    {
        [Category("Bağlantı Ayarları")]
        [DisplayName("COM Port Adı")]
        [Description("Fiziksel veya sanal olarak STM32 cihazının bağlı olduğu seri port.")]
        public string PortAdi { get; set; } = "COM5";

        [Category("Bağlantı Ayarları")]
        [DisplayName("Baud Rate")]
        public int BaudRate { get; set; } = 921600;

        [Category("Bağlantı Ayarları")]
        [DisplayName("Sanal Zaman Adımı (ms)")]
        public double TimeStepMs { get; set; } = 2.0;

        [Category("Bağlantı Ayarları")]
        [DisplayName("Gösterim Referans Sistemi")]
        public Kordinat_Sistemi_t GosterimReferansSistemi { get; set; } = Kordinat_Sistemi_t.BODY_NED;

        [Category("Bağlantı Ayarları")]
        [DisplayName("Dönüş Sırası (Euler)")]
        public Donus_Sirasi_t GosterimDonusSirasi { get; set; } = Donus_Sirasi_t.PRY;

        [Browsable(false)]
        public Cevre_Ayarlari_t CevreAyarlari { get; set; } = new Cevre_Ayarlari_t();

        [Browsable(false)]
        public Batarya_Motor_Ayarlari_t MotorAyarlari { get; set; } = new Batarya_Motor_Ayarlari_t();

        [Browsable(false)]
        public Geometri_Ayarlari_t GeometriAyarlari { get; set; } = new Geometri_Ayarlari_t();

        [Browsable(false)]
        public Faz_Dinamik_Ayarlari_t TasiyiciFaz { get; set; } = new Faz_Dinamik_Ayarlari_t(1.800, 0.0228, 0.0228, 0.009, 0, 0, 0, 0.07, 0.07, 0.0314, 0.1256, 0.0238, 0.1853);

        [Browsable(false)]
        public Faz_Dinamik_Ayarlari_t GorevYukuKapaliFaz { get; set; } = new Faz_Dinamik_Ayarlari_t(1.250, 0.0073, 0.0073, 0.0062, 0, 0, 0, 0.04, 0.04, 0.0314, 0.0, 0.0238, 0.1853);

        [Browsable(false)]
        public Faz_Dinamik_Ayarlari_t GorevYukuAcikFaz { get; set; } = new Faz_Dinamik_Ayarlari_t(1.250, 0.0073, 0.0073, 0.0062, 0, 0, 0, 0.04, 0.04, 0.0314, 0.0, 0.0238, 0.1853);

        [Browsable(false)]
        public Faz_Dinamik_Ayarlari_t ApamAcikFaz { get; set; } = new Faz_Dinamik_Ayarlari_t(1.250, 0.0073, 0.0073, 0.0062, 0, 0, 0, 0.04, 0.04, 0.0314, 0.5026, 0.0238, 0.1853);

        [Browsable(false)]
        public IMU_Tam_Ayarlar_t IMUAyarlari { get; set; } = new IMU_Tam_Ayarlar_t();

        [Browsable(false)]
        public GPS_Tam_Ayarlar_t GPSAyarlari { get; set; } = new GPS_Tam_Ayarlar_t();

        [Browsable(false)]
        public Baro_Tam_Ayarlar_t BaroAyarlari { get; set; } = new Baro_Tam_Ayarlar_t();
        
        [Browsable(false)]
        public Guc_Tam_Ayarlar_t GucAyarlari { get; set; } = new Guc_Tam_Ayarlar_t();

        public void Kaydet()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(this, options);
                File.WriteAllText("ayarlar_config.json", json);
                Console.WriteLine("Ayarlar JSON olarak kaydedildi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ayarlar kaydedilemedi: " + ex.Message);
            }
        }

        public static Simulasyon_Genel_Ayarlari_t Yukle()
        {
            try
            {
                if (File.Exists("ayarlar_config.json"))
                {
                    string json = File.ReadAllText("ayarlar_config.json");
                    var settings = JsonSerializer.Deserialize<Simulasyon_Genel_Ayarlari_t>(json);
                    if (settings != null) return settings;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ayarlar okunamadı: " + ex.Message);
            }
            return new Simulasyon_Genel_Ayarlari_t();
        }
    }

    // =========================================================================
    // FİZİK VE ÇEVRE SINIFLARI (PropertyGrid'de gösterilecek şekilde kategorili)
    // =========================================================================
    public class Fizik_Cevre_Gosterim_Modulu
    {
        private Simulasyon_Genel_Ayarlari_t _root;
        public Fizik_Cevre_Gosterim_Modulu(Simulasyon_Genel_Ayarlari_t root) { _root = root; }

        [Category("1. Çevre Ayarları")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Cevre_Ayarlari_t CevreAyarlari { get { return _root.CevreAyarlari; } set { _root.CevreAyarlari = value; } }

        [Category("2. Batarya ve Motor Ayarları")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Batarya_Motor_Ayarlari_t MotorAyarlari { get { return _root.MotorAyarlari; } set { _root.MotorAyarlari = value; } }

        [Category("3. Fiziksel Boyutlar")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Geometri_Ayarlari_t GeometriAyarlari { get { return _root.GeometriAyarlari; } set { _root.GeometriAyarlari = value; } }

        [Category("4. Faz Dinamikleri (Kütle ve Ataleler)")]
        [DisplayName("1 - Taşıyıcı (Roket İçi)")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Faz_Dinamik_Ayarlari_t TasiyiciFaz { get { return _root.TasiyiciFaz; } set { _root.TasiyiciFaz = value; } }

        [Category("4. Faz Dinamikleri (Kütle ve Ataleler)")]
        [DisplayName("2 - Görev Yükü (Sigma Kapalı)")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Faz_Dinamik_Ayarlari_t GorevYukuKapaliFaz { get { return _root.GorevYukuKapaliFaz; } set { _root.GorevYukuKapaliFaz = value; } }

        [Category("4. Faz Dinamikleri (Kütle ve Ataleler)")]
        [DisplayName("3 - Görev Yükü (Sigma Açık)")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Faz_Dinamik_Ayarlari_t GorevYukuAcikFaz { get { return _root.GorevYukuAcikFaz; } set { _root.GorevYukuAcikFaz = value; } }

        [Category("4. Faz Dinamikleri (Kütle ve Ataleler)")]
        [DisplayName("4 - APAM (Paraşüt Açık)")]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public Faz_Dinamik_Ayarlari_t ApamAcikFaz { get { return _root.ApamAcikFaz; } set { _root.ApamAcikFaz = value; } }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Cevre_Ayarlari_t
    {
        [DisplayName("1. Yerçekimi İvmesi (m/s2)")] public double Yercekimi { get; set; } = 9.80084;
        [DisplayName("2. Hava Yoğunluğu (kg/m3)")] public double HavaYogunlugu { get; set; } = 1.1;
        [DisplayName("3. Sürtünme Katsayısı (Cd)")] public double SurtunmeCd { get; set; } = 1.5;
        [DisplayName("4. Zemin Rakımı (m)")] public double ZeminRakimi { get; set; } = 980.0;
        [DisplayName("5. Başlangıç İrtifası (m)")] public double BaslangicYuksekligi { get; set; } = 1000.0;
        [DisplayName("6. Manyetik Alan X (uT)")] public double MagX { get; set; } = 24.0;
        [DisplayName("7. Manyetik Alan Y (uT)")] public double MagY { get; set; } = 2.0;
        [DisplayName("8. Manyetik Alan Z (uT)")] public double MagZ { get; set; } = 40.0;
        
        [Category("Atmosferik Koşullar")]
        [DisplayName("Deniz Seviyesi Basıncı (Pa)")] public double DenizSeviyesiBasinci { get; set; } = 101325.0;
        [Category("Atmosferik Koşullar")]
        [DisplayName("Sıcaklık Düşüş Oranı (Lapse Rate)")] public double SicaklikLapseRate { get; set; } = 0.0065;

        [Category("Coğrafi Başlangıç Noktası")]
        [DisplayName("GPS Başlangıç Enlemi")] public double GpsBaslangicEnlem { get; set; } = 38.83;
        [Category("Coğrafi Başlangıç Noktası")]
        [DisplayName("GPS Başlangıç Boylamı")] public double GpsBaslangicBoylam { get; set; } = 33.29;

        public override string ToString() => "Çevre Sabitleri";
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Batarya_Motor_Ayarlari_t
    {
        [DisplayName("Motor KV Değeri")] public double MotorKV { get; set; } = 1800.0;
        [DisplayName("Pervane Yük Verimi (0-1)")] public double MotorYukVerimi { get; set; } = 0.788;
        [DisplayName("İtki Katsayısı")] public double ItkiKatsayisi { get; set; } = 1.5e-8;
        [DisplayName("Yaw Tork Katsayısı")] public double YawTorkKatsayisi { get; set; } = 1.2e-9;
        [DisplayName("Motor Tepki Süresi (Tau sn)")] public double MotorTepkiSuresi { get; set; } = 0.06;
        [DisplayName("Rotasyonel Sönümleme Katsayısı")] public double RotasyonelSonumlemeKatsayisi { get; set; } = 0.01;
        
        [DisplayName("Tam Dolu Voltaj (V)")] public double DoluVoltaj { get; set; } = 16.8;
        [DisplayName("Boş Voltaj (V)")] public double BosVoltaj { get; set; } = 13.0;
        [DisplayName("Batarya Kapasitesi (mAh)")] public double Kapasite { get; set; } = 4000.0;
        [DisplayName("Batarya İç Direnci (Ohm)")] public double IcDirenc { get; set; } = 0.02;
        [DisplayName("Elektronik Boş Akım (A)")] public double ElektronikBosAkim { get; set; } = 0.5;

        public override string ToString() => "Tahrik ve Enerji Sistemi";
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Geometri_Ayarlari_t
    {
        [DisplayName("Motor Kol Uzunluğu (m)")] public double MotorKolUzunlugu { get; set; } = 0.15036;
        [DisplayName("Motor Z Kayması (m)")] public double MotorZKaymasi { get; set; } = 0.12880;
        [DisplayName("Taban Yarıçapı (m)")] public double TabanYaricapi { get; set; } = 0.070;
        [DisplayName("Taban Z Kayması (m)")] public double TabanZKaymasi { get; set; } = -0.1262;

        public override string ToString() => "Fiziksel Boyutlar";
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Faz_Dinamik_Ayarlari_t
    {
        public Faz_Dinamik_Ayarlari_t() { }
        public Faz_Dinamik_Ayarlari_t(double k, double ix, double iy, double iz, double ixy, double ixz, double iyz, double ax, double ay, double az, double ap, double zMerkez, double zParasut)
        {
            Kutle_kg = k; Ixx = ix; Iyy = iy; Izz = iz; Ixy = ixy; Ixz = ixz; Iyz = iyz;
            AlanX = ax; AlanY = ay; AlanZ = az; AktifParasutAlani = ap;
            AeroMerkezZ = zMerkez; ParasutBaglantiZ = zParasut;
        }

        [DisplayName("1. Kütle (kg)")] public double Kutle_kg { get; set; }
        [DisplayName("2. Eylemsizlik Ixx")] public double Ixx { get; set; }
        [DisplayName("2. Eylemsizlik Iyy")] public double Iyy { get; set; }
        [DisplayName("2. Eylemsizlik Izz")] public double Izz { get; set; }
        [DisplayName("3. Çapraz Eylemsizlik Ixy")] public double Ixy { get; set; }
        [DisplayName("3. Çapraz Eylemsizlik Ixz")] public double Ixz { get; set; }
        [DisplayName("3. Çapraz Eylemsizlik Iyz")] public double Iyz { get; set; }
        [DisplayName("4. Rüzgar Alanı X (m2)")] public double AlanX { get; set; }
        [DisplayName("4. Rüzgar Alanı Y (m2)")] public double AlanY { get; set; }
        [DisplayName("4. Rüzgar Alanı Z (m2)")] public double AlanZ { get; set; }
        [DisplayName("5. Paraşüt Alanı (m2)")] public double AktifParasutAlani { get; set; }
        [DisplayName("6. Aerodinamik Merkez Z")] public double AeroMerkezZ { get; set; }
        [DisplayName("6. Paraşüt Bağlantı Z")] public double ParasutBaglantiZ { get; set; }

        public override string ToString() => $"{Kutle_kg} kg";
    }

    // =========================================================================
    // SENSÖR HATA PROFİLLERİ
    // =========================================================================

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Olcum_Ekseni_Ayarlari_t
    {
        public Olcum_Ekseni_Ayarlari_t() { }
        public Olcum_Ekseni_Ayarlari_t(double gurultu, double bias = 0)
        {
            TermalGurultuStdDev = gurultu;
            MutlakHata = bias;
        }

        [DisplayName("1. Bağıl Hata Çarpanı (Scale)")] public double BagilHataCarpani { get; set; } = 1.0;
        [DisplayName("2. Mutlak Hata (Bias)")] public double MutlakHata { get; set; } = 0.0;
        [DisplayName("3. Termal Gürültü (StdDev)")] public double TermalGurultuStdDev { get; set; } = 0.0;
        [DisplayName("4. Darbe İhtimali Pct (Spike %0-1)")] public double DarbeIhtimaliPct { get; set; } = 0.0;
        [DisplayName("5. Darbe Şiddeti (Spike Genliği)")] public double DarbeSiddeti { get; set; } = 0.0;

        public override string ToString() => $"Gürültü: {TermalGurultuStdDev}, Bias: {MutlakHata}";
    }

    public class IMU_Tam_Ayarlar_t
    {
        [Category("1. İvmeölçer (Accelerometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t AccX { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.2500);
        [Category("1. İvmeölçer (Accelerometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t AccY { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.2500);
        [Category("1. İvmeölçer (Accelerometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t AccZ { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.2500);

        [Category("2. Jiroskop (Gyroscope)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t GyroX { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0010, 0.01);
        [Category("2. Jiroskop (Gyroscope)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t GyroY { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0010, 0.01);
        [Category("2. Jiroskop (Gyroscope)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t GyroZ { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0010, 0.01);

        [Category("3. Manyetometre (Magnetometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t MagX { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0500);
        [Category("3. Manyetometre (Magnetometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t MagY { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0500);
        [Category("3. Manyetometre (Magnetometer)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t MagZ { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0500);
    }

    public class GPS_Tam_Ayarlar_t
    {
        [Category("1. Konum (Lat/Lon/Alt)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Enlem { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0100);
        [Category("1. Konum (Lat/Lon/Alt)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Boylam { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0100);
        [Category("1. Konum (Lat/Lon/Alt)")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Irtifa { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0100);
        [Category("2. Hız")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t YatayHiz { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0100);
    }

    public class Baro_Tam_Ayarlar_t
    {
        [Category("1. Basınç ve Sıcaklık")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Basinc { get; set; } = new Olcum_Ekseni_Ayarlari_t(2.0);
        [Category("1. Basınç ve Sıcaklık")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Sicaklik { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.0);
    }

    public class Guc_Tam_Ayarlar_t
    {
        [Category("1. Elektriksel Ölçümler")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Voltaj { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.05);
        [Category("1. Elektriksel Ölçümler")] [TypeConverter(typeof(ExpandableObjectConverter))]
        public Olcum_Ekseni_Ayarlari_t Akim { get; set; } = new Olcum_Ekseni_Ayarlari_t(0.1);
    }
}




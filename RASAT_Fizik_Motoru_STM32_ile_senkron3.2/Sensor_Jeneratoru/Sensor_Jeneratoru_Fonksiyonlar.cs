using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Sensor_Jeneratoru_Fonksiyonlar
    {
        private static readonly Random rand = new Random();
        private static readonly object randLock = new object();

        public static double RastgeleSayiVer()
        {
            lock (randLock)
            {
                return rand.NextDouble();
            }
        }

        public static double GenerateGaussianNoise(double mean, double stdDev)
        {
            if (stdDev <= 0.0) return mean;
            double u1 = 1.0 - RastgeleSayiVer();
            double u2 = 1.0 - RastgeleSayiVer();
            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
            return mean + stdDev * randStdNormal;
        }

        public static void Ivme_Uret(Uydu_Dinamik_Durum_t durum, IMU_Modulu imu, ref Alim_Paketi_t gecmis_paket)
        {
            if (imu.IletisimKoptu) return;

            // 1. Dünya referanslı ivmeyi al ve Yerçekimini (Gravity) ekle
            Vektor_t ivme_dunya = durum.Ivme_m_s2 + new Vektor_t(0, 0, Fizik_Isleticileri_Sabitler.GRAVITY_M_S2, Kordinat_Sistemi_t.DUNYA_ENU);

            // 2. Dünya eksenindeki bu ivmeyi, Uydunun o anki yönelimine (Kuaterniyon) göre Gövde (Body) eksenine çevir
            Vektor_t ivme_body = Tercuman.ReferansDonustur(ivme_dunya, Kordinat_Sistemi_t.BODY_ENU, durum.Yonelim);

            // 3. Değerleri G cinsine çevirmek için yerçekimi sabitine böl
            double g_bolucu = Fizik_Isleticileri_Sabitler.GRAVITY_M_S2;

            // 4. Her bir eksene kendi hata profilini uygulayıp, ardından STM32'nin okuyacağı (short) LSB değerine dönüştür
            double ax_raw = (imu.AccX.DegeriBoz(ivme_body.X) / g_bolucu) * Sensor_Jeneratoru_Sabitler.MPU9250_ACCEL_LSB_PER_G;
            double ay_raw = (imu.AccY.DegeriBoz(ivme_body.Y) / g_bolucu) * Sensor_Jeneratoru_Sabitler.MPU9250_ACCEL_LSB_PER_G;
            double az_raw = (imu.AccZ.DegeriBoz(ivme_body.Z) / g_bolucu) * Sensor_Jeneratoru_Sabitler.MPU9250_ACCEL_LSB_PER_G;

            gecmis_paket.acc_x = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, ax_raw));
            gecmis_paket.acc_y = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, ay_raw));
            gecmis_paket.acc_z = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, az_raw));
        }

        public static void Jiroskop_Uret(Uydu_Dinamik_Durum_t durum, IMU_Modulu imu, ref Alim_Paketi_t gecmis_paket)
        {
            if (imu.IletisimKoptu) return;

            // 1. Açısal hız gövde (body) ekseninde radyan/saniye cinsindendir.
            Vektor_t gyro_body_rad = durum.Acisal_Hiz_rad_s; // Bu zaten BODY_ENU'dadır.

            // 2. Radyanı dereceye (degrees per second - dps) çevir
            double rad_to_deg = 180.0 / Math.PI;
            double dps_x = gyro_body_rad.X * rad_to_deg;
            double dps_y = gyro_body_rad.Y * rad_to_deg;
            double dps_z = gyro_body_rad.Z * rad_to_deg;

            // 3. Hata profilini dps üzerinden uygula ve LSB'ye dönüştür
            double gx_raw = imu.GyroX.DegeriBoz(dps_x) * Sensor_Jeneratoru_Sabitler.MPU9250_GYRO_LSB_PER_DPS;
            double gy_raw = imu.GyroY.DegeriBoz(dps_y) * Sensor_Jeneratoru_Sabitler.MPU9250_GYRO_LSB_PER_DPS;
            double gz_raw = imu.GyroZ.DegeriBoz(dps_z) * Sensor_Jeneratoru_Sabitler.MPU9250_GYRO_LSB_PER_DPS;

            gecmis_paket.gyro_x = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, gx_raw));
            gecmis_paket.gyro_y = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, gy_raw));
            gecmis_paket.gyro_z = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, gz_raw));
        }

        public static void Manyetometre_Uret(Uydu_Dinamik_Durum_t durum, IMU_Modulu imu, ref Alim_Paketi_t gecmis_paket)
        {
            if (imu.IletisimKoptu) return;

            // 1. Dünyanın Sabit Manyetik Alanı (DUNYA_ENU formatında)
            Vektor_t mag_earth = Fizik_Isleticileri_Sabitler.MAG_FIELD_dunya;
            
            // 2. Dünyadan Doğrudan Sensörün Baktığı Eksene (BODY_NED) Çevir
            // AK8963 donanım tasarımı ENU'ya göre tam olarak NED dizilimine sahiptir (X=Ön, Y=Sağ, Z=Aşağı).
            // Dolayısıyla ekstra hiçbir çaprazlama vs yapmaya gerek kalmadan doğrudan Tercüman'a işi bırakıyoruz.
            Vektor_t mag_sensor = Tercuman.ReferansDonustur(mag_earth, Kordinat_Sistemi_t.BODY_NED, durum.Yonelim);
            
            // 3. Eksen hatalarını (Gürültü, vs.) uygula
            double mag_x_raw = imu.MagX.DegeriBoz(mag_sensor.X); 
            double mag_y_raw = imu.MagY.DegeriBoz(mag_sensor.Y); 
            double mag_z_raw = imu.MagZ.DegeriBoz(mag_sensor.Z); 
            
            // 4. LSB'ye Dönüştür
            double mx_raw = mag_x_raw / Sensor_Jeneratoru_Sabitler.AK8963_MAG_UT_PER_LSB;
            double my_raw = mag_y_raw / Sensor_Jeneratoru_Sabitler.AK8963_MAG_UT_PER_LSB;
            double mz_raw = mag_z_raw / Sensor_Jeneratoru_Sabitler.AK8963_MAG_UT_PER_LSB;

            gecmis_paket.mag_x = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, mx_raw));
            gecmis_paket.mag_y = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, my_raw));
            gecmis_paket.mag_z = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, mz_raw));
        }

        public static void Barometre_Uret(Uydu_Dinamik_Durum_t durum, Baro_Modulu baro, ref Alim_Paketi_t gecmis_paket)
        {
            if (baro.IletisimKoptu) return;

            // 1. Gerçek irtifayı fizik motorundan (Z ekseni konumu) al
            double gercek_irtifa = durum.Konum_m.Z;
            
            // Gerçek sıcaklığı standart atmosfer modeline göre hesapla
            double gercek_sicaklik = 15.0 - (Fizik_Isleticileri_Sabitler.SICAKLIK_LAPSE_RATE * gercek_irtifa); 

            // 2. Gerçek irtifayı Standart Barometrik Formül ile Kusursuz Basınca (Pascal) çevir
            double kusursuz_basinc = Fizik_Isleticileri_Sabitler.DENIZ_SEVIYESI_BASINCI_PA * Math.Pow(1.0 - (Fizik_Isleticileri_Sabitler.SICAKLIK_LAPSE_RATE * gercek_irtifa) / 288.15, 5.25588);

            // 3. Sensör hata profilini DOĞRUDAN ölçülen fiziksel büyüklüğe (Basınç) uygula
            double bozuk_basinc = baro.Basinc.DegeriBoz(kusursuz_basinc);

            if (bozuk_basinc < 0.0 || double.IsNaN(bozuk_basinc)) bozuk_basinc = 0.0;
            gecmis_paket.basinc = (uint)(bozuk_basinc * 100.0); // STM32 tarafında 100'e bölünecek (0.01 Pa çözünürlük)

            // 4. Sıcaklık (°C) hata profilini uygula ve x100 (virgülden sonraki 2 haneyi koruma) ile short'a atama
            double bozuk_sicaklik = baro.Sicaklik.DegeriBoz(gercek_sicaklik);
            gecmis_paket.sicaklik = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, bozuk_sicaklik * 100.0));
        }

        public static void GPS_Uret(Uydu_Dinamik_Durum_t durum, GPS_Modulu gps, ref Alim_Paketi_t gecmis_paket)
        {
            if (gps.IletisimKoptu) return;

            // 1. Referans Noktası (Aksaray Atış Alanı vb.)
            double ref_enlem = Fizik_Isleticileri_Sabitler.GPS_BASLANGIC_ENLEM;
            double ref_boylam = Fizik_Isleticileri_Sabitler.GPS_BASLANGIC_BOYLAM;

            // 2. ENU Metre -> Enlem/Boylam Derece
            double metre_per_derece = 111139.0; // Ekvatorda 1 derece yaklaşık 111km'dir
            // ENU'da Y ekseni Kuzey'dir (Enlem)
            double gercek_enlem = ref_enlem + (durum.Konum_m.Y / metre_per_derece);
            double cos_enlem = Math.Cos(ref_enlem * Math.PI / 180.0);
            // ENU'da X ekseni Doğu'dur (Boylam)
            double gercek_boylam = ref_boylam + (durum.Konum_m.X / (metre_per_derece * cos_enlem));

            // 3. Konum Hatalarını Uygula
            double bozuk_enlem = gps.Enlem.DegeriBoz(gercek_enlem);
            double bozuk_boylam = gps.Boylam.DegeriBoz(gercek_boylam);
            
            // 4. LSB Formatına (x 10^7) dönüştür
            gecmis_paket.gps_lat = (int)(bozuk_enlem * 10000000.0);
            gecmis_paket.gps_lon = (int)(bozuk_boylam * 10000000.0);

            // 5. İrtifa (Metre -> Milimetre)
            double gercek_irtifa = durum.Konum_m.Z;
            double bozuk_irtifa = gps.Irtifa.DegeriBoz(gercek_irtifa);
            gecmis_paket.gps_alt = (int)(bozuk_irtifa * 1000.0);

            // 6. YATAY HIZ
            double gercek_yatay_hiz = Math.Sqrt((durum.Hiz_m_s.X * durum.Hiz_m_s.X) + 
                                                (durum.Hiz_m_s.Y * durum.Hiz_m_s.Y));
            
            double bozuk_yatay_hiz = gps.Yatay_Hiz.DegeriBoz(gercek_yatay_hiz);

            if (bozuk_yatay_hiz < 0.0) { bozuk_yatay_hiz = 0.0; }
            double vel_raw = bozuk_yatay_hiz * 100.0;
            gecmis_paket.gps_vel = (short)Math.Max(Int16.MinValue, Math.Min(Int16.MaxValue, vel_raw));
        }

        public static void Guc_Uret(Uydu_Dinamik_Durum_t durum, Guc_Modulu guc, ref Alim_Paketi_t gecmis_paket)
        {
            if (guc.IletisimKoptu) return;

            // 1. Fiziksel kusursuz değerleri oku
            double gercek_voltaj = durum.Batarya_Voltaj_V;
            double gercek_akim = durum.Batarya_Akim_A;

            // 2. Sensör gürültüsü / kalibrasyon hatalarını uygula
            double bozuk_voltaj = guc.Voltaj.DegeriBoz(gercek_voltaj);
            double bozuk_akim = guc.Akim.DegeriBoz(gercek_akim);

            if (bozuk_voltaj < 0.0) bozuk_voltaj = 0.0;
            if (bozuk_akim < 0.0) bozuk_akim = 0.0;

            // 3. Donanım yapısına dönüştür (mV ve mA birimlerinde)
            double bv_raw = bozuk_voltaj * 1000.0;
            double ba_raw = bozuk_akim * 1000.0;
            
            gecmis_paket.bat_v = (ushort)Math.Max(UInt16.MinValue, Math.Min(UInt16.MaxValue, bv_raw));
            gecmis_paket.bat_a = (int)Math.Max(Int32.MinValue, Math.Min(Int32.MaxValue, ba_raw));
        }
    }
}




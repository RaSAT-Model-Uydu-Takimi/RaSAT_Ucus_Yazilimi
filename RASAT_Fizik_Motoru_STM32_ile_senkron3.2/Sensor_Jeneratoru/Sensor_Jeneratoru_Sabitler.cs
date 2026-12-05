using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Sensor_Jeneratoru_Sabitler
    {
        // LSB Dönüşüm Çarpanları (STM32 Sürücü Uyumlu)
        public const double MPU9250_ACCEL_LSB_PER_G = 2048.0;     // ±16g aralığı için LSB çarpanı
        public const double MPU9250_GYRO_LSB_PER_DPS = 16.4;      // ±2000 dps aralığı için LSB çarpanı
        public const double AK8963_MAG_UT_PER_LSB = 0.15;         // AK8963 16-bit çözünürlük çarpanı (uT/LSB)

        private static Simulasyon_Genel_Ayarlari_t guncelAyarlar = new Simulasyon_Genel_Ayarlari_t();

        public static void SensorAyarlariniUygula(Simulasyon_Genel_Ayarlari_t ayarlar)
        {
            if (ayarlar != null)
                guncelAyarlar = ayarlar;
        }

        private static void HataUygula(OlcumHataProfili hedef, Olcum_Ekseni_Ayarlari_t kaynak)
        {
            hedef.BagilHataCarpani = kaynak.BagilHataCarpani;
            hedef.MutlakHata = kaynak.MutlakHata;
            hedef.TermalGurultuStdDev = kaynak.TermalGurultuStdDev;
            hedef.DarbeIhtimaliPct = kaynak.DarbeIhtimaliPct;
            hedef.DarbeSiddeti = kaynak.DarbeSiddeti;
        }

        public static void ProfilleriYukle(
            ref IMU_Modulu IMU, 
            ref Baro_Modulu Baro, 
            ref GPS_Modulu GPS, 
            ref Guc_Modulu Guc)
        {
            // =================================================================
            // 1. IMU (MPU9250 & AK8963) SENSÖRÜ AYARLARI
            // =================================================================
            IMU = new IMU_Modulu(); 
            IMU.IletisimKoptu = false;

            HataUygula(IMU.AccX, guncelAyarlar.IMUAyarlari.AccX);
            HataUygula(IMU.AccY, guncelAyarlar.IMUAyarlari.AccY);
            HataUygula(IMU.AccZ, guncelAyarlar.IMUAyarlari.AccZ);

            HataUygula(IMU.GyroX, guncelAyarlar.IMUAyarlari.GyroX);
            HataUygula(IMU.GyroY, guncelAyarlar.IMUAyarlari.GyroY);
            HataUygula(IMU.GyroZ, guncelAyarlar.IMUAyarlari.GyroZ);

            HataUygula(IMU.MagX, guncelAyarlar.IMUAyarlari.MagX);
            HataUygula(IMU.MagY, guncelAyarlar.IMUAyarlari.MagY);
            HataUygula(IMU.MagZ, guncelAyarlar.IMUAyarlari.MagZ);


            // =================================================================
            // 2. BAROMETRE (BMP280) SENSÖRÜ AYARLARI
            // =================================================================
            Baro = new Baro_Modulu();
            Baro.IletisimKoptu = false;
            
            HataUygula(Baro.Basinc, guncelAyarlar.BaroAyarlari.Basinc);
            HataUygula(Baro.Sicaklik, guncelAyarlar.BaroAyarlari.Sicaklik);


            // =================================================================
            // 3. GPS (NEO-M8N) SENSÖRÜ AYARLARI
            // =================================================================
            GPS = new GPS_Modulu();
            GPS.IletisimKoptu = false;

            HataUygula(GPS.Enlem, guncelAyarlar.GPSAyarlari.Enlem);
            HataUygula(GPS.Boylam, guncelAyarlar.GPSAyarlari.Boylam);
            HataUygula(GPS.Irtifa, guncelAyarlar.GPSAyarlari.Irtifa);
            HataUygula(GPS.Yatay_Hiz, guncelAyarlar.GPSAyarlari.YatayHiz);


            // =================================================================
            // 4. GÜÇ (INA219) SENSÖRÜ AYARLARI
            // =================================================================
            Guc = new Guc_Modulu();
            Guc.IletisimKoptu = false;

            HataUygula(Guc.Voltaj, guncelAyarlar.GucAyarlari.Voltaj);
            HataUygula(Guc.Akim, guncelAyarlar.GucAyarlari.Akim);
        }
    }
}




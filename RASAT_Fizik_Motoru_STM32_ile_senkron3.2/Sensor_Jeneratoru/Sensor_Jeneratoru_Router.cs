using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Sensor_Jeneratoru_Router
    {
        public static IMU_Modulu IMU = new IMU_Modulu();
        public static Baro_Modulu Baro = new Baro_Modulu();
        public static GPS_Modulu GPS = new GPS_Modulu();
        public static Guc_Modulu Guc = new Guc_Modulu();

        private static Alim_Paketi_t gecmis_paket = new Alim_Paketi_t();

        // ------------------------------------------------------------------
        // VARSAYILAN (FABRİKA) SENSÖR PROFİLLERİNİ BAŞLAT
        // ------------------------------------------------------------------
        public static void FabrikaAyarlarinaDon()
        {
            Sensor_Jeneratoru_Sabitler.ProfilleriYukle(ref IMU, ref Baro, ref GPS, ref Guc);
        }

        // ------------------------------------------------------------------
        // PAKET DOLDURMA ANA FONKSİYONU
        // ------------------------------------------------------------------
        public static void Paket_Icin_Veri_Uret(Uydu_Dinamik_Durum_t durum, ref Alim_Paketi_t paket)
        {
            Sensor_Jeneratoru_Fonksiyonlar.Ivme_Uret(durum, IMU, ref gecmis_paket);
            Sensor_Jeneratoru_Fonksiyonlar.Jiroskop_Uret(durum, IMU, ref gecmis_paket);
            Sensor_Jeneratoru_Fonksiyonlar.Manyetometre_Uret(durum, IMU, ref gecmis_paket);
            Sensor_Jeneratoru_Fonksiyonlar.Barometre_Uret(durum, Baro, ref gecmis_paket);
            Sensor_Jeneratoru_Fonksiyonlar.GPS_Uret(durum, GPS, ref gecmis_paket);
            Sensor_Jeneratoru_Fonksiyonlar.Guc_Uret(durum, Guc, ref gecmis_paket);

            // Hesaplanan gecmis_paket değerlerini asıl gönderilecek pakete aktar
            paket.acc_x = gecmis_paket.acc_x;
            paket.acc_y = gecmis_paket.acc_y;
            paket.acc_z = gecmis_paket.acc_z;
            
            paket.gyro_x = gecmis_paket.gyro_x;
            paket.gyro_y = gecmis_paket.gyro_y;
            paket.gyro_z = gecmis_paket.gyro_z;
            
            paket.mag_x = gecmis_paket.mag_x;
            paket.mag_y = gecmis_paket.mag_y;
            paket.mag_z = gecmis_paket.mag_z;

            paket.basinc = gecmis_paket.basinc;
            paket.sicaklik = gecmis_paket.sicaklik;

            paket.gps_lat = gecmis_paket.gps_lat;
            paket.gps_lon = gecmis_paket.gps_lon;
            paket.gps_alt = gecmis_paket.gps_alt;
            paket.gps_vel = gecmis_paket.gps_vel;

            paket.bat_v = gecmis_paket.bat_v;
            paket.bat_a = gecmis_paket.bat_a;
        }
    }
}




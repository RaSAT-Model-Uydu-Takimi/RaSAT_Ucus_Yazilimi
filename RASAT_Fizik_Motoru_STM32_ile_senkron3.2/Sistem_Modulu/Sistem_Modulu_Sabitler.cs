using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Sistem_Sabitleri
    {
        public static readonly Alim_Paketi_t ALARM_PAKETI;
        public static readonly Alim_Paketi_t BAS_PAKETI;

        static Sistem_Sabitleri()
        {
            var alarm = new Alim_Paketi_t
            {
                header = PaketSabitleri.PAKET_HEADER,
                index = 0,
                acc_x = 0, acc_y = 0, acc_z = 0,
                gyro_x = 0, gyro_y = 0, gyro_z = 0,
                mag_x = 0, mag_y = 0, mag_z = 0,
                basinc = 0, sicaklik = 0,
                gps_lat = 0, gps_lon = 0, gps_alt = 0, gps_vel = 0,
                bat_v = 0, bat_a = 0,
                rezerve = PaketSabitleri.PAKET_NACK // ISTE KUCUK AMA OLUMCUL HATA BURADAYDI!
            };
            byte[] alarmBytes = Haberlesme_Fonksiyonlari.StructToBytes(alarm);
            alarm.checksum = Haberlesme_Fonksiyonlari.Checksum_Hesapla(alarmBytes, alarmBytes.Length - 1);
            ALARM_PAKETI = alarm;

            var bas = new Alim_Paketi_t
            {
                header = PaketSabitleri.PAKET_HEADER,
                index = 1,
                acc_x = 0, acc_y = 0, acc_z = 0,
                gyro_x = 0, gyro_y = 0, gyro_z = 0,
                mag_x = 0, mag_y = 0, mag_z = 0,
                basinc = 0, sicaklik = 0,
                gps_lat = 0, gps_lon = 0, gps_alt = 0, gps_vel = 0,
                bat_v = 0, bat_a = 0,
                rezerve = 0
            };
            byte[] basBytes = Haberlesme_Fonksiyonlari.StructToBytes(bas);
            bas.checksum = Haberlesme_Fonksiyonlari.Checksum_Hesapla(basBytes, basBytes.Length - 1);
            BAS_PAKETI = bas;
        }
    }
}

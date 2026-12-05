using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Loglama_Modulu_Fonksiyonlar
    {
        public static string CSV_Haberlesme_BaslikVer()
        {
            return "Sanal Zaman(sn),Giden Saat,Giden Header,Giden Index,AccX,AccY,AccZ,GyroX,GyroY,GyroZ,MagX,MagY,MagZ,Basinc,Sicaklik,GpsLat,GpsLon,GpsAlt,GpsVel,BatV,BatA,Rezerve,Giden Checksum," +
                   "Gelen Saat,Gelen Header,Gelen Index,MI1,MI2,MI3,MI4,DurumBayraklari,Gelen Checksum";
        }

        public static string CSV_Haberlesme_SatirOlustur(Haberlesme_Log_Tasiyici_t log)
        {
            var gln = log.GelenPaket;
            var gdn = log.GidenPaket;
            
            string satirGiden = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:F3},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}",
                log.SanalZaman_sn, log.ZamanGiden, gdn.header, gdn.index, gdn.acc_x, gdn.acc_y, gdn.acc_z, gdn.gyro_x, gdn.gyro_y, gdn.gyro_z, gdn.mag_x, gdn.mag_y, gdn.mag_z, gdn.basinc, gdn.sicaklik, gdn.gps_lat, gdn.gps_lon, gdn.gps_alt, gdn.gps_vel, gdn.bat_v, gdn.bat_a, gdn.rezerve, gdn.checksum);
            
            string satirGelen = $"{log.ZamanGelen},{gln.header},{gln.index},{gln.mi1},{gln.mi2},{gln.mi3},{gln.mi4},{gln.durum_bayraklari},{gln.checksum}";
            
            return $"{satirGiden},{satirGelen}";
        }

        public static string CSV_Fizik_BaslikVer()
        {
            return "Index;SanalZaman(sn);Saat;PosX;PosY;PosZ;VelX;VelY;VelZ;AccX;AccY;AccZ;Qw;Qx;Qy;Qz;Pitch;Roll;Yaw;wX;wY;wZ;BatVolt;BatAmp;Tuketilen_mAh";
        }

        public static string CSV_Fizik_SatirOlustur(Fizik_Log_Tasiyici_t log)
        {
            var t = log.GercekDurum;
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0};{1:F3};{2};" +
                "{3:F3};{4:F3};{5:F3};{6:F3};{7:F3};{8:F3};{9:F3};{10:F3};{11:F3};{12:F5};{13:F5};{14:F5};{15:F5};{16:F3};{17:F3};{18:F3};" +
                "{19:F3};{20:F3};{21:F3};{22:F3};{23:F3};{24:F3}",
                log.Index, log.SanalZaman_sn, log.Zaman,
                t.Konum_m.X, t.Konum_m.Y, t.Konum_m.Z,
                t.Hiz_m_s.X, t.Hiz_m_s.Y, t.Hiz_m_s.Z,
                t.Ivme_m_s2.X, t.Ivme_m_s2.Y, t.Ivme_m_s2.Z,
                t.Yonelim.W, t.Yonelim.X, t.Yonelim.Y, t.Yonelim.Z,
                t.Yonelim_Acilari_deg.Pitch, t.Yonelim_Acilari_deg.Roll, t.Yonelim_Acilari_deg.Yaw,
                t.Acisal_Hiz_rad_s.X * (180.0/Math.PI), t.Acisal_Hiz_rad_s.Y * (180.0/Math.PI), t.Acisal_Hiz_rad_s.Z * (180.0/Math.PI),
                t.Batarya_Voltaj_V, t.Batarya_Akim_A, t.Tuketilen_mAh);
        }

        public static string CSV_Mudahale_BaslikVer()
        {
            return "Index;SanalZaman(sn);Saat;RuzgarX;RuzgarY;RuzgarZ;KuvvetX;KuvvetY;KuvvetZ;TorkX;TorkY;TorkZ;M1Verim;M2Verim;M3Verim;M4Verim;M1Limit;M2Limit;M3Limit;M4Limit;IMUKoptu;BaroKoptu;GPSKoptu;GucKoptu";
        }

        public static string CSV_Mudahale_SatirOlustur(Mudahale_Log_Tasiyici_t log)
        {
            var c = log.CevreSartlari;
            return string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "{0};{1:F3};{2};" +
                "{3:F3};{4:F3};{5:F3};{6:F3};{7:F3};{8:F3};{9:F3};{10:F3};{11:F3};" +
                "{12:F3};{13:F3};{14:F3};{15:F3};{16:F3};{17:F3};{18:F3};{19:F3};" +
                "{20};{21};{22};{23}",
                log.Index, log.SanalZaman_sn, log.Saat,
                c.Ruzgar_Hizi_m_s.X, c.Ruzgar_Hizi_m_s.Y, c.Ruzgar_Hizi_m_s.Z,
                c.Harici_Kuvvet_N.X, c.Harici_Kuvvet_N.Y, c.Harici_Kuvvet_N.Z,
                c.Harici_Tork_Nm.X, c.Harici_Tork_Nm.Y, c.Harici_Tork_Nm.Z,
                c.Motor_1_Verim_Carpani, c.Motor_2_Verim_Carpani, c.Motor_3_Verim_Carpani, c.Motor_4_Verim_Carpani,
                c.Motor_1_Maks_Guc_Siniri, c.Motor_2_Maks_Guc_Siniri, c.Motor_3_Maks_Guc_Siniri, c.Motor_4_Maks_Guc_Siniri,
                log.ImuKoptu, log.BaroKoptu, log.GpsKoptu, log.GucKoptu);
        }
    }
}




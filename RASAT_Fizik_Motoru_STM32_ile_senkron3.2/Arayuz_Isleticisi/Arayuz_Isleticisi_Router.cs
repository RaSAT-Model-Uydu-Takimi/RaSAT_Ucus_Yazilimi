using System;
using System.Collections.Generic;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Arayuz_Router
    {
        // 2D ve 3D grafikler için geçmiş konum listeleri
        public List<double> Konum_X_Gecmis { get; private set; }
        public List<double> Konum_Y_Gecmis { get; private set; }
        
        public Arayuz_Router()
        {
            Konum_X_Gecmis = new List<double>();
            Konum_Y_Gecmis = new List<double>();
        }

        public Arayuz_Guncel_Durum_t ArayuzIcinVerileriHazirla(
            Uydu_Dinamik_Durum_t fizikDurumu, 
            Uydu_Kontrol_Girdisi_t girdiDurumu,
            double tuketilen_mAh,
            uint gidenIndex, 
            uint gelenIndex, 
            string zamanGiden, 
            string zamanGelen, 
            string watchdogMetni,
            double gecenZamanSn)
        {
            Arayuz_Guncel_Durum_t uiDurum = new Arayuz_Guncel_Durum_t();

            // Pano Metinleri
            uiDurum.TelemetriMetni = Arayuz_Fonksiyonlar.TelemetriMetniniFormatla(fizikDurumu, tuketilen_mAh);
            uiDurum.KestirimVeriMetni = "FİLTRELEME İPTAL EDİLDİ";
            uiDurum.HataVeriMetni = "FİLTRELEME İPTAL EDİLDİ";
            uiDurum.GuvenVeriMetni = "FİLTRELEME İPTAL EDİLDİ";

            // Motor PWM Yüzdeleri ve Metinleri
            uiDurum.Motor1Yuzde = Arayuz_Fonksiyonlar.MotorPwmYuzdesi(fizikDurumu.Motor_1_Gazi * 100.0);
            uiDurum.Motor2Yuzde = Arayuz_Fonksiyonlar.MotorPwmYuzdesi(fizikDurumu.Motor_2_Gazi * 100.0);
            uiDurum.Motor3Yuzde = Arayuz_Fonksiyonlar.MotorPwmYuzdesi(fizikDurumu.Motor_3_Gazi * 100.0);
            uiDurum.Motor4Yuzde = Arayuz_Fonksiyonlar.MotorPwmYuzdesi(fizikDurumu.Motor_4_Gazi * 100.0);

            double rpm_carpan = fizikDurumu.Batarya_Voltaj_V * Fizik_Isleticileri_Sabitler.MOTOR_KV * Fizik_Isleticileri_Sabitler.MOTOR_YUK_VERIMI;
            double rpm1 = fizikDurumu.Motor_1_Gazi * rpm_carpan;
            double rpm2 = fizikDurumu.Motor_2_Gazi * rpm_carpan;
            double rpm3 = fizikDurumu.Motor_3_Gazi * rpm_carpan;
            double rpm4 = fizikDurumu.Motor_4_Gazi * rpm_carpan;
            
            double f1 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm1 * rpm1);
            double f2 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm2 * rpm2);
            double f3 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm3 * rpm3);
            double f4 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm4 * rpm4);

            uiDurum.Motor1Metin = $"%{fizikDurumu.Motor_1_Gazi*100.0:0.00} | {f1:0.00} N | {(int)rpm1} RPM (CCW)";
            uiDurum.Motor2Metin = $"%{fizikDurumu.Motor_2_Gazi*100.0:0.00} | {f2:0.00} N | {(int)rpm2} RPM (CW)";
            uiDurum.Motor3Metin = $"%{fizikDurumu.Motor_3_Gazi*100.0:0.00} | {f3:0.00} N | {(int)rpm3} RPM (CCW)";
            uiDurum.Motor4Metin = $"%{fizikDurumu.Motor_4_Gazi*100.0:0.00} | {f4:0.00} N | {(int)rpm4} RPM (CW)";

            // Haberleşme Durumu
            uiDurum.GidenMetin = Arayuz_Fonksiyonlar.GidenHaberlesmeMetni(gidenIndex, zamanGiden);
            uiDurum.GelenMetin = Arayuz_Fonksiyonlar.GelenHaberlesmeMetni(gelenIndex, zamanGelen);
            uiDurum.WatchdogMetni = watchdogMetni;

            // Uçuş Bayrakları
            uiDurum.FlagSEP = girdiDurumu.SEP;
            uiDurum.FlagSGM = girdiDurumu.SGM;
            uiDurum.FlagAPAM = girdiDurumu.APAM;
            uiDurum.FlagBUZZ = girdiDurumu.BUZZ;

            // Grafik Noktaları ve Zaman
            uiDurum.GecenZaman_sn = gecenZamanSn;
            
            // Konumlar Dünya Ekseninde (Dünya ENU - Doğu Kuzey Yukarı)
            uiDurum.Konum_X = fizikDurumu.Konum_m.X;
            uiDurum.Konum_Y = fizikDurumu.Konum_m.Y;
            uiDurum.Konum_Z = fizikDurumu.Konum_m.Z;

            // RAM tasarrufu ve performans için listeyi 1000 noktada sınırla
            Konum_X_Gecmis.Add(uiDurum.Konum_X);
            Konum_Y_Gecmis.Add(uiDurum.Konum_Y);
            if (Konum_X_Gecmis.Count > 1000)
            {
                Konum_X_Gecmis.RemoveAt(0);
                Konum_Y_Gecmis.RemoveAt(0);
            }

            return uiDurum;
        }

        public void GecmisListeleriniTemizle()
        {
            Konum_X_Gecmis.Clear();
            Konum_Y_Gecmis.Clear();
        }
    }
}




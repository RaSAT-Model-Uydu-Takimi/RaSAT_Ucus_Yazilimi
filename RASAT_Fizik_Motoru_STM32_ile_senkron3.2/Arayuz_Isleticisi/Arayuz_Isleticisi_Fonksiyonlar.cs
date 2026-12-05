using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Arayuz_Fonksiyonlar
    {
        public static string TelemetriMetniniFormatla(Uydu_Dinamik_Durum_t a, double tuketilen_mAh)
        {
            if (a.Equals(default(Uydu_Dinamik_Durum_t))) return "VERI BEKLENIYOR...";

            string labelFormat = @"Konum-X       :  {0,7:0.000} m
Konum-Y       :  {1,7:0.000} m
Konum-Z       :  {2,7:0.000} m

Hız                 :  {3,7:0.000} m/s
Hız-X             :  {4,7:0.000} m/s
Hız-Y             :  {5,7:0.000} m/s
Hız-Z             :  {6,7:0.000} m/s

İvme              :  {7,7:0.000} m/s^2
İvme-X          :  {8,7:0.000} m/s^2
İvme-Y          :  {9,7:0.000} m/s^2
İvme-Z          :  {10,7:0.000} m/s^2

Pitch              :  {11,7:0.000} °
Roll                :  {12,7:0.000} °
Yaw                :  {13,7:0.000} °

Açısal Hız      :  {14,7:0.000} dps
Açısal Hız-X  :  {15,7:0.000} dps
Açısal Hız-Y  :  {16,7:0.000} dps
Açısal Hız-Z  :  {17,7:0.000} dps

Voltaj            :  {18,7:0.000} V
Akım             :  {19,7:0.000} A
Tüketilen       :  {20,7:0.000} mAh";

            return string.Format(labelFormat,
                a.Konum_m.X, a.Konum_m.Y, a.Konum_m.Z,
                a.Hiz_m_s.Buyukluk(), a.Hiz_m_s.X, a.Hiz_m_s.Y, a.Hiz_m_s.Z,
                a.Ivme_m_s2.Buyukluk(), a.Ivme_m_s2.X, a.Ivme_m_s2.Y, a.Ivme_m_s2.Z,
                a.Yonelim_Acilari_deg.Pitch, a.Yonelim_Acilari_deg.Roll, a.Yonelim_Acilari_deg.Yaw,
                a.Acisal_Hiz_rad_s.Buyukluk() * (180.0 / Math.PI), 
                a.Acisal_Hiz_rad_s.X * (180.0 / Math.PI), a.Acisal_Hiz_rad_s.Y * (180.0 / Math.PI), a.Acisal_Hiz_rad_s.Z * (180.0 / Math.PI),
                a.Batarya_Voltaj_V, a.Batarya_Akim_A, tuketilen_mAh);
        }

        public static int MotorPwmYuzdesi(double pwmCikisi)
        {
            return Math.Max(0, Math.Min(100, (int)pwmCikisi));
        }

        public static string GidenHaberlesmeMetni(uint gidenIndex, string zaman)
        {
            return $"Giden Index: {gidenIndex} ({zaman})";
        }

        public static string GelenHaberlesmeMetni(uint gelenIndex, string zaman)
        {
            return $"Gelen Index: {gelenIndex} ({zaman})";
        }
    }
}




using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public struct Arayuz_Guncel_Durum_t
    {
        // Pano Metinleri
        public string TelemetriMetni;
        public string KestirimVeriMetni;
        public string HataVeriMetni;
        public string GuvenVeriMetni;

        // Motor Verileri (0-100 yüzdelik)
        public int Motor1Yuzde;
        public int Motor2Yuzde;
        public int Motor3Yuzde;
        public int Motor4Yuzde;

        public string Motor1Metin;
        public string Motor2Metin;
        public string Motor3Metin;
        public string Motor4Metin;

        // Haberleşme Durumu
        public string GidenMetin;
        public string GelenMetin;
        public string WatchdogMetni;

        // Uçuş Bayrakları
        public bool FlagSEP;
        public bool FlagSGM;
        public bool FlagAPAM;
        public bool FlagBUZZ;
        
        // Zaman Bilgisi
        public double GecenZaman_sn;
        
        // Grafikler için X,Y,Z Verileri
        public double Konum_X;
        public double Konum_Y;
        public double Konum_Z;
    }
}




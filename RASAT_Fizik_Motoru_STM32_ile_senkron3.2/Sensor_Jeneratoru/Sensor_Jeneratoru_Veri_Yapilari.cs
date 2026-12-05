using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class OlcumHataProfili
    {
        public double BagilHataCarpani = 1.0;     // Ölçek (Scale Error) - 1.0 kusursuz
        public double MutlakHata = 0.0;           // Kayma (Bias / Offset)
        public double TermalGurultuStdDev = 0.0;  // Sürekli Gürültü Standart Sapması
        public double DarbeIhtimaliPct = 0.0;     // % Spike olasılığı (0.0 - 1.0)
        public double DarbeSiddeti = 0.0;         // Spike genliği

        // Gerçek değeri alıp tüm hataları uygulayarak bozan çekirdek fonksiyon
        public double DegeriBoz(double gercekDeger)
        {
            double termal = Sensor_Jeneratoru_Fonksiyonlar.GenerateGaussianNoise(0, TermalGurultuStdDev);

            double spike = 0.0;
            if (Sensor_Jeneratoru_Fonksiyonlar.RastgeleSayiVer() < DarbeIhtimaliPct)
            {
                spike = (Sensor_Jeneratoru_Fonksiyonlar.RastgeleSayiVer() > 0.5) ? DarbeSiddeti : -DarbeSiddeti;
            }

            return (gercekDeger * BagilHataCarpani) + MutlakHata + termal + spike;
        }
    }

    public class IMU_Modulu
    {
        public bool IletisimKoptu = false;

        public OlcumHataProfili AccX = new OlcumHataProfili();
        public OlcumHataProfili AccY = new OlcumHataProfili();
        public OlcumHataProfili AccZ = new OlcumHataProfili();

        public OlcumHataProfili GyroX = new OlcumHataProfili();
        public OlcumHataProfili GyroY = new OlcumHataProfili();
        public OlcumHataProfili GyroZ = new OlcumHataProfili();

        public OlcumHataProfili MagX = new OlcumHataProfili();
        public OlcumHataProfili MagY = new OlcumHataProfili();
        public OlcumHataProfili MagZ = new OlcumHataProfili();
    }

    public class Baro_Modulu
    {
        public bool IletisimKoptu = false;

        public OlcumHataProfili Basinc = new OlcumHataProfili(); 
        public OlcumHataProfili Sicaklik = new OlcumHataProfili(); 
    }

    public class GPS_Modulu
    {
        public bool IletisimKoptu = false;

        public OlcumHataProfili Enlem = new OlcumHataProfili(); 
        public OlcumHataProfili Boylam = new OlcumHataProfili();
        public OlcumHataProfili Irtifa = new OlcumHataProfili();
        public OlcumHataProfili Yatay_Hiz = new OlcumHataProfili(); 
    }

    public class Guc_Modulu
    {
        public bool IletisimKoptu = false;

        public OlcumHataProfili Voltaj = new OlcumHataProfili();
        public OlcumHataProfili Akim = new OlcumHataProfili();
    }
}




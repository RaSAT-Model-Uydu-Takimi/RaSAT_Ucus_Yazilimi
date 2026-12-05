using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public struct Haberlesme_Log_Tasiyici_t
    {
        public double SanalZaman_sn;
        public string ZamanGelen;
        public string ZamanGiden;
        public Iletim_Paketi_t GelenPaket;
        public Alim_Paketi_t GidenPaket;
    }

    public struct Fizik_Log_Tasiyici_t
    {
        public uint Index;
        public double SanalZaman_sn;
        public string Zaman;
        public Uydu_Dinamik_Durum_t GercekDurum;
    }

    public struct Mudahale_Log_Tasiyici_t
    {
        public uint Index;
        public double SanalZaman_sn;
        public string Saat;
        public Simulasyon_Cevre_Sartlari_t CevreSartlari;
        public bool ImuKoptu;
        public bool BaroKoptu;
        public bool GpsKoptu;
        public bool GucKoptu;
    }
}




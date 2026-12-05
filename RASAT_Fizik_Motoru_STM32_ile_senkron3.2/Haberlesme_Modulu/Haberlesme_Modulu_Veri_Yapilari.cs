using System;
using System.Runtime.InteropServices;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    // ========================================================================
    // 1. VERİ YAPILARI (STRUCTS)
    // ========================================================================

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Iletim_Paketi_t
    {
        public ushort header;           // 2 Bayt
        public uint index;              // 4 Bayt
        public ushort mi1;              // 2 Bayt
        public ushort mi2;              // 2 Bayt
        public ushort mi3;              // 2 Bayt
        public ushort mi4;              // 2 Bayt
        public byte durum_bayraklari;   // 1 Bayt
        public byte checksum;           // 1 Bayt
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Alim_Paketi_t
    {
        public ushort header;         // 2 Bayt
        public uint index;            // 4 Bayt

        public short acc_x;           // 2 Bayt
        public short acc_y;           // 2 Bayt
        public short acc_z;           // 2 Bayt

        public short gyro_x;          // 2 Bayt
        public short gyro_y;          // 2 Bayt
        public short gyro_z;          // 2 Bayt

        public short mag_x;           // 2 Bayt
        public short mag_y;           // 2 Bayt
        public short mag_z;           // 2 Bayt

        public uint basinc;           // 4 Bayt
        public short sicaklik;        // 2 Bayt

        public int gps_lat;           // 4 Bayt
        public int gps_lon;           // 4 Bayt
        public int gps_alt;           // 4 Bayt
        public short gps_vel;         // 2 Bayt

        public ushort bat_v;          // 2 Bayt
        public int bat_a;             // 4 Bayt
        public byte rezerve;          // 1 Bayt
        public byte checksum;         // 1 Bayt
    }

    public enum Paket_Durum_t
    {
        PAKET_HATA = 0,   // Hiçbir şey gelmedi
        PAKET_TAM = 1,    // 16 byte eksiksiz geldi
        PAKET_EKSIK = 2,  // Timeout oldu ama bir miktar veri geldi
        PAKET_BOZUK = 3,  // Checksum veya Header hatalı
        PAKET_ALARM = 4   // STM32'den acil durum/alarm paketi geldi
    }
}




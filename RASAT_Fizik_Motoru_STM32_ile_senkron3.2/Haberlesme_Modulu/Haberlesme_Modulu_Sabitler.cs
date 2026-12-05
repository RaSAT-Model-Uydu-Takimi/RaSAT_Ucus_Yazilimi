using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    // --- PAKET SENKRONİZASYON VE BİTMASK MAKROLARI ---
    public static class PaketSabitleri
    {
        // C'deki 0xAA55U (unsigned) karşılığı C#'ta 'ushort' (uint16) veya 'uint' (uint32) olur.
        // Paket boyutunuz 52 byte olduğuna göre header muhtemelen 2 byte'tır (ushort).
        public const ushort PAKET_HEADER = 0xAA55;
        public const byte PAKET_NACK = 0xF0;
    }
}




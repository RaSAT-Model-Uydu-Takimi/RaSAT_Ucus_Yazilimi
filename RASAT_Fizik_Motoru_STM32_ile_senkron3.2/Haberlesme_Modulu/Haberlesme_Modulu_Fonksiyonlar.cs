using System;
using System.Runtime.InteropServices;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Haberlesme_Fonksiyonlari
    {
        // ========================================================================
        // 3. YARDIMCI METODLAR (MARSHALING / AMELELİK KISMI)
        // ========================================================================
        // Sadece bu kütüphane içinde kullanılacak gizli XOR Checksum fonksiyonu
        public static byte Checksum_Hesapla(byte[] veri, int uzunluk)
        {
            byte chk = 0;
            for (int i = 0; i < uzunluk; i++)
            {
                chk ^= veri[i];
            }
            return chk;
        }

        public static byte[] StructToBytes<T>(T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] arr = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);

            try
            {
                Marshal.StructureToPtr(str, ptr, true);
                Marshal.Copy(ptr, arr, 0, size);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
            return arr;
        }

        public static T BytesToStruct<T>(byte[] arr) where T : struct
        {
            T str = default(T);
            int size = Marshal.SizeOf(str);
            IntPtr ptr = Marshal.AllocHGlobal(size);

            try
            {
                Marshal.Copy(arr, 0, ptr, size);
                str = (T)Marshal.PtrToStructure(ptr, typeof(T));
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
            return str;
        }

        // --- AKIŞ ŞEMASI: BOZUK PAKET Mİ? ---
        // Header ve XOR Checksum doğrulamasını yapar
        public static bool Bozuk_Paket_Mi(Iletim_Paketi_t paket, byte[] rawBuffer)
        {
            // 1. Header Kontrolü (0xAA55)
            if (paket.header != PaketSabitleri.PAKET_HEADER) { return true; }

            // 2. Checksum Kontrolü (Yardımcı fonksiyon ile)
            // Son bayt (checksum baytı) hesaplamaya dahil edilmez
            byte hesaplananChk = Checksum_Hesapla(rawBuffer, rawBuffer.Length - 1);

            if (hesaplananChk != paket.checksum)
            {
                return true;
            }

            return false;
        }

        // --- AKIŞ ŞEMASI: ALARM PAKETİ Mİ? ---
        public static bool Alarm_Paketi_Mi(Iletim_Paketi_t paket)
        {
            // Örnek: Durum bayrağı 0xF0 ise STM32 alarm vermiş demektir
            return paket.durum_bayraklari == PaketSabitleri.PAKET_NACK;
        }
    }
}




using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Sistem_Modulu_Fonksiyonlar
    {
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
            int size = System.Runtime.InteropServices.Marshal.SizeOf(str);
            byte[] arr = new byte[size];
            IntPtr ptr = System.Runtime.InteropServices.Marshal.AllocHGlobal(size);

            try
            {
                System.Runtime.InteropServices.Marshal.StructureToPtr(str, ptr, true);
                System.Runtime.InteropServices.Marshal.Copy(ptr, arr, 0, size);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(ptr);
            }
            return arr;
        }

        public static void Davranisi_Uygula(ref Iletim_Paketi_t gelen_paket, ref Uydu_Kontrol_Girdisi_t aktifGirdi, ref Uydu_Mekanik_Parametreler_t uyduSabitleri)
        {
            aktifGirdi.mi1_raw = gelen_paket.mi1;
            aktifGirdi.mi2_raw = gelen_paket.mi2;
            aktifGirdi.mi3_raw = gelen_paket.mi3;
            aktifGirdi.mi4_raw = gelen_paket.mi4;

            aktifGirdi.SEP  = (gelen_paket.durum_bayraklari & 0x01) != 0; // Bit 0
            aktifGirdi.SGM  = (gelen_paket.durum_bayraklari & 0x02) != 0; // Bit 1
            aktifGirdi.APAM = (gelen_paket.durum_bayraklari & 0x04) != 0; // Bit 2
            aktifGirdi.BUZZ = (gelen_paket.durum_bayraklari & 0x08) != 0; // Bit 3

            if (aktifGirdi.APAM)
            {
                uyduSabitleri = Fizik_Isleticileri_Sabitler.APAM_Acik_Faz;
            }
            else if (aktifGirdi.SGM)
            {
                uyduSabitleri = Fizik_Isleticileri_Sabitler.GorevYuku_Acik_Faz;
            }
            else if (aktifGirdi.SEP)
            {
                uyduSabitleri = Fizik_Isleticileri_Sabitler.GorevYuku_Kapali_Faz;
            }
            else
            {
                uyduSabitleri = Fizik_Isleticileri_Sabitler.Tasiyici_Faz;
            }
        }

        public static void Alim_Paketini_Olustur(ref Alim_Paketi_t giden_paket, uint aktifIndex)
        {
            giden_paket.index = aktifIndex;
            giden_paket.header = PaketSabitleri.PAKET_HEADER;

            int paketBoyutu = System.Runtime.InteropServices.Marshal.SizeOf<Alim_Paketi_t>();
            byte[] paketBytes = StructToBytes(giden_paket);
            giden_paket.checksum = Checksum_Hesapla(paketBytes, paketBoyutu - 1);
        }
    }
}




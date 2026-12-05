using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Haberlesme_Router
    {
        private SerialPort _seriPort;

        public Haberlesme_Router(string portName, int baudRate)
        {
            _seriPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One);
            // Zaman aÃ…Å¸Ã„Â±mlarÃ„Â±nÃ„Â± Ping-Pong yapÃ„Â±sÃ„Â±na uygun Ã…Å¸ekilde devre dÃ„Â±Ã…Å¸Ã„Â± bÃ„Â±rakÃ„Â±yoruz.
            _seriPort.ReadTimeout = SerialPort.InfiniteTimeout;
            _seriPort.WriteTimeout = 500;
            _seriPort.DtrEnable = true;
            _seriPort.RtsEnable = true;
        }

        public void AyarlariGuncelle(string portAdi, int baudRate)
        {
            if (_seriPort.IsOpen) _seriPort.Close();
            _seriPort.Dispose();
            _seriPort = new SerialPort(portAdi, baudRate, Parity.None, 8, StopBits.One);
            _seriPort.ReadTimeout = SerialPort.InfiniteTimeout;
            _seriPort.WriteTimeout = 500;
        }

        public void PortAc()
        {
            if (!_seriPort.IsOpen)
            {
                // .NET Framework'te PortName deÃ„Å¸iÃ…Å¸tirildiÃ„Å¸inde internal handle yeniden oluÃ…Å¸turulur.
                // DtrEnable ve RtsEnable state'lerinin yeni handle'a aktarÃ„Â±lmamasÃ„Â± riskine karÃ…Å¸Ã„Â± burada tekrar set ediyoruz.
                _seriPort.DtrEnable = true;
                _seriPort.RtsEnable = true;
                _seriPort.Open();
                // Orijinal algoritmana guvendigimiz icin tampon temizlemeye de gerek yok.
            }
        }

        public void PortKapat()
        {
            if (_seriPort.IsOpen)
                _seriPort.Close();
        }

        // Orijinal, temiz, kendi basina calisan 16-byte okuma algoritman!
        public Paket_Durum_t Iletim_Paketini_Al(out Iletim_Paketi_t alinanPaket, CancellationToken token) { DebugLogger.Log("Iletim_Paketini_Al cagirildi. BytesToRead: " + _seriPort.BytesToRead);
            alinanPaket = default(Iletim_Paketi_t);
            int paketBoyutu = Marshal.SizeOf(typeof(Iletim_Paketi_t));
            byte[] rawBuffer = new byte[paketBoyutu];

            int okunanToplam = 0;

            // 1. AÃ…ÂAMA: Ã„Â°LK BAYTI SONSUZA KADAR BEKLE (Ping-Pong DondurmasÃ„Â±)
            while (_seriPort.BytesToRead == 0)
            {
                if (token.IsCancellationRequested) return Paket_Durum_t.PAKET_HATA;
                
                // 3.1'deki orijinal yÃƒÂ¼ksek hÃ„Â±zlÃ„Â± polling mantÃ„Â±Ã„Å¸Ã„Â±na geri dÃƒÂ¶nÃƒÂ¼ldÃƒÂ¼!
                // Thread.Sleep(1) Windows'ta 15ms gecikme yaptÃ„Â±Ã„Å¸Ã„Â± iÃƒÂ§in STM32'nin timeout'a dÃƒÂ¼Ã…Å¸mesine neden oluyor.
                Thread.Yield();
            }

            // 2. AÃ…ÂAMA: Ã„Â°LK BAYT GELDÃ„Â°, ZAMAN AÃ…ÂIMINI (TIMEOUT) BAÃ…ÂLAT
            Stopwatch sw = Stopwatch.StartNew();

            // 3. AÃ…ÂAMA: PAKETÃ„Â°N TAMAMLANMASINI BEKLE
            while (okunanToplam < paketBoyutu)
            {
                if (_seriPort.BytesToRead > 0)
                {
                    okunanToplam += _seriPort.Read(rawBuffer, okunanToplam, paketBoyutu - okunanToplam);
                }

                if (sw.ElapsedMilliseconds > 100) { DebugLogger.Log("Paket eksik kaldi. Okunan: " + okunanToplam); return Paket_Durum_t.PAKET_EKSIK; }
            }

            alinanPaket = Haberlesme_Fonksiyonlari.BytesToStruct<Iletim_Paketi_t>(rawBuffer);
            
            if (_seriPort.BytesToRead > 0)
            {
                // 3.1'de bu satÃ„Â±r kapalÃ„Â±ydÃ„Â±, orijinal haline geri dÃƒÂ¶ndÃƒÂ¼rdÃƒÂ¼m. 
                // _seriPort.DiscardInBuffer();
            }

            // NOT: Bozuk_Paket_Mi kontrolu ve Alarm_Paketi_Mi kontrolu orijinalinde de vardi (Form icindeydi simdi router icinde kullaniliyor ama mantik ayni)
            if (Haberlesme_Fonksiyonlari.Bozuk_Paket_Mi(alinanPaket, rawBuffer))
            {
                DebugLogger.Log("Paket BOZUK cikti."); return Paket_Durum_t.PAKET_BOZUK;
            }

            if (Haberlesme_Fonksiyonlari.Alarm_Paketi_Mi(alinanPaket))
            {
                DebugLogger.Log("Paket ALARM cikti."); return Paket_Durum_t.PAKET_ALARM;
            }

            DebugLogger.Log("Paket TAMAMlandi."); return Paket_Durum_t.PAKET_TAM;
        }

        public void Gonder(Alim_Paketi_t gonderilecekPaket) { DebugLogger.Log("Gonder cagirildi. Index: " + gonderilecekPaket.index + " Checksum: " + gonderilecekPaket.checksum.ToString("X2"));
            if (!_seriPort.IsOpen) return;
            byte[] buffer = Haberlesme_Fonksiyonlari.StructToBytes(gonderilecekPaket);
            try
            {
                _seriPort.Write(buffer, 0, buffer.Length);
            }
            catch (Exception ex) { DebugLogger.Log("Gonder HATA: " + ex.Message); }
        }
    }
}






using System;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Sistem_Router
    {
        // --- SÄ°STEM DEÄÄ°ÅKENLERÄ° ---
        public uint aktifIndex;
        public Alim_Paketi_t sonUretilenPaket;

        private Fizik_Router fizikMotoru;
        private Uydu_Dinamik_Durum_t _uyduDurumu;
        public Uydu_Mekanik_Parametreler_t uyduSabitleri;
        private Simulasyon_Cevre_Sartlari_t _cevreSartlari;
        public Uydu_Kontrol_Girdisi_t aktifGirdi;

        private Haberlesme_Router haberlesme;
        private Loglama_Router loglama;
        
        // Dinamik Ayarlar
        public double TimeStepMs { get; set; } = 2.0; // Default 2 ms (500 Hz)

        private CancellationTokenSource cts;
        private Task motorTask;
        public bool isRunning = false;
        
        // ArayÃ¼z gÃ¼ncellemesi iÃ§in kilit mekanizmasÄ± ve deÄŸiÅŸkenler
        public Iletim_Paketi_t sonGelenPaket;
        public Alim_Paketi_t sonGidenPaket;
        public readonly object _paketKilidi = new object();
        private readonly object _cevreKilidi = new object();
        private readonly object _uyduDurumuKilidi = new object();

        public Uydu_Dinamik_Durum_t GetUyduDurumu() { lock (_uyduDurumuKilidi) return _uyduDurumu; }
        public Simulasyon_Cevre_Sartlari_t GetCevreSartlari() { lock (_cevreKilidi) return _cevreSartlari; }

        public void CevreSartlariniGuncelle(Simulasyon_Cevre_Sartlari_t yeniSartlar)
        {
            lock (_cevreKilidi)
            {
                _cevreSartlari = yeniSartlar;
            }
        }

        public void Arayuz_Ayarlarini_Guncelle(Kordinat_Sistemi_t refSistemi, Donus_Sirasi_t dSira)
        {
            lock (_uyduDurumuKilidi)
            {
                _uyduDurumu.Yonelim_Acilari_deg.Yonelim_Eksen_Duruslari = refSistemi;
                _uyduDurumu.Yonelim_Acilari_deg.DSira = dSira;
            }
        }

        public Sistem_Router(Haberlesme_Router bagliHaberlesme)
        {
            haberlesme = bagliHaberlesme;
            
            aktifIndex = 0;
            sonUretilenPaket = new Alim_Paketi_t();
            sonUretilenPaket.header = PaketSabitleri.PAKET_HEADER;
            sonUretilenPaket.rezerve = 0x00;

            fizikMotoru = new Fizik_Router();
            // Uydunun baÅŸlangÄ±Ã§ Z konumu = Zemin + BaÅŸlangÄ±Ã§ YÃ¼ksekliÄŸi
            _uyduDurumu = Uydu_Dinamik_Durum_t.VarsayilanOlustur(Fizik_Isleticileri_Sabitler.ZEMIN_RAKIMI_M + Fizik_Isleticileri_Sabitler.BASLANGIC_YUKSEKLIGI_M, 0.0, Fizik_Isleticileri_Sabitler.BATARYA_DOLU_VOLTAJ_V);
            uyduSabitleri = Fizik_Isleticileri_Sabitler.Tasiyici_Faz; // VarsayÄ±lan olarak TaÅŸÄ±yÄ±cÄ± fazÄ±nda baÅŸlat
            _cevreSartlari = Simulasyon_Cevre_Sartlari_t.VarsayilanOlustur();
            aktifGirdi = new Uydu_Kontrol_Girdisi_t();
            aktifGirdi.Protokol = Motor_Protokol_t.DSHOT_11BIT;
            
            Sensor_Jeneratoru_Router.FabrikaAyarlarinaDon();
            loglama = new Loglama_Router();
        }

        public void BaslangicDurumunuSifirla()
        {
            lock (_uyduDurumuKilidi)
            {
                _uyduDurumu = Uydu_Dinamik_Durum_t.VarsayilanOlustur(Fizik_Isleticileri_Sabitler.ZEMIN_RAKIMI_M + Fizik_Isleticileri_Sabitler.BASLANGIC_YUKSEKLIGI_M, 0.0, Fizik_Isleticileri_Sabitler.BATARYA_DOLU_VOLTAJ_V);
                aktifGirdi = new Uydu_Kontrol_Girdisi_t();
                aktifGirdi.Protokol = Motor_Protokol_t.DSHOT_11BIT;
                aktifIndex = 0;
            }
        }

        public void Simulasyonu_Baslat()
        {
            if (isRunning) return;

            haberlesme.PortAc();
            Thread.Sleep(200);
            
            cts = new CancellationTokenSource();
            isRunning = true;
            loglama.LoglamayiBaslat();

            motorTask = Task.Factory.StartNew(() => AnaFizikDongusu(cts.Token),
                                              cts.Token,
                                              TaskCreationOptions.LongRunning,
                                              TaskScheduler.Default);
        }

        public void Simulasyonu_Durdur()
        {
            isRunning = false;
            cts?.Cancel();
            Thread.Sleep(200);
            loglama.LoglamayiDurdur();
            haberlesme.PortKapat();
        }

        // --- AKIÅ ÅEMASI: GERÃ‡EK DEÄERLERÄ° HESAPLA & SANAL SENSÃ–R VERÄ°LERÄ°NÄ° ÃœRET ---
        private void Fizigi_Calistir(ref Iletim_Paketi_t gelen_paket, ref Alim_Paketi_t giden_paket)
        {
            // ADIM 1: Gelen UDP/UART paketini donanÄ±m davranÄ±ÅŸÄ±na dÃ¶nÃ¼ÅŸtÃ¼r
            Sistem_Modulu_Fonksiyonlar.Davranisi_Uygula(ref gelen_paket, ref aktifGirdi, ref uyduSabitleri);

            // ADIM 2: Fizik Motorunu 1 AdÄ±m Ä°leri Sar (Saf Euler Ä°ntegrasyonu)
            double dt_s = TimeStepMs / 1000.0;
            
            Simulasyon_Cevre_Sartlari_t anlikCevre;
            lock (_cevreKilidi) { anlikCevre = _cevreSartlari; }
            
            lock (_uyduDurumuKilidi)
            {
                _uyduDurumu = fizikMotoru.Fizik_Adimi_Hesapla(_uyduDurumu, uyduSabitleri, aktifGirdi, anlikCevre, dt_s);
                // ADIM 3: SensÃ¶r SimÃ¼lasyonu 
                Sensor_Jeneratoru_Router.Paket_Icin_Veri_Uret(_uyduDurumu, ref giden_paket);
            }
        }

        private void AnaFizikDongusu(CancellationToken token)
        {
            try
            {
                Iletim_Paketi_t gelenPaketbuff = new Iletim_Paketi_t();
                Alim_Paketi_t gidenPaketbuff = Sistem_Sabitleri.BAS_PAKETI;

                aktifIndex++;
                Fizigi_Calistir(ref gelenPaketbuff, ref gidenPaketbuff);
                Sistem_Modulu_Fonksiyonlar.Alim_Paketini_Olustur(ref gidenPaketbuff, aktifIndex);
                sonUretilenPaket = gidenPaketbuff;
                haberlesme.Gonder(gidenPaketbuff);

                lock (_paketKilidi) { sonGidenPaket = gidenPaketbuff; }

                while (!token.IsCancellationRequested)
                {
                    Paket_Durum_t sonuc = haberlesme.Iletim_Paketini_Al(out gelenPaketbuff, token);

                    if (sonuc == Paket_Durum_t.PAKET_EKSIK || sonuc == Paket_Durum_t.PAKET_BOZUK)
                    {
                        haberlesme.Gonder(Sistem_Sabitleri.ALARM_PAKETI);
                        goto atla;
                    }
                    else if (sonuc == Paket_Durum_t.PAKET_HATA)
                    {
                        Thread.Sleep(500);
                        goto atla;
                    }
                    else if (sonuc == Paket_Durum_t.PAKET_ALARM)
                    {
                        gidenPaketbuff = sonUretilenPaket;
                        haberlesme.Gonder(gidenPaketbuff);
                        goto atla;
                    }

                    aktifIndex++;
                    Fizigi_Calistir(ref gelenPaketbuff, ref gidenPaketbuff);
                    Sistem_Modulu_Fonksiyonlar.Alim_Paketini_Olustur(ref gidenPaketbuff, aktifIndex);
                    sonUretilenPaket = gidenPaketbuff;

                    haberlesme.Gonder(gidenPaketbuff);

                atla:;
                    string anlikZaman = DateTime.Now.ToString("HH:mm:ss.fff");
                    double sanalZaman = aktifIndex * (TimeStepMs / 1000.0);
                    
                    loglama.Log_Haberlesme_Ekle(sanalZaman, gidenPaketbuff, anlikZaman, gelenPaketbuff, anlikZaman);
                    
                    Uydu_Dinamik_Durum_t logIcinDurum;
                    lock (_uyduDurumuKilidi) { logIcinDurum = _uyduDurumu; }
                    loglama.Log_Fizik_Ekle(aktifIndex, sanalZaman, anlikZaman, logIcinDurum);
                    
                    Mudahale_Logla(aktifIndex, sanalZaman, anlikZaman);

                    lock (_paketKilidi)
                    {
                        sonGelenPaket = gelenPaketbuff;
                        sonGidenPaket = gidenPaketbuff;
                    }
                }
            }
            catch (Exception ex)
            {
                // UI'ye haber ver
                IsFizikHata = true;
                FizikHataMesaji = ex.Message;
                RASAT_Fizik_Motoru_STM32_ile_senkron3._2.DebugLogger.Log("AnaFizikDongusu Hatasi: " + ex.Message);
            }
        }
        
        
        public void Mudahale_Logla(uint index, double sanalZaman, string saat)
        {
            if (!isRunning) return;
            
            Simulasyon_Cevre_Sartlari_t cevre;
            lock (_cevreKilidi) { cevre = _cevreSartlari; }
            
            bool imu = Sensor_Jeneratoru_Router.IMU.IletisimKoptu;
            bool baro = Sensor_Jeneratoru_Router.Baro.IletisimKoptu;
            bool gps = Sensor_Jeneratoru_Router.GPS.IletisimKoptu;
            bool guc = Sensor_Jeneratoru_Router.Guc.IletisimKoptu;
            
            loglama.Log_Mudahale_Ekle(index, sanalZaman, saat, cevre, imu, baro, gps, guc);
        }

        public bool IsFizikHata = false;
        public string FizikHataMesaji = "";
    }
}








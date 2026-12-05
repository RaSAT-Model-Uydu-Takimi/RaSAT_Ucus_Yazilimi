using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Loglama_Router
    {
        private System.Collections.Concurrent.BlockingCollection<Haberlesme_Log_Tasiyici_t> _haberlesmeKuyrugu;
        private System.Collections.Concurrent.BlockingCollection<Fizik_Log_Tasiyici_t> _fizikKuyrugu;
        private System.Collections.Concurrent.BlockingCollection<Mudahale_Log_Tasiyici_t> _mudahaleKuyrugu;
        
        private System.Threading.Tasks.Task _haberlesmeTask;
        private System.Threading.Tasks.Task _fizikTask;
        private System.Threading.Tasks.Task _mudahaleTask;
        private System.Threading.CancellationTokenSource _cts;

        public void LoglamayiBaslat()
        {
            try
            {
                _haberlesmeKuyrugu = new System.Collections.Concurrent.BlockingCollection<Haberlesme_Log_Tasiyici_t>();
                _fizikKuyrugu = new System.Collections.Concurrent.BlockingCollection<Fizik_Log_Tasiyici_t>();
                _mudahaleKuyrugu = new System.Collections.Concurrent.BlockingCollection<Mudahale_Log_Tasiyici_t>();
                _cts = new System.Threading.CancellationTokenSource();

                string zamanDamgasi = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string exePath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string dosyaHaberlesme = System.IO.Path.Combine(exePath, $"Loglama_Haberlesme_{zamanDamgasi}.csv");
                string dosyaFizik = System.IO.Path.Combine(exePath, $"Loglama_Fizik_{zamanDamgasi}.csv");
                string dosyaMudahale = System.IO.Path.Combine(exePath, $"Loglama_Mudahale_{zamanDamgasi}.csv");

                System.IO.File.WriteAllText(dosyaHaberlesme, Loglama_Modulu_Fonksiyonlar.CSV_Haberlesme_BaslikVer() + "\n");
                System.IO.File.WriteAllText(dosyaFizik, Loglama_Modulu_Fonksiyonlar.CSV_Fizik_BaslikVer() + "\n");
                System.IO.File.WriteAllText(dosyaMudahale, Loglama_Modulu_Fonksiyonlar.CSV_Mudahale_BaslikVer() + "\n");

                _haberlesmeTask = System.Threading.Tasks.Task.Run(() => HaberlesmeYaziciTask(dosyaHaberlesme, _cts.Token));
                _fizikTask = System.Threading.Tasks.Task.Run(() => FizikYaziciTask(dosyaFizik, _cts.Token));
                _mudahaleTask = System.Threading.Tasks.Task.Run(() => MudahaleYaziciTask(dosyaMudahale, _cts.Token));
            }
            catch (Exception ex)
            {
                DebugLogger.Log("LoglamayiBaslat Hatasi: " + ex.Message);
            }
        }

        public void Log_Haberlesme_Ekle(double sanalZaman_sn, Alim_Paketi_t giden, string zamanGiden, Iletim_Paketi_t gelen, string zamanGelen)
        {
            try
            {
                if (_haberlesmeKuyrugu != null && !_haberlesmeKuyrugu.IsCompleted)
                {
                    _haberlesmeKuyrugu.Add(new Haberlesme_Log_Tasiyici_t
                    {
                        SanalZaman_sn = sanalZaman_sn,
                        GidenPaket = giden,
                        ZamanGiden = zamanGiden,
                        GelenPaket = gelen,
                        ZamanGelen = zamanGelen
                    });
                }
            }
            catch (InvalidOperationException) { }

        }

        public void Log_Fizik_Ekle(uint index, double sanalZaman_sn, string zaman, Uydu_Dinamik_Durum_t durum)
        {
            try
            {
                if (_fizikKuyrugu != null && !_fizikKuyrugu.IsCompleted)
                {
                    _fizikKuyrugu.Add(new Fizik_Log_Tasiyici_t 
                    { 
                        Index = index, 
                        SanalZaman_sn = sanalZaman_sn,
                        Zaman = zaman, 
                        GercekDurum = durum 
                    });
                }
            }
            catch (InvalidOperationException) { }

        }

        public void Log_Mudahale_Ekle(uint index, double sanalZaman_sn, string saat, Simulasyon_Cevre_Sartlari_t cevre, bool imuKoptu, bool baroKoptu, bool gpsKoptu, bool gucKoptu)
        {
            try
            {
                if (_mudahaleKuyrugu != null && !_mudahaleKuyrugu.IsCompleted)
                {
                    _mudahaleKuyrugu.Add(new Mudahale_Log_Tasiyici_t 
                    {
                        Index = index,
                        SanalZaman_sn = sanalZaman_sn,
                        Saat = saat,
                        CevreSartlari = cevre,
                        ImuKoptu = imuKoptu,
                        BaroKoptu = baroKoptu,
                        GpsKoptu = gpsKoptu,
                        GucKoptu = gucKoptu
                    });
                }
            }
            catch (InvalidOperationException) { }

        }

        private void HaberlesmeYaziciTask(string path, System.Threading.CancellationToken token)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(path, true))
            {
                try
                {
                    foreach (var log in _haberlesmeKuyrugu.GetConsumingEnumerable(token))
                    {
                        sw.WriteLine(Loglama_Modulu_Fonksiyonlar.CSV_Haberlesme_SatirOlustur(log));
                    }
                }
                catch (Exception) { }
            }
        }

        private void FizikYaziciTask(string path, System.Threading.CancellationToken token)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(path, true))
            {
                try
                {
                    foreach (var log in _fizikKuyrugu.GetConsumingEnumerable(token))
                    {
                        sw.WriteLine(Loglama_Modulu_Fonksiyonlar.CSV_Fizik_SatirOlustur(log));
                    }
                }
                catch (Exception) { }
            }
        }

        private void MudahaleYaziciTask(string path, System.Threading.CancellationToken token)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(path, true))
            {
                try
                {
                    foreach (var log in _mudahaleKuyrugu.GetConsumingEnumerable(token))
                    {
                        sw.WriteLine(Loglama_Modulu_Fonksiyonlar.CSV_Mudahale_SatirOlustur(log));
                    }
                }
                catch (Exception) { }
            }
        }

        public void LoglamayiDurdur()
        {
            if (_haberlesmeKuyrugu != null && !_haberlesmeKuyrugu.IsAddingCompleted)
            {
                _haberlesmeKuyrugu.CompleteAdding();
                _fizikKuyrugu?.CompleteAdding();
                _mudahaleKuyrugu?.CompleteAdding();
                
                var tasks = new System.Collections.Generic.List<System.Threading.Tasks.Task>();
                if (_haberlesmeTask != null) tasks.Add(_haberlesmeTask);
                if (_fizikTask != null) tasks.Add(_fizikTask);
                if (_mudahaleTask != null) tasks.Add(_mudahaleTask);
                
                bool bittimi = System.Threading.Tasks.Task.WaitAll(tasks.ToArray(), 2000);
                
                _cts?.Cancel();
                
                if (bittimi)
                {
                    _haberlesmeKuyrugu.Dispose();
                    _fizikKuyrugu?.Dispose();
                    _mudahaleKuyrugu?.Dispose();
                }
            }
        }
    }
}




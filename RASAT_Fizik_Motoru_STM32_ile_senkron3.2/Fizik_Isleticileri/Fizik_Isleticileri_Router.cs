using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public class Fizik_Router
    {
        public Fizik_Router()
        {
            
        }

        public Uydu_Dinamik_Durum_t Fizik_Adimi_Hesapla(Uydu_Dinamik_Durum_t mevcutDurum, Uydu_Mekanik_Parametreler_t sabitler, Uydu_Kontrol_Girdisi_t girdi, Simulasyon_Cevre_Sartlari_t cevreSartlari, double deltaT_s)
        {
            Uydu_Dinamik_Durum_t yeniDurum = mevcutDurum;

            // 1. BATARYA VOLTAJI VE AKIM HESAPLAMALARI
            Fizik_Fonksiyonlari.Batarya_Durumu_Guncelle(ref yeniDurum, girdi, deltaT_s);
            double v_pil = yeniDurum.Batarya_Voltaj_V;

            // 2. DIŞ KUVVETLERİN HESAPLANMASI
            Vektor_t[] F_motorlar_body = Fizik_Fonksiyonlari.Motor_Tekil_Itkilerini_Hesapla(ref yeniDurum, girdi, v_pil, cevreSartlari, deltaT_s);
            
            Vektor_t gercek_ruzgar_dunya = Tercuman.ReferansDonustur(cevreSartlari.Ruzgar_Hizi_m_s, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            // Gövde ve Paraşüt kuvvetlerini ayrı ayrı hesapla
            Vektor_t F_aero_body = Fizik_Fonksiyonlari.Aerodinamik_Kuvvet_Hesapla(mevcutDurum, sabitler, gercek_ruzgar_dunya);
            Vektor_t F_parasut_body = Fizik_Fonksiyonlari.Parasut_Kuvveti_Hesapla(mevcutDurum, sabitler, gercek_ruzgar_dunya);
            
            Vektor_t F_aero_dunya = Tercuman.ReferansDonustur(F_aero_body, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);
            Vektor_t F_parasut_dunya = Tercuman.ReferansDonustur(F_parasut_body, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            Vektor_t F_yercekimi_dunya = Fizik_Fonksiyonlari.Yercekimi_Kuvveti_Hesapla(sabitler.Kutle_kg);
            Vektor_t F_motorlar_toplam_body = F_motorlar_body[0] + F_motorlar_body[1] + F_motorlar_body[2] + F_motorlar_body[3];
            Vektor_t F_motorlar_dunya = Tercuman.ReferansDonustur(F_motorlar_toplam_body, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            Vektor_t[] F_zemin_noktalar = Fizik_Fonksiyonlari.Zemin_Tekil_Kuvvetlerini_Hesapla(mevcutDurum);
            Vektor_t F_Zemin_dunya = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU);
            for (int i = 0; i < F_zemin_noktalar.Length; i++) { F_Zemin_dunya = F_Zemin_dunya + F_zemin_noktalar[i]; }

            // Tercüman ile Harici Kuvvetin Dünya eksenine evrensel çevrimi (İstediği eksende atılmış olabilir)
            Vektor_t F_harici_dunya = Tercuman.ReferansDonustur(cevreSartlari.Harici_Kuvvet_N, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            // 3. NET KUVVETİN TOPLANMASI (F_net_dunya)
            Vektor_t F_net_dunya = F_yercekimi_dunya + F_motorlar_dunya + F_aero_dunya + F_parasut_dunya + F_harici_dunya + F_Zemin_dunya;


            // 4. TORKLARIN HESAPLANMASI
            Vektor_t T_Motorlar_body = Fizik_Fonksiyonlari.Motor_Torklarini_Hesapla(F_motorlar_body);
            
            // Gövde Torku ve Paraşüt Torkunu birbirinden ayrı hesapla
            Vektor_t T_Aero_body = Fizik_Fonksiyonlari.Aerodinamik_Tork_Hesapla(F_aero_body, sabitler.Aerodinamik_Merkez_Kaymasi_m);
            Vektor_t T_Parasut_body = Fizik_Fonksiyonlari.Parasut_Torku_Hesapla(F_parasut_body, sabitler.Parasut_Baglanti_Noktasi_m);
            
            Vektor_t T_Damp_body = Fizik_Fonksiyonlari.Aerodinamik_Sonumleme_Torku_Hesapla(mevcutDurum.Acisal_Hiz_rad_s);
            Vektor_t T_Zemin_body = Fizik_Fonksiyonlari.Zemin_Torklarini_Hesapla(mevcutDurum, F_zemin_noktalar);

            // Tercüman ile Harici Torkun Gövde eksenine evrensel çevrimi
            Vektor_t T_harici_body = Tercuman.ReferansDonustur(cevreSartlari.Harici_Tork_Nm, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);

            // 5. NET TORKUN TOPLANMASI (T_net_body)
            Vektor_t T_net_body = T_Motorlar_body + T_Aero_body + T_Parasut_body + T_Damp_body + T_harici_body + T_Zemin_body;


            // 6. LCP NOKTASAL SÜRTÜNME ÇÖZÜCÜ (Gauss-Seidel)
            Fizik_Fonksiyonlari.Noktasal_Surtunme_Cozucu(ref F_net_dunya, ref T_net_body, mevcutDurum, sabitler, F_zemin_noktalar, deltaT_s);


            // 7. DİNAMİK DURUM GÜNCELLEMESİ (İNTEGRASYON)

            // --- DOĞRUSAL HAREKET (Öteleme) ---
            yeniDurum.Ivme_m_s2 = Fizik_Fonksiyonlari.Dogrusal_Ivme_Hesapla(F_net_dunya, sabitler.Kutle_kg);
            yeniDurum.Hiz_m_s = Fizik_Fonksiyonlari.Dogrusal_Hiz_Hesapla(mevcutDurum.Hiz_m_s, yeniDurum.Ivme_m_s2, deltaT_s);
            yeniDurum.Konum_m = Fizik_Fonksiyonlari.Dogrusal_Konum_Hesapla(mevcutDurum.Konum_m, yeniDurum.Hiz_m_s, deltaT_s);

            // --- DÖNME HAREKETİ (Rotasyon) ---
            yeniDurum.Acisal_Ivme_rad_s2 = Fizik_Fonksiyonlari.Acisal_Ivme_Hesapla(T_net_body, mevcutDurum.Acisal_Hiz_rad_s, sabitler);
            yeniDurum.Acisal_Hiz_rad_s = Fizik_Fonksiyonlari.Acisal_Hiz_Hesapla(mevcutDurum.Acisal_Hiz_rad_s, yeniDurum.Acisal_Ivme_rad_s2, deltaT_s);

            yeniDurum.Yonelim = Fizik_Fonksiyonlari.Yonelim_Hesapla(mevcutDurum.Yonelim, yeniDurum.Acisal_Hiz_rad_s, deltaT_s);

            // Son olarak, uydunun yeni kuaterniyonunu insan okunabilir Euler açılarına dönüştürüp arayüz için state'e kaydet (Tercüman'ı kullanarak)
            yeniDurum.Yonelim_Acilari_deg = Tercuman.KuaterniyonToEuler(
            yeniDurum.Yonelim, 
            mevcutDurum.Yonelim_Acilari_deg.Yonelim_Eksen_Duruslari, 
            mevcutDurum.Yonelim_Acilari_deg.Sifir_Yonelimi_q, 
            mevcutDurum.Yonelim_Acilari_deg.DSira
            );

            return yeniDurum;
        }
    }
}




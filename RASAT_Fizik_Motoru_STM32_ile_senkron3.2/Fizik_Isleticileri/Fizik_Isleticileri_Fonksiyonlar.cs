using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    public static class Fizik_Fonksiyonlari
    {
        public static Vektor_t Yercekimi_Kuvveti_Hesapla(double kutle)
        {
            return new Vektor_t(0, 0, -1.0 * kutle * Fizik_Isleticileri_Sabitler.GRAVITY_M_S2, Kordinat_Sistemi_t.DUNYA_ENU);
        }

        public static Vektor_t[] Motor_Tekil_Itkilerini_Hesapla(ref Uydu_Dinamik_Durum_t durum, Uydu_Kontrol_Girdisi_t girdi, double v_pil, Simulasyon_Cevre_Sartlari_t cevre, double deltaT_s)
        {
            double g1_hedef = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi1_raw, girdi.Protokol);
            double g2_hedef = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi2_raw, girdi.Protokol);
            double g3_hedef = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi3_raw, girdi.Protokol);
            double g4_hedef = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi4_raw, girdi.Protokol);

            if (g1_hedef > cevre.Motor_1_Maks_Guc_Siniri) g1_hedef = cevre.Motor_1_Maks_Guc_Siniri;
            if (g2_hedef > cevre.Motor_2_Maks_Guc_Siniri) g2_hedef = cevre.Motor_2_Maks_Guc_Siniri;
            if (g3_hedef > cevre.Motor_3_Maks_Guc_Siniri) g3_hedef = cevre.Motor_3_Maks_Guc_Siniri;
            if (g4_hedef > cevre.Motor_4_Maks_Guc_Siniri) g4_hedef = cevre.Motor_4_Maks_Guc_Siniri;

            double tau = Math.Max(0.001, Fizik_Isleticileri_Sabitler.MOTOR_TEPKI_SURESI_TAU_S);
            double katsayi = deltaT_s / tau;
            if (katsayi > 1.0) katsayi = 1.0;

            durum.Motor_1_Gazi += (g1_hedef - durum.Motor_1_Gazi) * katsayi;
            durum.Motor_2_Gazi += (g2_hedef - durum.Motor_2_Gazi) * katsayi;
            durum.Motor_3_Gazi += (g3_hedef - durum.Motor_3_Gazi) * katsayi;
            durum.Motor_4_Gazi += (g4_hedef - durum.Motor_4_Gazi) * katsayi;

            double g1 = durum.Motor_1_Gazi;
            double g2 = durum.Motor_2_Gazi;
            double g3 = durum.Motor_3_Gazi;
            double g4 = durum.Motor_4_Gazi;

            double rpm_carpan = v_pil * Fizik_Isleticileri_Sabitler.MOTOR_KV * Fizik_Isleticileri_Sabitler.MOTOR_YUK_VERIMI;
            double rpm1 = g1 * rpm_carpan;
            double rpm2 = g2 * rpm_carpan;
            double rpm3 = g3 * rpm_carpan;
            double rpm4 = g4 * rpm_carpan;

            double f1 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm1 * rpm1) * cevre.Motor_1_Verim_Carpani;
            double f2 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm2 * rpm2) * cevre.Motor_2_Verim_Carpani;
            double f3 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm3 * rpm3) * cevre.Motor_3_Verim_Carpani;
            double f4 = Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI * (rpm4 * rpm4) * cevre.Motor_4_Verim_Carpani;

            return new Vektor_t[] {
                new Vektor_t(0, 0, f1, Kordinat_Sistemi_t.BODY_ENU),
                new Vektor_t(0, 0, f2, Kordinat_Sistemi_t.BODY_ENU),
                new Vektor_t(0, 0, f3, Kordinat_Sistemi_t.BODY_ENU),
                new Vektor_t(0, 0, f4, Kordinat_Sistemi_t.BODY_ENU),
            };
        }

        public static void Batarya_Durumu_Guncelle(ref Uydu_Dinamik_Durum_t durum, Uydu_Kontrol_Girdisi_t girdi, double deltaT_s)
        {
            durum.Tuketilen_mAh = durum.Tuketilen_mAh + (durum.Batarya_Akim_A * deltaT_s * 1000.0 / 3600.0);

            double kalanOran = 1.0 - (durum.Tuketilen_mAh / Fizik_Isleticileri_Sabitler.BATARYA_KAPASITE_MAH);
            if (kalanOran < 0.0) kalanOran = 0.0;
            double acik_devre_voltaji = Fizik_Isleticileri_Sabitler.BATARYA_BOS_VOLTAJ_V + (kalanOran * (Fizik_Isleticileri_Sabitler.BATARYA_DOLU_VOLTAJ_V - Fizik_Isleticileri_Sabitler.BATARYA_BOS_VOLTAJ_V));

            double voltaj_verim_carpani = acik_devre_voltaji / Fizik_Isleticileri_Sabitler.BATARYA_DOLU_VOLTAJ_V;
            double guncel_motor_maks_akim = Fizik_Isleticileri_Sabitler.MOTOR_MAKS_AKIM_A * voltaj_verim_carpani;

            double g1 = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi1_raw, girdi.Protokol);
            double g2 = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi2_raw, girdi.Protokol);
            double g3 = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi3_raw, girdi.Protokol);
            double g4 = Uydu_Kontrol_Girdisi_t.HamSinyali_Gaza_Cevir(girdi.mi4_raw, girdi.Protokol);

            double akim_1 = Math.Pow(g1, 4.5) * guncel_motor_maks_akim;
            double akim_2 = Math.Pow(g2, 4.5) * guncel_motor_maks_akim;
            double akim_3 = Math.Pow(g3, 4.5) * guncel_motor_maks_akim;
            double akim_4 = Math.Pow(g4, 4.5) * guncel_motor_maks_akim;

            durum.Batarya_Akim_A = akim_1 + akim_2 + akim_3 + akim_4 + Fizik_Isleticileri_Sabitler.ELEKTRONIK_BOS_AKIM_A;

            durum.Batarya_Voltaj_V = acik_devre_voltaji - (durum.Batarya_Akim_A * Fizik_Isleticileri_Sabitler.BATARYA_IC_DIRENC_OHM);
            if (durum.Batarya_Voltaj_V < 0.0) durum.Batarya_Voltaj_V = 0.0;
        }

        public static Vektor_t Aerodinamik_Kuvvet_Hesapla(Uydu_Dinamik_Durum_t mevcutDurum, Uydu_Mekanik_Parametreler_t sabitler, Vektor_t v_wind_dunya)
        {
            // Gövde (Body) Ekseni Aerodinamik Kuvveti (Silindirin Rüzgar Direnci)
            Vektor_t v_body = Tercuman.ReferansDonustur(mevcutDurum.Hiz_m_s, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);
            Vektor_t v_wind_body = Tercuman.ReferansDonustur(v_wind_dunya, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);

            double rho = Fizik_Isleticileri_Sabitler.HAVA_YOGUNLUGU_RHO;
            double cd = Fizik_Isleticileri_Sabitler.SURTUNME_KATSAYISI_CD;

            double f_govde_x = 0.5 * rho * cd * sabitler.Alan_X_m2 * ((v_wind_body.X - v_body.X) * Math.Abs(v_wind_body.X - v_body.X));
            double f_govde_y = 0.5 * rho * cd * sabitler.Alan_Y_m2 * ((v_wind_body.Y - v_body.Y) * Math.Abs(v_wind_body.Y - v_body.Y));
            double f_govde_z = 0.5 * rho * cd * sabitler.Alan_Z_m2 * ((v_wind_body.Z - v_body.Z) * Math.Abs(v_wind_body.Z - v_body.Z));

            return new Vektor_t(f_govde_x, f_govde_y, f_govde_z, Kordinat_Sistemi_t.BODY_ENU);
        }

        public static Vektor_t Parasut_Kuvveti_Hesapla(Uydu_Dinamik_Durum_t mevcutDurum, Uydu_Mekanik_Parametreler_t sabitler, Vektor_t v_wind_dunya)
        {
            // Paraşüt Gerilme Kuvveti (Tension) - Dünya ekseninde hesaplanıp Gövdeye çevrilir
            if (sabitler.Aktif_Parasut_Alani_m2 <= 0)
                return new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.BODY_ENU);

            double rho = Fizik_Isleticileri_Sabitler.HAVA_YOGUNLUGU_RHO;
            double cd = Fizik_Isleticileri_Sabitler.SURTUNME_KATSAYISI_CD; // Paraşüt Cd'si ayrı sabit olabilir, şimdilik ortak

            // Paraşüt rüzgarı Dünya ekseninde hisseder
            // Açısal hızı ve bağlama noktasını Dünya eksenine çevirerek sarkaç (pendulum) yanal hızını buluyoruz
            Vektor_t w_dunya = Tercuman.ReferansDonustur(mevcutDurum.Acisal_Hiz_rad_s, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);
            Vektor_t r_dunya = Tercuman.ReferansDonustur(sabitler.Parasut_Baglanti_Noktasi_m, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);
            
            // Fırdöndünün (paraşütün) uzaydaki gerçek hızını hesapla: V_merkez + (W x R)
            Vektor_t v_firdondu_dunya = mevcutDurum.Hiz_m_s + Vektor_t.CaprazCarpim(w_dunya, r_dunya);

            // Rüzgarın paraşüte göre bağıl hızı
            Vektor_t v_bagil_dunya = v_wind_dunya - v_firdondu_dunya;
            
            // F = 0.5 * rho * Cd * A * |V| * V_vektor
            Vektor_t f_parasut_dunya = 0.5 * rho * cd * sabitler.Aktif_Parasut_Alani_m2 * v_bagil_dunya.Buyukluk() * v_bagil_dunya;
            
            // Fırdöndüden asılan kuvvetin yönünü Gövde (BODY) eksenine çeviriyoruz
            return Tercuman.ReferansDonustur(f_parasut_dunya, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);
        }

        public static Vektor_t[] Zemin_Tekil_Kuvvetlerini_Hesapla(Uydu_Dinamik_Durum_t mevcutDurum)
        {
            Vektor_t[] f_zemin_noktalar = new Vektor_t[Fizik_Isleticileri_Sabitler.Temas_Noktalari.Length];

            double k_zemin = Fizik_Isleticileri_Sabitler.ZEMIN_YAY_KATSAYISI;
            double c_zemin = Fizik_Isleticileri_Sabitler.ZEMIN_SONUMLEME_KATSAYISI;
            double zemin_rakimi = Fizik_Isleticileri_Sabitler.ZEMIN_RAKIMI_M;

            Vektor_t acisalHiz_Dunya = Tercuman.ReferansDonustur(mevcutDurum.Acisal_Hiz_rad_s, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            for (int i = 0; i < Fizik_Isleticileri_Sabitler.Temas_Noktalari.Length; i++)
            {
                Vektor_t r_temas_lokal = Fizik_Isleticileri_Sabitler.Temas_Noktalari[i];
                Vektor_t r_temas_dunya = Tercuman.ReferansDonustur(r_temas_lokal, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);
                
                double noktaZ_Rakim = (mevcutDurum.Konum_m + r_temas_dunya).Z;

                if (noktaZ_Rakim < zemin_rakimi)
                {
                    double batma = zemin_rakimi - noktaZ_Rakim;
                    Vektor_t v_nokta_dunya = mevcutDurum.Hiz_m_s + Vektor_t.CaprazCarpim(acisalHiz_Dunya, r_temas_dunya);

                    double fZ_tepki = (k_zemin * batma) - (c_zemin * v_nokta_dunya.Z);
                    if (fZ_tepki < 0) fZ_tepki = 0; 

                    f_zemin_noktalar[i] = new Vektor_t(0, 0, fZ_tepki, Kordinat_Sistemi_t.DUNYA_ENU);
                }
                else
                {
                    f_zemin_noktalar[i] = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU);
                }
            }

            return f_zemin_noktalar;
        }

        public static Vektor_t Aerodinamik_Tork_Hesapla(Vektor_t F_aero_body, Vektor_t Aerodinamik_Merkez_Kaymasi_m)
        {
            // Gövde basınç merkezinden (Center of Pressure) kaynaklanan devrilme torku
            return Vektor_t.CaprazCarpim(Aerodinamik_Merkez_Kaymasi_m, F_aero_body);
        }

        public static Vektor_t Parasut_Torku_Hesapla(Vektor_t F_parasut_body, Vektor_t Parasut_Baglanti_Noktasi_m)
        {
            // Fırdöndü noktasından (Swivel) kaynaklanan Hacıyatmaz / PD Yay torku
            return Vektor_t.CaprazCarpim(Parasut_Baglanti_Noktasi_m, F_parasut_body);
        }

        public static Vektor_t Aerodinamik_Sonumleme_Torku_Hesapla(Vektor_t w_body)
        {
            double k = Fizik_Isleticileri_Sabitler.ROTASYONEL_SONUMLEME_KATSAYISI;
            
            // T_damp = -k * |w| * w (İzotropik Akışkan Direnci)
            return -k * w_body.Buyukluk() * w_body;
        }

        public static Vektor_t Motor_Torklarini_Hesapla(Vektor_t[] f_motorlar_body)
        {
            Vektor_t F1 = f_motorlar_body[0];
            Vektor_t F2 = f_motorlar_body[1];
            Vektor_t F3 = f_motorlar_body[2];
            Vektor_t F4 = f_motorlar_body[3];

            Vektor_t T_egilme = Vektor_t.CaprazCarpim(Fizik_Isleticileri_Sabitler.R_M1_body, F1) + Vektor_t.CaprazCarpim(Fizik_Isleticileri_Sabitler.R_M2_body, F2) +
                                Vektor_t.CaprazCarpim(Fizik_Isleticileri_Sabitler.R_M3_body, F3) + Vektor_t.CaprazCarpim(Fizik_Isleticileri_Sabitler.R_M4_body, F4);

            double yaw_carpan = Fizik_Isleticileri_Sabitler.PERVANE_YAW_TORK_KATSAYISI / Fizik_Isleticileri_Sabitler.MOTOR_ITKI_KATSAYISI;
            double yaw_net = (F2.Z + F4.Z - F1.Z - F3.Z) * yaw_carpan;

            return T_egilme + new Vektor_t(0, 0, yaw_net, Kordinat_Sistemi_t.BODY_ENU);
        }

        public static Vektor_t Zemin_Torklarini_Hesapla(Uydu_Dinamik_Durum_t mevcutDurum, Vektor_t[] f_zemin_noktalar_dunya)
        {
            Vektor_t net_zemin_torku_body = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.BODY_ENU);

            for (int i = 0; i < Fizik_Isleticileri_Sabitler.Temas_Noktalari.Length; i++)
            {
                Vektor_t kuvvet_dunya = f_zemin_noktalar_dunya[i];

                if (kuvvet_dunya.X == 0 && kuvvet_dunya.Y == 0 && kuvvet_dunya.Z == 0)
                { continue; }

                Vektor_t r_temas_lokal = Fizik_Isleticileri_Sabitler.Temas_Noktalari[i];
                Vektor_t kuvvet_body = Tercuman.ReferansDonustur(kuvvet_dunya, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);
                Vektor_t tekil_tork_body = Vektor_t.CaprazCarpim(r_temas_lokal, kuvvet_body);

                net_zemin_torku_body = net_zemin_torku_body + tekil_tork_body;
            }

            return net_zemin_torku_body;
        }

        public static Vektor_t Dogrusal_Ivme_Hesapla(Vektor_t F_net_dunya, double kutle)
        {
            return F_net_dunya / kutle;
        }

        public static Vektor_t Dogrusal_Hiz_Hesapla(Vektor_t v_eski, Vektor_t ivme, double deltaT_s)
        {
            Vektor_t yeni_hiz = v_eski + (ivme * deltaT_s);
            
            // Uyutma (Deactivation) Kalkanı: Titremeleri (Jitter) önle
            if (Math.Abs(yeni_hiz.X) < 1e-4) yeni_hiz.X = 0;
            if (Math.Abs(yeni_hiz.Y) < 1e-4) yeni_hiz.Y = 0;
            if (Math.Abs(yeni_hiz.Z) < 1e-4) yeni_hiz.Z = 0;
            
            return yeni_hiz;
        }

        public static Vektor_t Dogrusal_Konum_Hesapla(Vektor_t x_eski, Vektor_t v_yeni, double deltaT_s)
        {
            return x_eski + (v_yeni * deltaT_s);
        }

        public static Vektor_t Acisal_Ivme_Hesapla(Vektor_t T_net_body, Vektor_t w_body, Uydu_Mekanik_Parametreler_t sabitler)
        {
            double J11 = sabitler.Ixx;
            double J22 = sabitler.Iyy;
            double J33 = sabitler.Izz;
            double J12 = sabitler.Ixy; 
            double J13 = sabitler.Ixz; 
            double J23 = sabitler.Iyz; 

            double wx = w_body.X;
            double wy = w_body.Y;
            double wz = w_body.Z;

            double Lx = J11 * wx + J12 * wy + J13 * wz;
            double Ly = J12 * wx + J22 * wy + J23 * wz;
            double Lz = J13 * wx + J23 * wy + J33 * wz;

            double gyro_x = wy * Lz - wz * Ly;
            double gyro_y = wz * Lx - wx * Lz;
            double gyro_z = wx * Ly - wy * Lx;

            double Mx = T_net_body.X - gyro_x;
            double My = T_net_body.Y - gyro_y;
            double Mz = T_net_body.Z - gyro_z;

            double det = J11 * (J22 * J33 - J23 * J23) 
                       - J12 * (J12 * J33 - J23 * J13) 
                       + J13 * (J12 * J23 - J22 * J13);

            if (Math.Abs(det) < 1e-12) det = 1e-12;

            double inv11 = (J22 * J33 - J23 * J23) / det;
            double inv12 = (J13 * J23 - J12 * J33) / det;
            double inv13 = (J12 * J23 - J13 * J22) / det;
            
            double inv22 = (J11 * J33 - J13 * J13) / det;
            double inv23 = (J12 * J13 - J11 * J23) / det;
            
            double inv33 = (J11 * J22 - J12 * J12) / det;

            double alpha_x = inv11 * Mx + inv12 * My + inv13 * Mz;
            double alpha_y = inv12 * Mx + inv22 * My + inv23 * Mz; 
            double alpha_z = inv13 * Mx + inv23 * My + inv33 * Mz; 

            return new Vektor_t(alpha_x, alpha_y, alpha_z, Kordinat_Sistemi_t.BODY_ENU);
        }

        public static Vektor_t Acisal_Hiz_Hesapla(Vektor_t w_eski, Vektor_t alpha, double deltaT_s)
        {
            Vektor_t yeni_hiz = w_eski + (alpha * deltaT_s);
            
            // Uyutma (Deactivation) Kalkanı: Titremeleri (Jitter) önle
            if (Math.Abs(yeni_hiz.X) < 1e-4) yeni_hiz.X = 0;
            if (Math.Abs(yeni_hiz.Y) < 1e-4) yeni_hiz.Y = 0;
            if (Math.Abs(yeni_hiz.Z) < 1e-4) yeni_hiz.Z = 0;
            
            return yeni_hiz;
        }

        public static Kuaterniyon_t Yonelim_Hesapla(Kuaterniyon_t q_eski, Vektor_t w_yeni, double deltaT_s)
        {
            double qw = q_eski.W, qx = q_eski.X, qy = q_eski.Y, qz = q_eski.Z;
            double wx = w_yeni.X, wy = w_yeni.Y, wz = w_yeni.Z;

            double qDot_w = 0.5 * (-qx * wx - qy * wy - qz * wz);
            double qDot_x = 0.5 * ( qw * wx + qy * wz - qz * wy);
            double qDot_y = 0.5 * ( qw * wy - qx * wz + qz * wx);
            double qDot_z = 0.5 * ( qw * wz + qx * wy - qy * wx);

            Kuaterniyon_t q_yeni = new Kuaterniyon_t(
                qw + qDot_w * deltaT_s,
                qx + qDot_x * deltaT_s,
                qy + qDot_y * deltaT_s,
                qz + qDot_z * deltaT_s
            );

            q_yeni = q_yeni.Normalize();
            return q_yeni;
        }

        public static void Noktasal_Surtunme_Cozucu(
            ref Vektor_t F_net_dunya, 
            ref Vektor_t T_net_body, 
            Uydu_Dinamik_Durum_t mevcutDurum, 
            Uydu_Mekanik_Parametreler_t sabitler, 
            Vektor_t[] f_zemin_noktalar, 
            double deltaT_s)
        {
            double mu = Fizik_Isleticileri_Sabitler.ZEMIN_SURTUNME_KATSAYISI;
            double m = sabitler.Kutle_kg;

            double I_ortalama = (sabitler.Ixx + sabitler.Iyy + sabitler.Izz) / 3.0;
            double I_inv = 1.0 / I_ortalama;

            Vektor_t v_cm_next = mevcutDurum.Hiz_m_s + (F_net_dunya / m) * deltaT_s;
            Vektor_t w_next_body = mevcutDurum.Acisal_Hiz_rad_s + Acisal_Ivme_Hesapla(T_net_body, mevcutDurum.Acisal_Hiz_rad_s, sabitler) * deltaT_s;
            Vektor_t w_next_dunya = Tercuman.ReferansDonustur(w_next_body, Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);

            int noktaSayisi = Fizik_Isleticileri_Sabitler.Temas_Noktalari.Length;
            
            Vektor_t[] F_surtunme_biriken = new Vektor_t[noktaSayisi];
            Vektor_t[] r_dunya_noktalar = new Vektor_t[noktaSayisi];
            for (int i = 0; i < noktaSayisi; i++)
            {
                F_surtunme_biriken[i] = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU);
                r_dunya_noktalar[i] = Tercuman.ReferansDonustur(Fizik_Isleticileri_Sabitler.Temas_Noktalari[i], Kordinat_Sistemi_t.DUNYA_ENU, mevcutDurum.Yonelim);
            }

            int num_iterations = 10;
            for (int iter = 0; iter < num_iterations; iter++)
            {
                for (int i = 0; i < noktaSayisi; i++)
                {
                    double N = f_zemin_noktalar[i].Z;
                    if (N <= 0.001) continue; 

                    double max_fric = mu * N;
                    Vektor_t r = r_dunya_noktalar[i];

                    Vektor_t v_nokta = v_cm_next + Vektor_t.CaprazCarpim(w_next_dunya, r);
                    Vektor_t v_yatay = new Vektor_t(v_nokta.X, v_nokta.Y, 0, Kordinat_Sistemi_t.DUNYA_ENU);

                    double Kxx = (1.0 / m) + I_inv * (r.Y * r.Y + r.Z * r.Z);
                    double Kyy = (1.0 / m) + I_inv * (r.X * r.X + r.Z * r.Z);
                    double Kxy = I_inv * (-r.X * r.Y);

                    double detK = Kxx * Kyy - Kxy * Kxy;
                    if (detK < 1e-8) detK = 1e-8; 

                    double invKxx = Kyy / detK;
                    double invKyy = Kxx / detK;
                    double invKxy = -Kxy / detK;

                    double v_hedef_x = v_yatay.X / deltaT_s;
                    double v_hedef_y = v_yatay.Y / deltaT_s;

                    double dFx = -(invKxx * v_hedef_x + invKxy * v_hedef_y);
                    double dFy = -(invKxy * v_hedef_x + invKyy * v_hedef_y);

                    Vektor_t F_eski = F_surtunme_biriken[i];
                    Vektor_t F_yeni = new Vektor_t(F_eski.X + dFx, F_eski.Y + dFy, 0, Kordinat_Sistemi_t.DUNYA_ENU);

                    double f_yeni_kare = F_yeni.X * F_yeni.X + F_yeni.Y * F_yeni.Y;
                    if (f_yeni_kare > max_fric * max_fric)
                    {
                        double oran = max_fric / Math.Sqrt(f_yeni_kare);
                        F_yeni.X *= oran;
                        F_yeni.Y *= oran;
                    }

                    Vektor_t dF_uygulanan = new Vektor_t(F_yeni.X - F_eski.X, F_yeni.Y - F_eski.Y, 0, Kordinat_Sistemi_t.DUNYA_ENU);
                    F_surtunme_biriken[i] = F_yeni; 

                    v_cm_next.X += (dF_uygulanan.X / m) * deltaT_s;
                    v_cm_next.Y += (dF_uygulanan.Y / m) * deltaT_s;

                    Vektor_t tork_dF_dunya = Vektor_t.CaprazCarpim(r, dF_uygulanan);
                    w_next_dunya.X += (tork_dF_dunya.X * I_inv) * deltaT_s;
                    w_next_dunya.Y += (tork_dF_dunya.Y * I_inv) * deltaT_s;
                    w_next_dunya.Z += (tork_dF_dunya.Z * I_inv) * deltaT_s;
                }
            }

            for (int i = 0; i < noktaSayisi; i++)
            {
                if (F_surtunme_biriken[i].X == 0 && F_surtunme_biriken[i].Y == 0) continue;

                F_net_dunya = F_net_dunya + F_surtunme_biriken[i];

                Vektor_t tork_fric_dunya = Vektor_t.CaprazCarpim(r_dunya_noktalar[i], F_surtunme_biriken[i]);
                Vektor_t tork_fric_body = Tercuman.ReferansDonustur(tork_fric_dunya, Kordinat_Sistemi_t.BODY_ENU, mevcutDurum.Yonelim);
                T_net_body = T_net_body + tork_fric_body;
            }
        }
    }
}




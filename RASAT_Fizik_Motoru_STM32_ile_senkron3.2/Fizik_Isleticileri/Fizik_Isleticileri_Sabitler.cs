using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    // ========================================================================
    // MEKANİK SABİTLER KÜTÜPHANESİ (DİNAMİK)
    // ========================================================================
    public static class Fizik_Isleticileri_Sabitler
    {
        // --------------------------------------------------------------------
        // FAZ 0: DÜNYA SABİTLERİ VE DEĞİŞMEZ UYDU SABİTLERİ
        // --------------------------------------------------------------------
        public static double GRAVITY_M_S2 = 9.80084;
        public static double HAVA_YOGUNLUGU_RHO = 1.1;       
        public static double SURTUNME_KATSAYISI_CD = 1.5;    
        public static double ROTASYONEL_SONUMLEME_KATSAYISI = 0.01; 
        
        public static Vektor_t MAG_FIELD_dunya = new Vektor_t(24.0, 2.0, 40.0, Kordinat_Sistemi_t.DUNYA_ENU); 

        // Motor - Elektrik Karakteristiği
        public static double MOTOR_KV = 1800.0;             
        public static double MOTOR_YUK_VERIMI = 0.788;      
        public static double MOTOR_ITKI_KATSAYISI = 1.5e-8; 
        public static double PERVANE_YAW_TORK_KATSAYISI = 1.2e-9; 
        public static double MOTOR_MAKS_AKIM_A = 30.0;      
        public static double MOTOR_TEPKI_SURESI_TAU_S = 0.06; 
        
        public static double BATARYA_DOLU_VOLTAJ_V = 16.8;  
        public static double BATARYA_BOS_VOLTAJ_V = 13.0;   
        public static double BATARYA_KAPASITE_MAH = 4000.0; 
        public static double ELEKTRONIK_BOS_AKIM_A = 0.5;   
        public static double BATARYA_IC_DIRENC_OHM = 0.02;                                          
        
        // --------------------------------------------------------------------
        // GEOMETRİ: QUADCOPTER KOLLARI (BODY_ENU)
        // --------------------------------------------------------------------
        public static double MOTOR_KOL_UZUNLUGU_M = 0.15036;          
        public static double MOTOR_Z_KAYMASI_M = 0.12880;            
        public static double d_motor = MOTOR_KOL_UZUNLUGU_M * 0.7071; 
        public static double h_motor = MOTOR_Z_KAYMASI_M;
        
        public static Vektor_t R_M1_body = new Vektor_t(d_motor, d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);   
        public static Vektor_t R_M2_body = new Vektor_t(-d_motor, d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);  
        public static Vektor_t R_M3_body = new Vektor_t(-d_motor, -d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU); 
        public static Vektor_t R_M4_body = new Vektor_t(d_motor, -d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);  

        // --------------------------------------------------------------------
        // GEOMETRİ: TABAN VE TEMAS NOKTALARI (BODY_ENU)
        // --------------------------------------------------------------------
        public static double TABAN_YARICAPI_M = 0.070;               
        public static double TABAN_Z_KAYMASI_M = -0.1262;            
        public static double d_taban = TABAN_YARICAPI_M * 0.7071;     
        public static double h_taban = TABAN_Z_KAYMASI_M;
        
        public static Vektor_t T_1_body = new Vektor_t(d_taban, d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);   
        public static Vektor_t T_2_body = new Vektor_t(-d_taban, d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);  
        public static Vektor_t T_3_body = new Vektor_t(-d_taban, -d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU); 
        public static Vektor_t T_4_body = new Vektor_t(d_taban, -d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);  

        public static Vektor_t[] Temas_Noktalari = new Vektor_t[] { T_1_body, T_2_body, T_3_body, T_4_body, R_M1_body, R_M2_body, R_M3_body, R_M4_body };

        // --------------------------------------------------------------------
        // ZEMİN ETKİSİ, RAKIM VE ATMOSFER/GPS SABİTLERİ
        // --------------------------------------------------------------------
        public static double ZEMIN_RAKIMI_M = 980.0;           
        public static double BASLANGIC_YUKSEKLIGI_M = 1000.0;  
        public static double ZEMIN_YAY_KATSAYISI = 1500.0;     
        public static double ZEMIN_SONUMLEME_KATSAYISI = 45.0; 
        public static double ZEMIN_SURTUNME_KATSAYISI = 0.50;  

        public static double DENIZ_SEVIYESI_BASINCI_PA = 101325.0;
        public static double SICAKLIK_LAPSE_RATE = 0.0065;
        public static double GPS_BASLANGIC_ENLEM = 38.83;
        public static double GPS_BASLANGIC_BOYLAM = 33.29;

        // ====================================================================
        // UÇUŞ FAZLARI (PRESETLER)
        // ====================================================================

        public static Uydu_Mekanik_Parametreler_t Tasiyici_Faz = new Uydu_Mekanik_Parametreler_t();
        public static Uydu_Mekanik_Parametreler_t GorevYuku_Kapali_Faz = new Uydu_Mekanik_Parametreler_t();
        public static Uydu_Mekanik_Parametreler_t GorevYuku_Acik_Faz = new Uydu_Mekanik_Parametreler_t();
        public static Uydu_Mekanik_Parametreler_t APAM_Acik_Faz = new Uydu_Mekanik_Parametreler_t();


        // --------------------------------------------------------------------
        // GÜNCELLEME METODU (UI'dan gelen değerleri uygular)
        // --------------------------------------------------------------------
        public static void SabitleriGuncelle(Simulasyon_Genel_Ayarlari_t ayarlar)
        {
            if (ayarlar == null) return;

            // Çevre Ayarları
            GRAVITY_M_S2 = ayarlar.CevreAyarlari.Yercekimi;
            HAVA_YOGUNLUGU_RHO = ayarlar.CevreAyarlari.HavaYogunlugu;
            SURTUNME_KATSAYISI_CD = ayarlar.CevreAyarlari.SurtunmeCd;
            ZEMIN_RAKIMI_M = ayarlar.CevreAyarlari.ZeminRakimi;
            BASLANGIC_YUKSEKLIGI_M = ayarlar.CevreAyarlari.BaslangicYuksekligi;
            MAG_FIELD_dunya = new Vektor_t(ayarlar.CevreAyarlari.MagX, ayarlar.CevreAyarlari.MagY, ayarlar.CevreAyarlari.MagZ, Kordinat_Sistemi_t.DUNYA_ENU);
            
            DENIZ_SEVIYESI_BASINCI_PA = ayarlar.CevreAyarlari.DenizSeviyesiBasinci;
            SICAKLIK_LAPSE_RATE = ayarlar.CevreAyarlari.SicaklikLapseRate;
            GPS_BASLANGIC_ENLEM = ayarlar.CevreAyarlari.GpsBaslangicEnlem;
            GPS_BASLANGIC_BOYLAM = ayarlar.CevreAyarlari.GpsBaslangicBoylam;

            // Motor ve Batarya Ayarları
            MOTOR_KV = ayarlar.MotorAyarlari.MotorKV;
            MOTOR_YUK_VERIMI = ayarlar.MotorAyarlari.MotorYukVerimi;
            MOTOR_ITKI_KATSAYISI = ayarlar.MotorAyarlari.ItkiKatsayisi;
            PERVANE_YAW_TORK_KATSAYISI = ayarlar.MotorAyarlari.YawTorkKatsayisi;
            MOTOR_TEPKI_SURESI_TAU_S = ayarlar.MotorAyarlari.MotorTepkiSuresi;
            BATARYA_DOLU_VOLTAJ_V = ayarlar.MotorAyarlari.DoluVoltaj;
            BATARYA_BOS_VOLTAJ_V = ayarlar.MotorAyarlari.BosVoltaj;
            BATARYA_KAPASITE_MAH = ayarlar.MotorAyarlari.Kapasite;
            BATARYA_IC_DIRENC_OHM = ayarlar.MotorAyarlari.IcDirenc;
            ROTASYONEL_SONUMLEME_KATSAYISI = ayarlar.MotorAyarlari.RotasyonelSonumlemeKatsayisi;
            ELEKTRONIK_BOS_AKIM_A = ayarlar.MotorAyarlari.ElektronikBosAkim;

            // Geometri Ayarları (ve türetilmiş değerler)
            MOTOR_KOL_UZUNLUGU_M = ayarlar.GeometriAyarlari.MotorKolUzunlugu;
            MOTOR_Z_KAYMASI_M = ayarlar.GeometriAyarlari.MotorZKaymasi;
            d_motor = MOTOR_KOL_UZUNLUGU_M * 0.7071;
            h_motor = MOTOR_Z_KAYMASI_M;
            
            R_M1_body = new Vektor_t(d_motor, d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);
            R_M2_body = new Vektor_t(-d_motor, d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);
            R_M3_body = new Vektor_t(-d_motor, -d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);
            R_M4_body = new Vektor_t(d_motor, -d_motor, h_motor, Kordinat_Sistemi_t.BODY_ENU);

            TABAN_YARICAPI_M = ayarlar.GeometriAyarlari.TabanYaricapi;
            TABAN_Z_KAYMASI_M = ayarlar.GeometriAyarlari.TabanZKaymasi;
            d_taban = TABAN_YARICAPI_M * 0.7071;
            h_taban = TABAN_Z_KAYMASI_M;
            
            T_1_body = new Vektor_t(d_taban, d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);
            T_2_body = new Vektor_t(-d_taban, d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);
            T_3_body = new Vektor_t(-d_taban, -d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);
            T_4_body = new Vektor_t(d_taban, -d_taban, h_taban, Kordinat_Sistemi_t.BODY_ENU);

            Temas_Noktalari = new Vektor_t[] { T_1_body, T_2_body, T_3_body, T_4_body, R_M1_body, R_M2_body, R_M3_body, R_M4_body };

            // Uçuş Fazları (Dinamik Parametreler)
            Tasiyici_Faz = FazaCevir(ayarlar.TasiyiciFaz);
            GorevYuku_Kapali_Faz = FazaCevir(ayarlar.GorevYukuKapaliFaz);
            GorevYuku_Acik_Faz = FazaCevir(ayarlar.GorevYukuAcikFaz);
            APAM_Acik_Faz = FazaCevir(ayarlar.ApamAcikFaz);

            // Sensör Ayarlarını Güncelle
            Sensor_Jeneratoru_Sabitler.SensorAyarlariniUygula(ayarlar);
        }

        private static Uydu_Mekanik_Parametreler_t FazaCevir(Faz_Dinamik_Ayarlari_t f)
        {
            return new Uydu_Mekanik_Parametreler_t
            {
                Kutle_kg = f.Kutle_kg,
                Ixx = f.Ixx, Iyy = f.Iyy, Izz = f.Izz,
                Ixy = f.Ixy, Ixz = f.Ixz, Iyz = f.Iyz,
                Alan_X_m2 = f.AlanX, Alan_Y_m2 = f.AlanY, Alan_Z_m2 = f.AlanZ,
                Aktif_Parasut_Alani_m2 = f.AktifParasutAlani,
                Aerodinamik_Merkez_Kaymasi_m = new Vektor_t(0, 0, f.AeroMerkezZ, Kordinat_Sistemi_t.BODY_ENU),
                Parasut_Baglanti_Noktasi_m = new Vektor_t(0, 0, f.ParasutBaglantiZ, Kordinat_Sistemi_t.BODY_ENU)
            };
        }
    }
}




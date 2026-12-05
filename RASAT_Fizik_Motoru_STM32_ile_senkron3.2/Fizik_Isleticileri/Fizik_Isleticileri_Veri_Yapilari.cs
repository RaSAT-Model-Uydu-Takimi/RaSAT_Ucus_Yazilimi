using System;

namespace RASAT_Fizik_Motoru_STM32_ile_senkron3._2
{
    // ========================================================================
    // 1. REFERANS SİSTEMLERİ (COORDINATE FRAMES)
    // ========================================================================
    public enum Kordinat_Sistemi_t
    {
        TANIMSIZ = 0,
        DUNYA_ENU = 1, // X: Doğu(Sağ), Y: Kuzey(İleri), Z: Yukarı
        DUNYA_NED = 2, // X: Kuzey(İleri), Y: Doğu(Sağ), Z: Aşağı (Klasik) VEYA X:Doğu Y:Kuzey Z:Aşağı
        DUNYA_WND = 3, // X: Batı(Sol), Y: Kuzey(İleri), Z: Aşağı
        BODY_ENU = 4,  // X: Sağ, Y: Ön(Burun), Z: Yukarı
        BODY_NED = 5,  // X: Ön(Burun), Y: Sağ, Z: Aşağı (Klasik) VEYA X:Sağ Y:Burun Z:Aşağı
        BODY_WND = 6   // X: Sol, Y: Ön(Burun), Z: Aşağı
    }

    // ========================================================================
    // 2. AKILLI 3D VEKTÖR YAPISI (SMART VECTOR STRUCT)
    // ========================================================================
    public struct Vektor_t
    {
        public double X;
        public double Y;
        public double Z;
        public Kordinat_Sistemi_t ReferansSistemi;

        public Vektor_t(double x, double y, double z, Kordinat_Sistemi_t refSistemi)
        {
            X = x; Y = y; Z = z; ReferansSistemi = refSistemi;
        }

        public static Vektor_t operator +(Vektor_t v1, Vektor_t v2)
        {
            if (v1.ReferansSistemi != v2.ReferansSistemi)
                throw new InvalidOperationException($"Fizik Hatası: Eksen uyumsuzluğu ({v1.ReferansSistemi} vs {v2.ReferansSistemi})!");
            return new Vektor_t(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z, v1.ReferansSistemi);
        }

        public static Vektor_t operator -(Vektor_t v1, Vektor_t v2)
        {
            if (v1.ReferansSistemi != v2.ReferansSistemi)
                throw new InvalidOperationException($"Fizik Hatası: Eksen uyumsuzluğu ({v1.ReferansSistemi} vs {v2.ReferansSistemi})!");
            return new Vektor_t(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z, v1.ReferansSistemi);
        }

        public static Vektor_t operator *(Vektor_t v, double skaler) => new Vektor_t(v.X * skaler, v.Y * skaler, v.Z * skaler, v.ReferansSistemi);
        public static Vektor_t operator *(double skaler, Vektor_t v) => v * skaler;
        
        public static Vektor_t operator /(Vektor_t v, double skaler)
        {
            if (Math.Abs(skaler) < 1e-12) throw new DivideByZeroException("Fizik Hatası: Sıfıra bölme!");
            return new Vektor_t(v.X / skaler, v.Y / skaler, v.Z / skaler, v.ReferansSistemi);
        }

        public static Vektor_t operator -(Vektor_t v) => new Vektor_t(-v.X, -v.Y, -v.Z, v.ReferansSistemi);

        public double Buyukluk() => Math.Sqrt(X * X + Y * Y + Z * Z);

        public Vektor_t Normalize()
        {
            double mag = Buyukluk();
            if (mag < 1e-9) return new Vektor_t(0, 0, 0, ReferansSistemi);
            return this / mag;
        }

        public static double NoktaCarpim(Vektor_t v1, Vektor_t v2)
        {
            if (v1.ReferansSistemi != v2.ReferansSistemi) throw new InvalidOperationException("Eksen uyumsuzluğu!");
            return (v1.X * v2.X) + (v1.Y * v2.Y) + (v1.Z * v2.Z);
        }

        public static Vektor_t CaprazCarpim(Vektor_t v1, Vektor_t v2)
        {
            if (v1.ReferansSistemi != v2.ReferansSistemi) throw new InvalidOperationException("Eksen uyumsuzluğu!");
            return new Vektor_t(
                (v1.Y * v2.Z) - (v1.Z * v2.Y),
                (v1.Z * v2.X) - (v1.X * v2.Z),
                (v1.X * v2.Y) - (v1.Y * v2.X),
                v1.ReferansSistemi);
        }
    }

    // ========================================================================
    // 3. YÖNELİM VE ROTASYON YAPISI (QUATERNION STRUCT)
    // ========================================================================
    public struct Kuaterniyon_t
    {
        public double W; public double X; public double Y; public double Z;

        public Kuaterniyon_t(double w, double x, double y, double z) { W = w; X = x; Y = y; Z = z; }

        public static Kuaterniyon_t BirimKuaterniyon => new Kuaterniyon_t(1.0, 0.0, 0.0, 0.0);

        public Kuaterniyon_t Normalize()
        {
            double mag = Math.Sqrt(W * W + X * X + Y * Y + Z * Z);
            if (mag > 1e-9) return new Kuaterniyon_t(W / mag, X / mag, Y / mag, Z / mag);
            return BirimKuaterniyon;
        }
    }

    // ========================================================================
    // 3.5 EULER AÇILARI (İNSAN OKUNABİLİR YÖNELİM VE OFSET)
    // ========================================================================
    public enum Donus_Sirasi_t
    {
        PRY = 1,
        PYR = 2,
        RPY = 3,
        RYP = 4,
        YPR = 5,
        YRP = 6
    }

    public struct EulerYonelim_t
    {
        public double Pitch;
        public double Roll;
        public double Yaw;
        public Kuaterniyon_t Sifir_Yonelimi_q;
        public Donus_Sirasi_t DSira;
        public Kordinat_Sistemi_t Yonelim_Eksen_Duruslari;

        public EulerYonelim_t(double pitch, double roll, double yaw, Kuaterniyon_t sifir_yonelimi_q, Donus_Sirasi_t dSira, Kordinat_Sistemi_t yonelim_eksen_duruslari)
        {
            Pitch = pitch;
            Roll = roll;
            Yaw = yaw;
            Sifir_Yonelimi_q = sifir_yonelimi_q;
            DSira = dSira;
            Yonelim_Eksen_Duruslari = yonelim_eksen_duruslari;
        }
    }

    // ========================================================================
    // 4. UYDU MEKANİK PARAMETRELERİ (STATİK CONFİG TİPİ)
    // ========================================================================
    public struct Uydu_Mekanik_Parametreler_t
    {
        public double Kutle_kg;
        public double Ixx; public double Iyy; public double Izz;
        public double Ixy; public double Ixz; public double Iyz;
        public double Alan_X_m2; public double Alan_Y_m2; public double Alan_Z_m2;
        public Vektor_t Aerodinamik_Merkez_Kaymasi_m;
        public Vektor_t Parasut_Baglanti_Noktasi_m;
        public double Aktif_Parasut_Alani_m2;
    }

    // ========================================================================
    // 5. UYDU DİNAMİK DURUMU (KİNEMATİK STATE)
    // ========================================================================
    public struct Uydu_Dinamik_Durum_t
    {
        public Vektor_t Konum_m;           
        public Vektor_t Hiz_m_s;           
        public Vektor_t Ivme_m_s2;         
        
        public Kuaterniyon_t Yonelim;
        public EulerYonelim_t Yonelim_Acilari_deg;  
        
        public Vektor_t Acisal_Hiz_rad_s;  
        public Vektor_t Acisal_Ivme_rad_s2;
        
        public double Batarya_Voltaj_V;
        public double Batarya_Akim_A;
        public double Tuketilen_mAh;

        public double Motor_1_Gazi; 
        public double Motor_2_Gazi; 
        public double Motor_3_Gazi; 
        public double Motor_4_Gazi;

        public static Uydu_Dinamik_Durum_t VarsayilanOlustur(double zeminRakimi_m, double baslangicIrtifaEki_m, double baslangicVolt)
        {
            return new Uydu_Dinamik_Durum_t
            {
                Konum_m = new Vektor_t(0, 0, zeminRakimi_m + baslangicIrtifaEki_m, Kordinat_Sistemi_t.DUNYA_ENU),
                Hiz_m_s = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU),
                Ivme_m_s2 = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU),
                
                Yonelim = Kuaterniyon_t.BirimKuaterniyon,
                Yonelim_Acilari_deg = new EulerYonelim_t(0, 0, 0, Kuaterniyon_t.BirimKuaterniyon, Donus_Sirasi_t.PRY, Kordinat_Sistemi_t.BODY_ENU),
                
                Acisal_Hiz_rad_s = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.BODY_ENU),
                Acisal_Ivme_rad_s2 = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.BODY_ENU),
                
                Batarya_Voltaj_V = baslangicVolt,
                Batarya_Akim_A = 0,
                Tuketilen_mAh = 0,
                
                Motor_1_Gazi = 0, Motor_2_Gazi = 0, Motor_3_Gazi = 0, Motor_4_Gazi = 0
            };
        }
    }

    // ========================================================================
    // 6. KONTROL GİRDİLERİ VE PROTOKOL SEÇİMİ
    // ========================================================================
    public enum Motor_Protokol_t
    {
        PWM_1000_2000 = 0, 
        DSHOT_11BIT = 1    
    }

    public struct Uydu_Kontrol_Girdisi_t
    {
        public ushort mi1_raw; 
        public ushort mi2_raw; 
        public ushort mi3_raw; 
        public ushort mi4_raw; 
        public Motor_Protokol_t Protokol;       
        public bool SEP;   
        public bool SGM;   
        public bool APAM;  
        public bool BUZZ;  

        public static double HamSinyali_Gaza_Cevir(ushort ham_deger, Motor_Protokol_t protokol)
        {
            if (protokol == Motor_Protokol_t.PWM_1000_2000)
            {
                if (ham_deger <= 1000) return 0.0;
                if (ham_deger >= 2000) return 1.0;
                return (ham_deger - 1000.0) / 1000.0;
            }
            else
            {
                if (ham_deger <= 47) return 0.0;
                if (ham_deger >= 2047) return 1.0;
                return (ham_deger - 47.0) / 2000.0;
            }
        }
    }

    // ========================================================================
    // 7. SİMÜLASYON ÇEVRE ŞARTLARI VE HATA ENJEKSİYONU
    // ========================================================================
    public struct Simulasyon_Cevre_Sartlari_t
    {
        public Vektor_t Ruzgar_Hizi_m_s;      
        public Vektor_t Harici_Kuvvet_N;      
        public Vektor_t Harici_Tork_Nm;       

        public double Motor_1_Verim_Carpani;
        public double Motor_2_Verim_Carpani;
        public double Motor_3_Verim_Carpani;
        public double Motor_4_Verim_Carpani;

        public double Motor_1_Maks_Guc_Siniri;
        public double Motor_2_Maks_Guc_Siniri;
        public double Motor_3_Maks_Guc_Siniri;
        public double Motor_4_Maks_Guc_Siniri;

        public static Simulasyon_Cevre_Sartlari_t VarsayilanOlustur()
        {
            return new Simulasyon_Cevre_Sartlari_t
            {
                Ruzgar_Hizi_m_s = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU),
                Harici_Kuvvet_N = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.DUNYA_ENU),
                Harici_Tork_Nm = new Vektor_t(0, 0, 0, Kordinat_Sistemi_t.BODY_ENU),
                
                Motor_1_Verim_Carpani = 1.0, Motor_2_Verim_Carpani = 1.0, 
                Motor_3_Verim_Carpani = 1.0, Motor_4_Verim_Carpani = 1.0,
                
                Motor_1_Maks_Guc_Siniri = 1.0, Motor_2_Maks_Guc_Siniri = 1.0,
                Motor_3_Maks_Guc_Siniri = 1.0, Motor_4_Maks_Guc_Siniri = 1.0
            };
        }
    }











    // ========================================================================// ========================================================================
    // ========================================================================
    // TERCÜMAN: REFERANS SİSTEMİ DÖNÜŞTÜRÜCÜ (UNIVERSAL TRANSLATOR)
    // ========================================================================
    public static class Tercuman
    {
        public static Vektor_t ReferansDonustur(Vektor_t kaynakVektor, Kordinat_Sistemi_t hedefSistem, Kuaterniyon_t yonelim)
        {
            if (kaynakVektor.ReferansSistemi == hedefSistem)
                return kaynakVektor;

            Vektor_t enuKaynak = kaynakVektor;
            bool isBody = false;

            switch (kaynakVektor.ReferansSistemi)
            {
                case Kordinat_Sistemi_t.DUNYA_NED:
                    enuKaynak = new Vektor_t(kaynakVektor.Y, kaynakVektor.X, -kaynakVektor.Z, Kordinat_Sistemi_t.DUNYA_ENU);
                    break;
                case Kordinat_Sistemi_t.DUNYA_WND:
                    enuKaynak = new Vektor_t(-kaynakVektor.X, kaynakVektor.Y, -kaynakVektor.Z, Kordinat_Sistemi_t.DUNYA_ENU);
                    break;
                case Kordinat_Sistemi_t.BODY_NED:
                    enuKaynak = new Vektor_t(kaynakVektor.Y, kaynakVektor.X, -kaynakVektor.Z, Kordinat_Sistemi_t.BODY_ENU);
                    isBody = true;
                    break;
                case Kordinat_Sistemi_t.BODY_WND:
                    enuKaynak = new Vektor_t(-kaynakVektor.X, kaynakVektor.Y, -kaynakVektor.Z, Kordinat_Sistemi_t.BODY_ENU);
                    isBody = true;
                    break;
                case Kordinat_Sistemi_t.BODY_ENU:
                    isBody = true;
                    break;
            }

            Vektor_t enuHedef = enuKaynak;
            bool isHedefBody = (hedefSistem == Kordinat_Sistemi_t.BODY_ENU || hedefSistem == Kordinat_Sistemi_t.BODY_NED || hedefSistem == Kordinat_Sistemi_t.BODY_WND);

            if (isBody && !isHedefBody)
            {
                enuHedef = GovdedenDunyayaCevir(enuKaynak, yonelim);
            }
            else if (!isBody && isHedefBody)
            {
                enuHedef = DunyadanGovdeyeCevir(enuKaynak, yonelim);
            }

            switch (hedefSistem)
            {
                case Kordinat_Sistemi_t.DUNYA_NED:
                case Kordinat_Sistemi_t.BODY_NED:
                    return new Vektor_t(enuHedef.Y, enuHedef.X, -enuHedef.Z, hedefSistem);
                case Kordinat_Sistemi_t.DUNYA_WND:
                case Kordinat_Sistemi_t.BODY_WND:
                    return new Vektor_t(-enuHedef.X, enuHedef.Y, -enuHedef.Z, hedefSistem);
                default:
                    enuHedef.ReferansSistemi = hedefSistem;
                    return enuHedef;
            }
        }

        private static Vektor_t GovdedenDunyayaCevir(Vektor_t govdeVektoru, Kuaterniyon_t q)
        {
            double num = q.X * 2.0; double num2 = q.Y * 2.0; double num3 = q.Z * 2.0;
            double num4 = q.X * num; double num5 = q.Y * num2; double num6 = q.Z * num3;
            double num7 = q.X * num2; double num8 = q.X * num3; double num9 = q.Y * num3;
            double num10 = q.W * num; double num11 = q.W * num2; double num12 = q.W * num3;

            double rx = (1.0 - (num5 + num6)) * govdeVektoru.X + (num7 - num12) * govdeVektoru.Y + (num8 + num11) * govdeVektoru.Z;
            double ry = (num7 + num12) * govdeVektoru.X + (1.0 - (num4 + num6)) * govdeVektoru.Y + (num9 - num10) * govdeVektoru.Z;
            double rz = (num8 - num11) * govdeVektoru.X + (num9 + num10) * govdeVektoru.Y + (1.0 - (num4 + num5)) * govdeVektoru.Z;

            return new Vektor_t(rx, ry, rz, Kordinat_Sistemi_t.DUNYA_ENU);
        }

        private static Vektor_t DunyadanGovdeyeCevir(Vektor_t dunyaVektoru, Kuaterniyon_t q)
        {
            double num = -q.X * 2.0; double num2 = -q.Y * 2.0; double num3 = -q.Z * 2.0;
            double num4 = (-q.X) * num; double num5 = (-q.Y) * num2; double num6 = (-q.Z) * num3;
            double num7 = (-q.X) * num2; double num8 = (-q.X) * num3; double num9 = (-q.Y) * num3;
            double num10 = q.W * num; double num11 = q.W * num2; double num12 = q.W * num3;

            double rx = (1.0 - (num5 + num6)) * dunyaVektoru.X + (num7 - num12) * dunyaVektoru.Y + (num8 + num11) * dunyaVektoru.Z;
            double ry = (num7 + num12) * dunyaVektoru.X + (1.0 - (num4 + num6)) * dunyaVektoru.Y + (num9 - num10) * dunyaVektoru.Z;
            double rz = (num8 - num11) * dunyaVektoru.X + (num9 + num10) * dunyaVektoru.Y + (1.0 - (num4 + num5)) * dunyaVektoru.Z;

            return new Vektor_t(rx, ry, rz, Kordinat_Sistemi_t.BODY_ENU);
        }

        private static Kuaterniyon_t QuatMult(Kuaterniyon_t q1, Kuaterniyon_t q2)
        {
            return new Kuaterniyon_t(
                q1.W * q2.W - q1.X * q2.X - q1.Y * q2.Y - q1.Z * q2.Z,
                q1.W * q2.X + q1.X * q2.W + q1.Y * q2.Z - q1.Z * q2.Y,
                q1.W * q2.Y - q1.X * q2.Z + q1.Y * q2.W + q1.Z * q2.X,
                q1.W * q2.Z + q1.X * q2.Y - q1.Y * q2.X + q1.Z * q2.W
            );
        }

        private static Kuaterniyon_t EksenDondur(double angleDeg, char axis, double sign)
        {
            double halfRad = (angleDeg * Math.PI / 180.0) / 2.0;
            double s = Math.Sin(halfRad) * sign;
            double c = Math.Cos(halfRad);
            if (axis == 'X') return new Kuaterniyon_t(c, s, 0, 0);
            if (axis == 'Y') return new Kuaterniyon_t(c, 0, s, 0);
            if (axis == 'Z') return new Kuaterniyon_t(c, 0, 0, s);
            return Kuaterniyon_t.BirimKuaterniyon;
        }

        public static Kuaterniyon_t EulerToKuaterniyon(EulerYonelim_t euler)
        {
            Kuaterniyon_t qP, qR, qY;

            switch (euler.Yonelim_Eksen_Duruslari)
            {
                case Kordinat_Sistemi_t.BODY_NED:
                case Kordinat_Sistemi_t.DUNYA_NED:
                    qP = EksenDondur(euler.Pitch, 'Y', 1.0);
                    qR = EksenDondur(euler.Roll, 'X', 1.0);
                    qY = EksenDondur(euler.Yaw, 'Z', -1.0);
                    break;

                case Kordinat_Sistemi_t.BODY_WND:
                case Kordinat_Sistemi_t.DUNYA_WND:
                    qP = EksenDondur(euler.Pitch, 'X', -1.0);
                    qR = EksenDondur(euler.Roll, 'Y', 1.0);
                    qY = EksenDondur(euler.Yaw, 'Z', -1.0);
                    break;

                case Kordinat_Sistemi_t.BODY_ENU:
                case Kordinat_Sistemi_t.DUNYA_ENU:
                default:
                    qP = EksenDondur(euler.Pitch, 'X', 1.0);
                    qR = EksenDondur(euler.Roll, 'Y', 1.0);
                    qY = EksenDondur(euler.Yaw, 'Z', 1.0);
                    break;
            }

            Kuaterniyon_t qLocal = Kuaterniyon_t.BirimKuaterniyon;

            switch (euler.DSira)
            {
                case Donus_Sirasi_t.PRY: qLocal = QuatMult(qP, QuatMult(qR, qY)); break;
                case Donus_Sirasi_t.PYR: qLocal = QuatMult(qP, QuatMult(qY, qR)); break;
                case Donus_Sirasi_t.RPY: qLocal = QuatMult(qR, QuatMult(qP, qY)); break;
                case Donus_Sirasi_t.RYP: qLocal = QuatMult(qR, QuatMult(qY, qP)); break;
                case Donus_Sirasi_t.YPR: qLocal = QuatMult(qY, QuatMult(qP, qR)); break;
                case Donus_Sirasi_t.YRP: qLocal = QuatMult(qY, QuatMult(qR, qP)); break;
            }

            Kuaterniyon_t finalQ = QuatMult(euler.Sifir_Yonelimi_q, qLocal);
            finalQ = finalQ.Normalize();
            return finalQ;
        }

        // ========================================================================
        // TERS KİNEMATİK ÇÖZÜCÜ (36 KOMBİNASYON İÇİN EVRENSEL MATRİS YAKLAŞIMI)
        // ========================================================================

        private static double[] ToMat(Kuaterniyon_t q)
        {
            double x2 = q.X * q.X, y2 = q.Y * q.Y, z2 = q.Z * q.Z;
            double xy = q.X * q.Y, xz = q.X * q.Z, yz = q.Y * q.Z;
            double wx = q.W * q.X, wy = q.W * q.Y, wz = q.W * q.Z;
            return new double[] {
                1.0 - 2.0 * (y2 + z2), 2.0 * (xy - wz), 2.0 * (xz + wy),
                2.0 * (xy + wz), 1.0 - 2.0 * (x2 + z2), 2.0 * (yz - wx),
                2.0 * (xz - wy), 2.0 * (yz + wx), 1.0 - 2.0 * (x2 + y2)
            };
        }

        private static void XYZ(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, R[2])));
            if (Math.Abs(R[2]) < 0.99999) { t1 = Math.Atan2(-R[5], R[8]); t3 = Math.Atan2(-R[1], R[0]); }
            else { t1 = Math.Atan2(R[7], R[4]); t3 = 0; }
        }
        private static void XZY(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, -R[1])));
            if (Math.Abs(R[1]) < 0.99999) { t1 = Math.Atan2(R[7], R[4]); t3 = Math.Atan2(R[2], R[0]); }
            else { t1 = Math.Atan2(-R[5], R[8]); t3 = 0; }
        }
        private static void YXZ(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, -R[5])));
            if (Math.Abs(R[5]) < 0.99999) { t1 = Math.Atan2(R[2], R[8]); t3 = Math.Atan2(R[3], R[4]); }
            else { t1 = Math.Atan2(-R[6], R[0]); t3 = 0; }
        }
        private static void YZX(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, R[3])));
            if (Math.Abs(R[3]) < 0.99999) { t1 = Math.Atan2(-R[6], R[0]); t3 = Math.Atan2(-R[5], R[4]); }
            else { t1 = Math.Atan2(R[2], R[8]); t3 = 0; }
        }
        private static void ZXY(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, R[7])));
            if (Math.Abs(R[7]) < 0.99999) { t1 = Math.Atan2(-R[1], R[4]); t3 = Math.Atan2(-R[6], R[8]); }
            else { t1 = Math.Atan2(R[3], R[0]); t3 = 0; }
        }
        private static void ZYX(double[] R, out double t1, out double t2, out double t3)
        {
            t2 = Math.Asin(Math.Max(-1.0, Math.Min(1.0, -R[6])));
            if (Math.Abs(R[6]) < 0.99999) { t1 = Math.Atan2(R[3], R[0]); t3 = Math.Atan2(R[7], R[8]); }
            else { t1 = Math.Atan2(-R[1], R[4]); t3 = 0; }
        }

        public static EulerYonelim_t KuaterniyonToEuler(Kuaterniyon_t yonelim, Kordinat_Sistemi_t hedefSistem, Kuaterniyon_t sifirYonelimi, Donus_Sirasi_t donusSirasi)
        {
            // 1. Ofseti ters yönde çıkar (Q_local = Q_offset^-1 * Q_absolute)
            Kuaterniyon_t offsetInv = new Kuaterniyon_t(sifirYonelimi.W, -sifirYonelimi.X, -sifirYonelimi.Y, -sifirYonelimi.Z);
            Kuaterniyon_t qLocal = QuatMult(offsetInv, yonelim);
            qLocal = qLocal.Normalize();

            // 2. Hedef sisteme göre Pitch, Roll, Yaw eksenlerini ENU'ya eşleştir.
            char aP = 'X', aR = 'Y', aY = 'Z';
            double sP = 1.0, sR = 1.0, sY = 1.0;

            switch (hedefSistem)
            {
                case Kordinat_Sistemi_t.BODY_NED:
                case Kordinat_Sistemi_t.DUNYA_NED:
                    aP = 'Y'; sP = 1.0; aR = 'X'; sR = 1.0; aY = 'Z'; sY = -1.0; break;
                case Kordinat_Sistemi_t.BODY_WND:
                case Kordinat_Sistemi_t.DUNYA_WND:
                    aP = 'X'; sP = -1.0; aR = 'Y'; sR = 1.0; aY = 'Z'; sY = -1.0; break;
                case Kordinat_Sistemi_t.BODY_ENU:
                case Kordinat_Sistemi_t.DUNYA_ENU:
                default:
                    aP = 'X'; sP = 1.0; aR = 'Y'; sR = 1.0; aY = 'Z'; sY = 1.0; break;
            }

            // 3. Dönüş sırasına göre 3'lü dizilimi (signature) bul.
            char[] seq = new char[3];
            switch (donusSirasi)
            {
                case Donus_Sirasi_t.PRY: seq = new char[] { aP, aR, aY }; break;
                case Donus_Sirasi_t.PYR: seq = new char[] { aP, aY, aR }; break;
                case Donus_Sirasi_t.RPY: seq = new char[] { aR, aP, aY }; break;
                case Donus_Sirasi_t.RYP: seq = new char[] { aR, aY, aP }; break;
                case Donus_Sirasi_t.YPR: seq = new char[] { aY, aP, aR }; break;
                case Donus_Sirasi_t.YRP: seq = new char[] { aY, aR, aP }; break;
            }
            string sig = new string(seq);

            // 4. Kuaterniyondan 3x3 Rotasyon Matrisini oluştur
            double[] R = ToMat(qLocal);
            double t1 = 0, t2 = 0, t3 = 0;

            // 5. Uygun ters trigonometri çözücüsünü çağır
            if (sig == "XYZ") XYZ(R, out t1, out t2, out t3);
            else if (sig == "XZY") XZY(R, out t1, out t2, out t3);
            else if (sig == "YXZ") YXZ(R, out t1, out t2, out t3);
            else if (sig == "YZX") YZX(R, out t1, out t2, out t3);
            else if (sig == "ZXY") ZXY(R, out t1, out t2, out t3);
            else if (sig == "ZYX") ZYX(R, out t1, out t2, out t3);

            // 6. Çıkan t1, t2, t3 açılarını tekrar Pitch, Roll, Yaw'a yerleştir.
            double pitch = 0, roll = 0, yaw = 0;

            if (donusSirasi == Donus_Sirasi_t.PRY || donusSirasi == Donus_Sirasi_t.PYR) pitch = t1 * sP;
            else if (donusSirasi == Donus_Sirasi_t.RPY || donusSirasi == Donus_Sirasi_t.RYP) roll = t1 * sR;
            else if (donusSirasi == Donus_Sirasi_t.YPR || donusSirasi == Donus_Sirasi_t.YRP) yaw = t1 * sY;

            if (donusSirasi == Donus_Sirasi_t.RPY || donusSirasi == Donus_Sirasi_t.YPR) pitch = t2 * sP;
            else if (donusSirasi == Donus_Sirasi_t.PRY || donusSirasi == Donus_Sirasi_t.YRP) roll = t2 * sR;
            else if (donusSirasi == Donus_Sirasi_t.PYR || donusSirasi == Donus_Sirasi_t.RYP) yaw = t2 * sY;

            if (donusSirasi == Donus_Sirasi_t.RYP || donusSirasi == Donus_Sirasi_t.YRP) pitch = t3 * sP;
            else if (donusSirasi == Donus_Sirasi_t.PYR || donusSirasi == Donus_Sirasi_t.YPR) roll = t3 * sR;
            else if (donusSirasi == Donus_Sirasi_t.PRY || donusSirasi == Donus_Sirasi_t.RPY) yaw = t3 * sY;

            // Radyandan dereceye çevir
            pitch *= (180.0 / Math.PI);
            roll *= (180.0 / Math.PI);
            yaw *= (180.0 / Math.PI);

            return new EulerYonelim_t(pitch, roll, yaw, sifirYonelimi, donusSirasi, hedefSistem);
        }
    }


}




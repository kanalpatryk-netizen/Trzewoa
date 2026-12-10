// Kopanie ziemi (KopanieZiemi): animacje grabarza przy przodku. Grabarz najpierw szykuje sobie narzędzia (stawia
// pochodnię w ziemię, podnosi kosz z ziemi i zarzuca go na plecy, bierze kilof), potem osadza pochodnię w uchwycie na ścianie
// („wiesza”; zdejmuje ją ta sama animacja od końca). Póki pochodnia tkwi na ścianie, nie ma jej przy postaci: wszystkie
// ruchy przy pracy mają warianty „-kosz” — kosz na plecach, bez pochodni. Urobek nabiera łopatą i przerzuca przez
// ramię do kosza („laduje”), a nad dołem zdejmuje kosz z pleców i wysypuje go przed siebie („wysypuje”).
using System;

namespace Trzewia.Rysunek.Ludzie
{
    public static partial class Animacje
    {
        /// <summary>Wariant ruchu „-kosz”: kosz na plecach, pochodnia tkwi na ścianie; w drodze bliższa dłoń na rzemieniu kosza.</summary>
        static void ZKoszem(ref KlatkaPostaci k, string n)
        {
            k.r.lampa = 0;
            k.r.kosz = 1;
            if (n == "stoi" || n == "idzie" || n == "biegnie" || n == "schody-gora" || n == "schody-dol")
            {
                // bliższa dłoń na rzemieniu przy barku, dalsza zwisa luźno — kilof został przy przodku
                k.p.ramieP = -0.32; k.p.lokiecP = 2.35; k.p.dlonP = 0.3;
                k.p.tulow += 0.07;
                Siegnij(ref k.p, false, 0.02 + 0.03 * Math.Sin(k.p.udoL), 0.29);
                k.r.wP = Narzedzie.Brak;
            }
            else if (n == "kuca-stoi" || n == "kuca-idzie")
            {
                // dalsza dłoń bez pochodni — wsparta nisko przed sobą
                Siegnij(ref k.p, false, 0.2, 0.2);
            }
        }

        /// <summary>
        /// Szykuje narzędzia (postęp 0…1): pochodnia wbita w ziemię za nim, schyla się po kosz, podnosi go oburącz,
        /// zarzuca na plecy, sięga po kilof i prostuje się z nim na ramieniu.
        /// </summary>
        static KlatkaPostaci Przygotowuje(Stroj s, double u)
        {
            var baza = Baza(s);
            baza.udoL = 0.06; baza.kolanoL = 0.06; baza.udoP = -0.04; baza.kolanoP = 0.03;
            // stoi (przed)
            var stoi = baza;
            RekiWDrodze(ref stoi, s, 0, 0);
            // schylony nad koszem: kolana ugięte, oburącz przy ziemi przed sobą
            var schyl = baza;
            schyl.biodroY = 0.36; schyl.udoL = 1.05; schyl.kolanoL = 1.75; schyl.stopaL = 0.1;
            schyl.udoP = 0.85; schyl.kolanoP = 1.6; schyl.stopaP = 0.1;
            schyl.tulow = 0.62; schyl.glowa = 0.2;
            var przyZiemi = schyl;
            SiegnijDo(ref przyZiemi, true, (0.24, 0.27)); SiegnijDo(ref przyZiemi, false, (0.16, 0.28));
            przyZiemi.dlonP = 0.6; przyZiemi.dlonL = 0.6;
            // kosz przy piersi
            var piers = baza;
            piers.tulow = 0.02; piers.glowa = 0.05;
            Siegnij(ref piers, true, 0.17, 0.12); Siegnij(ref piers, false, 0.13, 0.13);
            piers.dlonP = 1.2; piers.dlonL = 1.2;
            // zarzuca na plecy: dłonie nad barkiem, w tył
            var plecy = baza;
            plecy.tulow = 0.18; plecy.glowa = 0.12;
            Siegnij(ref plecy, true, -0.02, -0.12); Siegnij(ref plecy, false, -0.06, -0.1);
            // po kilof: znów schylony, bliższa dłoń przy ziemi
            var poKilof = schyl;
            SiegnijDo(ref poKilof, true, (0.26, 0.27));
            Siegnij(ref poKilof, false, 0.04, 0.28);
            var koniec = baza;
            RekiWDrodze(ref koniec, s, 0, 0);

            Poza p; var r = new Rekwizyty { lampa = 2, lampaX = -0.3 };
            if (u < 0.2) { p = Poza.Miesz(stoi, przyZiemi, Gl(u / 0.2)); r.wP = Narzedzie.Kilof; }
            else if (u < 0.3) { p = przyZiemi; r.kosz = 2; }
            else if (u < 0.5) { p = Poza.Miesz(przyZiemi, piers, Gl((u - 0.3) / 0.2)); r.kosz = 2; }
            else if (u < 0.66) { p = Poza.Miesz(piers, plecy, Gl((u - 0.5) / 0.16)); r.kosz = u < 0.6 ? 2 : 1; }
            else if (u < 0.82) { p = Poza.Miesz(plecy, poKilof, Gl((u - 0.66) / 0.16)); r.kosz = 1; }
            else
            {
                p = Poza.Miesz(poKilof, koniec, Gl((u - 0.82) / 0.18)); r.kosz = 1; r.wP = Narzedzie.Kilof;
                Trzyma(ref p, true, Lerp(1.4, Math.PI + 0.62, Gl((u - 0.82) / 0.18)));
            }
            if (u < 0.2) Trzyma(ref p, true, Math.PI + 0.62);
            if (r.kosz == 2)
            {
                // kosz w dłoniach: przy ziemi stoi prosto, przy piersi lekko przechylony do siebie
                r.koszKat = u < 0.3 ? 0 : -0.15;
            }
            return new KlatkaPostaci(p, r);
        }

        /// <summary>
        /// Osadza pochodnię w uchwycie na ścianie przed sobą (postęp 0…1): schyla się po nią (stoi na ziemi), unosi w dalszej
        /// dłoni i sięga wysoko przed siebie, do uchwytu nad głową. Zdejmowanie — ta sama animacja od końca.
        /// </summary>
        static KlatkaPostaci Wiesza(Stroj s, double u)
        {
            var baza = Baza(s);
            baza.udoL = 0.14; baza.kolanoL = 0.08; baza.udoP = -0.08; baza.kolanoP = 0.04;
            var schyl = baza;
            schyl.biodroY = 0.4; schyl.udoL = 0.95; schyl.kolanoL = 1.5; schyl.stopaL = 0.1;
            schyl.udoP = 0.65; schyl.kolanoP = 1.3; schyl.stopaP = 0.1;
            schyl.tulow = 0.5; schyl.glowa = 0.18;
            SiegnijDo(ref schyl, false, (-0.08, 0.3));
            Siegnij(ref schyl, true, 0.12, 0.2);
            var unosi = baza;
            unosi.tulow = 0.0; unosi.glowa = -0.15;
            Siegnij(ref unosi, false, 0.14, 0.02);
            Siegnij(ref unosi, true, 0.08, 0.2);
            var hak = baza;
            hak.tulow = -0.1; hak.glowa = -0.4;
            Siegnij(ref hak, false, 0.2, -0.22);
            Siegnij(ref hak, true, 0.1, 0.18);
            hak.udoL = 0.2; hak.kolanoL = 0.02;
            Poza p;
            var r = new Rekwizyty { kosz = 1, lampa = 1 };
            if (u < 0.22) { p = Poza.Miesz(baza, schyl, Gl(u / 0.22)); if (u < 0.16) { r.lampa = 2; r.lampaX = -0.1; } }
            else if (u < 0.55) p = Poza.Miesz(schyl, unosi, Gl((u - 0.22) / 0.33));
            else if (u < 0.85) p = Poza.Miesz(unosi, hak, Gl((u - 0.55) / 0.3));
            else p = hak;
            return new KlatkaPostaci(p, r);
        }

        /// <summary>
        /// Ładuje urobek łopatą (pętla): wbija łopatę w kupkę przed sobą, nabiera, unosi i przerzuca przez ramię do kosza
        /// na plecach, wraca. Kosz na plecach, pochodnia na ścianie.
        /// </summary>
        static KlatkaPostaci Laduje(Stroj s, double u)
        {
            var baza = Baza(s);
            baza.udoL = 0.34; baza.kolanoL = 0.32; baza.udoP = -0.22; baza.kolanoP = 0.16;
            // (bliższa dłoń w układzie bioder x, y — ziemia ok. 0,45 niżej; kąt łopaty; tułów; głowa)
            var kl = new (double t, double hx, double hy, double kat, double tul, double gl)[]
            {
                (0.00, 0.2, 0.05, 0.76, 0.45, 0.15),     // łopata wbita w kupkę przed nim, przy ziemi
                (0.2, 0.16, 0.0, 1.05, 0.4, 0.1),        // nabiera — ostrze się unosi
                (0.42, 0.1, -0.22, 2.2, 0.12, -0.05),    // unosi przed piersią
                (0.58, 0.04, -0.32, 3.6, -0.12, -0.3),   // przez ramię — urobek leci do kosza na plecach
                (0.7, 0.03, -0.32, 3.8, -0.14, -0.3),
                (0.88, 0.16, -0.05, 1.2, 0.3, 0.05),     // w dół, z powrotem do kupki
                (1.00, 0.2, 0.05, 0.76, 0.45, 0.15),
            };
            int j = 0;
            while (j + 2 < kl.Length && u >= kl[j + 1].t) j++;
            var a = kl[j]; var b = kl[j + 1];
            var t = Gl((u - a.t) / (b.t - a.t));
            var p = baza;
            p.tulow = Lerp(a.tul, b.tul, t) + baza.tulow * 0.3;
            p.glowa = Lerp(a.gl, b.gl, t);
            var przysiad = Math.Max(0, 1 - Math.Abs(u - 0.1) / 0.2);
            p.kolanoL += 0.25 * przysiad; p.kolanoP += 0.2 * przysiad;
            SiegnijDo(ref p, true, (Lerp(a.hx, b.hx, t), Lerp(a.hy, b.hy, t)));
            var kat = Lerp(a.kat, b.kat, t);
            Trzyma(ref p, true, kat);
            Oburacz(ref p, kat, 0.13);
            var r = new Rekwizyty { wP = Narzedzie.Lopata, kosz = 1 };
            return new KlatkaPostaci(p, r);
        }

        /// <summary>
        /// Wysypuje kosz do dołu (postęp 0…1): sięga za plecy, przenosi kosz przed siebie, przechyla go wylotem w dół
        /// i potrząsa, potem zarzuca pusty z powrotem na plecy.
        /// </summary>
        static KlatkaPostaci Wysypuje(Stroj s, double u)
        {
            var baza = Baza(s);
            baza.udoL = 0.3; baza.kolanoL = 0.2; baza.udoP = -0.16; baza.kolanoP = 0.1;
            var plecy = baza;
            plecy.tulow = 0.16; plecy.glowa = 0.1;
            Siegnij(ref plecy, true, -0.02, -0.12); Siegnij(ref plecy, false, -0.06, -0.1);
            var przod = baza;
            przod.tulow = 0.32; przod.glowa = 0.25;
            Siegnij(ref przod, true, 0.24, 0.1); Siegnij(ref przod, false, 0.2, 0.12);
            przod.dlonP = 1.0; przod.dlonL = 1.0;
            var wylot = przod;
            wylot.tulow = 0.45; wylot.glowa = 0.3;
            Siegnij(ref wylot, true, 0.26, 0.2); Siegnij(ref wylot, false, 0.18, 0.04);
            Poza p; var r = new Rekwizyty();
            if (u < 0.18) { p = Poza.Miesz(baza, plecy, Gl(u / 0.18)); r.kosz = 1; }
            else if (u < 0.36) { p = Poza.Miesz(plecy, przod, Gl((u - 0.18) / 0.18)); r.kosz = u < 0.24 ? 1 : 2; r.koszKat = 0.2; }
            else if (u < 0.5) { p = Poza.Miesz(przod, wylot, Gl((u - 0.36) / 0.14)); r.kosz = 2; r.koszKat = Lerp(0.2, 1.9, Gl((u - 0.36) / 0.14)); }
            else if (u < 0.7)
            {
                // potrząsa: wylot w dół, kosz drży
                p = wylot; r.kosz = 2;
                r.koszKat = 1.9 + 0.12 * Math.Sin((u - 0.5) * 60);
                p.tulow += 0.02 * Math.Sin((u - 0.5) * 60);
            }
            else if (u < 0.86) { p = Poza.Miesz(wylot, plecy, Gl((u - 0.7) / 0.16)); r.kosz = u < 0.8 ? 2 : 1; r.koszKat = Lerp(1.9, 0, Gl((u - 0.7) / 0.1)); r.koszPusty = true; }
            else { p = Poza.Miesz(plecy, baza, Gl((u - 0.86) / 0.14)); r.kosz = 1; r.koszPusty = true; }
            if (u >= 0.6) r.koszPusty = true;
            return new KlatkaPostaci(p, r);
        }
    }
}

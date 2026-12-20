// Łby Cerbera na linach (LbyNaLinach, prośba Patryka 20.12): dwaj najsilniejsi wiążą ścięte łby liną, wloką je na
// stos, dźwigają tobół, niosą go między sobą (albo sam — na plecach), spuszczają na linie do szybu i zrzucają do
// ostatniej krypty. Tobół i liny rysuje rysunek tarasu i krypty — tu tylko poza: dłonie tam, gdzie lina.
// Rycerz: miecz w pochwie, tarcza na plecach; grabarz: latarnia u pasa; mnich i rycerz: pochodnia za pasem.
using System;

namespace Trzewia.Rysunek.Ludzie
{
    public static partial class Animacje
    {
        /// <summary>Rekwizyty przy pracy obiema rękami: narzędzie schowane, światło u pasa.</summary>
        static Rekwizyty ObiemaRekami(Stroj s)
        {
            var r = default(Rekwizyty);
            if (s.rola == "robotnik") r.lampa = 3;
            if (s.rola == "rycerz") { r.pochwa = true; r.tarcza = false; }
            return r;
        }

        /// <summary>
        /// Wiąże łeb (pętla): klęczy na jednym kolanie nad łbem leżącym przed nim, dłonie owijają linę wokół łba
        /// (krążą w przeciwfazie), na końcu cyklu szarpie supeł do siebie.
        /// </summary>
        static KlatkaPostaci Wiaze(Stroj s, double u)
        {
            var p = Baza(s);
            p.udoL = 1.45; p.kolanoL = 1.5; p.stopaL = -0.4;
            p.udoP = 0.05; p.kolanoP = 1.62; p.stopaP = 0.5;
            var szarp = Math.Pow(Math.Max(0, Math.Sin(Math.PI * Clamp01((u - 0.78) / 0.22))), 2);
            p.tulow = 0.62 - 0.22 * szarp; p.glowa = 0.28 - 0.1 * szarp;
            var q = TAU * u * 2;
            // łeb na ziemi przed kolanem (układ bioder: ziemia ok. biodroY niżej — klęczy, więc biodra nisko)
            double lx = 0.36, ly = 0.14;
            var owij = 1 - szarp;
            SiegnijDo(ref p, true, (lx + owij * 0.07 * Math.Cos(q) - szarp * 0.12, ly + owij * 0.06 * Math.Sin(q) - szarp * 0.1));
            SiegnijDo(ref p, false, (lx - 0.02 + owij * 0.07 * Math.Cos(q + Math.PI) - szarp * 0.14, ly + 0.01 + owij * 0.06 * Math.Sin(q + Math.PI) - szarp * 0.08));
            p.dlonP = 0.9; p.dlonL = 0.9;
            p.usta = 0.35 * szarp;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>Wlecze łeb na linie (chód): pochylony naprzód, lina przez bliższy bark, obie dłonie zaciśnięte na niej przy piersi.</summary>
        static KlatkaPostaci Wlecze(Stroj s, double u)
        {
            var c = CHOD.Kopia();
            c.S = 0.6; c.pochyl = 0.34; c.biodro = 0.43; c.wymach = 0; c.glowa = -0.3; c.kolys = 0.03;
            var p = Chod(u, c, Baza(s), rece: false);
            var szarp = 0.5 + 0.5 * Math.Cos(TAU * u * 2);
            // lina biegnie z dłoni przez bark do tyłu, w dół do łba
            Siegnij(ref p, true, 0.1 + 0.02 * szarp, -0.02 + 0.02 * szarp);
            Siegnij(ref p, false, 0.13 + 0.02 * szarp, 0.05 + 0.02 * szarp);
            p.dlonP = 2.2; p.dlonL = 2.0;
            p.usta = 0.25 + 0.15 * szarp;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>
        /// Dźwiga tobół (postęp 0…1): przysiad, dłonie na linie tobołu przy ziemi przed nim, prostuje się z wysiłkiem
        /// i trzyma tobół oburącz przed sobą na wysokości pasa (tak, jak go potem niesie i zrzuca).
        /// </summary>
        static KlatkaPostaci Dzwiga(Stroj s, double u)
        {
            var dol = Baza(s);
            dol.biodroY = 0.3; dol.tulow = 0.7; dol.glowa = -0.2;
            Stan(ref dol, false, 0.1, -Postac.KOSTKA, 0); Stan(ref dol, true, -0.06, -Postac.KOSTKA, 0);
            SiegnijDo(ref dol, true, (0.3, 0.27)); SiegnijDo(ref dol, false, (0.27, 0.28));
            dol.dlonP = 1.0; dol.dlonL = 1.0;
            var gora = TrzymaTobol(s);
            // wysiłek: najpierw prostuje nogi, plecy zostają (0…0,55), potem plecy (0,55…1)
            var pol = dol;
            pol.biodroY = 0.4; pol.tulow = 0.5; pol.glowa = -0.1;
            Stan(ref pol, false, 0.1, -Postac.KOSTKA, 0); Stan(ref pol, true, -0.06, -Postac.KOSTKA, 0);
            SiegnijDo(ref pol, true, (0.3, 0.18)); SiegnijDo(ref pol, false, (0.27, 0.19));
            var p = Klucze(u, (0, dol, 0), (0.15, dol, 0), (0.55, pol, 2), (1.0, gora.p, 0));
            p.usta = 0.45 * Math.Sin(Math.PI * Clamp01(u));
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>Stoi z tobołem trzymanym oburącz przed sobą na wysokości pasa, lekko odchylony.</summary>
        static KlatkaPostaci TrzymaTobol(Stroj s)
        {
            var p = Baza(s);
            p.udoL = 0.12; p.kolanoL = 0.12; p.udoP = -0.08; p.kolanoP = 0.08;
            p.tulow = -0.08; p.glowa = 0.12;
            SiegnijDo(ref p, true, (0.2, -0.02)); SiegnijDo(ref p, false, (0.18, -0.01));
            p.dlonP = 1.2; p.dlonL = 1.2;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>
        /// Niesie tobół (chód). „przod” — idzie pierwszy: lina przez bark, dłonie przy piersi, pochylony; „tyl” — idzie
        /// za tobołem: lina w obu dłoniach przed sobą, odchylony, krótszy krok; „sam” — tobół na plecach, dłonie na
        /// linach przy barkach.
        /// </summary>
        static KlatkaPostaci Tobol(Stroj s, double u, string jak)
        {
            var c = CHOD.Kopia();
            c.wymach = 0; c.S = 0.62;
            switch (jak)
            {
                case "przod": c.pochyl = 0.24; c.glowa = -0.18; break;
                case "tyl": c.pochyl = -0.02; c.biodro = 0.44; break;
                default: c.pochyl = 0.28; c.glowa = -0.22; c.biodro = 0.44; break;
            }
            var p = Chod(u, c, Baza(s), rece: false);
            var hus = 0.012 * Math.Cos(TAU * u * 2);
            switch (jak)
            {
                case "przod":
                    Siegnij(ref p, true, 0.08, -0.03 + hus); Siegnij(ref p, false, 0.11, 0.03 + hus);
                    p.dlonP = 2.2; p.dlonL = 2.0;
                    break;
                case "tyl":
                    Siegnij(ref p, true, 0.22, 0.13 + hus); Siegnij(ref p, false, 0.2, 0.15 + hus);
                    p.dlonP = 1.3; p.dlonL = 1.3;
                    break;
                default:
                    // liny przez oba barki — dłonie zaciśnięte przy obojczykach
                    p.ramieP = -0.32; p.lokiecP = 2.35; p.dlonP = 0.3;
                    p.ramieL = -0.28; p.lokiecL = 2.3; p.dlonL = 0.3;
                    break;
            }
            p.usta = 0.15;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>
        /// Spuszcza tobół na linie w szyb (pętla): stoi nad krawędzią odchylony w tył, lina biegnie od dłoni naprzód
        /// i w dół; dłonie na zmianę przekładają się po linie (jedna trzyma, druga przesuwa się naprzód).
        /// </summary>
        static KlatkaPostaci Spuszcza(Stroj s, double u)
        {
            var p = Baza(s);
            p.tulow = -0.2; p.glowa = 0.42;
            p.biodroX = -0.06;
            p.udoP = 0.5; p.kolanoP = 0.2; p.stopaP = -0.1;
            p.udoL = -0.24; p.kolanoL = 0.42; p.stopaL = 0.06;
            const double kat = -1.0;   // lina naprzód i w dół (radiany pod poziomem)
            double kx = Math.Cos(kat), ky = -Math.Sin(kat);
            // każda dłoń: wysuwa się po linie (0,1 → 0,3 od barku), potem trzyma i jedzie z liną do siebie
            double D(double f) { f -= Math.Floor(f); return f < 0.35 ? Lerp(0.3, 0.12, Gl(f / 0.35)) : Lerp(0.12, 0.3, Gl((f - 0.35) / 0.65)); }
            var dP = D(u); var dL = D(u + 0.5);
            Siegnij(ref p, true, kx * dP, ky * dP - 0.02);
            Siegnij(ref p, false, kx * dL, ky * dL);
            p.dlonP = 1.4; p.dlonL = 1.4;
            p.usta = 0.25;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }

        /// <summary>
        /// Upuszcza tobół do otworu przed sobą (postęp 0…1, jak LbyNaLinach.animacja): 0–0,12 podnosi go z pasa,
        /// 0,12–0,62 dwa wymachy (w tył między nogi, naprzód nad otwór), 0,7 — puszcza w najwyższym punkcie, dłonie
        /// otwarte; potem pochyla się i patrzy w dół, ręce opadają.
        /// </summary>
        static KlatkaPostaci Upuszcza(Stroj s, double u)
        {
            var trzyma = TrzymaTobol(s).p;
            var tyl = trzyma;
            tyl.tulow = 0.34; tyl.glowa = -0.05; tyl.biodroY = 0.42;
            tyl.udoL = 0.4; tyl.kolanoL = 0.5; tyl.udoP = -0.1; tyl.kolanoP = 0.4;
            Stan(ref tyl, false, 0.12, -Postac.KOSTKA, 0); Stan(ref tyl, true, -0.08, -Postac.KOSTKA, 0);
            SiegnijDo(ref tyl, true, (0.04, 0.22)); SiegnijDo(ref tyl, false, (0.02, 0.23));
            var przod = trzyma;
            przod.tulow = -0.12; przod.glowa = 0.05;
            SiegnijDo(ref przod, true, (0.3, -0.26)); SiegnijDo(ref przod, false, (0.28, -0.25));
            var wyzej = przod;
            wyzej.tulow = -0.16;
            SiegnijDo(ref wyzej, true, (0.32, -0.36)); SiegnijDo(ref wyzej, false, (0.3, -0.35));
            wyzej.dlonP = 2.6; wyzej.dlonL = 2.6;    // dłonie otwarte, wierzchem w górę
            var patrzy = trzyma;
            patrzy.tulow = 0.4; patrzy.glowa = 0.5;
            patrzy.udoL = 0.15; patrzy.kolanoL = 0.2;
            SiegnijDo(ref patrzy, true, (0.2, 0.12)); SiegnijDo(ref patrzy, false, (0.17, 0.14));
            patrzy.dlonP = 1.6; patrzy.dlonL = 1.6;
            var p = Klucze(u,
                (0.0, trzyma, 0),
                (0.12, przod, 0),
                (0.25, tyl, 0),
                (0.4, przod, 0),
                (0.55, tyl, 0),
                (0.7, wyzej, 2),
                (0.8, wyzej, 0),
                (1.0, patrzy, 0));
            var wysilek = u < 0.7 ? 0.35 : 0.6 * Math.Max(0, 1 - (u - 0.7) / 0.15);
            p.usta = wysilek;
            return new KlatkaPostaci(p, ObiemaRekami(s));
        }
    }
}

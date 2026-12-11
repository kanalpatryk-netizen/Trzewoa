// Demon (boss z Wielkiego Pomnika) — duszki zamiast kukły z alpha-1/src/render/demon-boss.ts. Pamięć rysunku bossa
// (wygładzona prędkość, faza kroku i oddechu, postawa do walki, chwila trafienia) jest przeniesiona z demon-boss.ts
// (pamiecBossa, aktualizuj); z niej i ze stanu gry wynika, którą animację i klatkę pokazać — w tej kolejności, w jakiej
// klatkaBossa nakładała ruchy: ruch walki z symulacji > rozkaz dla dłoni > trafienie > bicie w pierś za ścianą gruzu >
// modlitwa wiernych > lot > chód > postawa do walki > spoczynek. Klatki: narzedzia/duszki/demon.ts.
// Czego klatki nie mają (świadome uproszczenia): pęknięć i garbienia się rannego demona, drżenia w szale, płynnego
// mieszania stanów (kukła mieszała je wagami), ręki sięgającej dokładnie do celu na innej wysokości.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using static Trzewia.Nastawy.NastawyBoss;
using static Trzewia.Nastawy.NastawyDlon;
using static Trzewia.Nastawy.NastawyPomnik;
using JS = Trzewia.Js.Js;

namespace Trzewia.Rysunek.Duszki
{
    public static class DuszkiDemona
    {

        /// <summary>Wysokość żywego demona — ta sama co bossa na mapie (render/pomnik.ts: wysokoscDemona).</summary>
        public static double wysokoscDemona(double z) =>
            Math.Max(16, Races.RACES[Race.TROLL].size * z * 1.9 * Rdzen.SettingsStore.ustawienia.wielkoscSylwetek) * Boss.aktywnyBoss().rozmiar * 0.6;
    }
}

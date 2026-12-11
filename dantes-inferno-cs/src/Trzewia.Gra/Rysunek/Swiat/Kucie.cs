// Port: alpha-1/src/render/kucie.ts — Alpha, etap 3: skała pęka pod kilofem. Kafel napoczęty (world.kucie, 0..1) dostaje
// rysy, które rosną od krawędzi ku środkowi razem z postępem; pod koniec odpryskują z niego okruchy, a tuż przed
// pęknięciem kafel drży. Wzór rys jest stały dla kafla — nie skacze z klatki na klatkę.
using System;
using System.Collections.Generic;
using Trzewia.Plotna;
using Trzewia.Symulacja;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class Kucie
    {

        public static void rysujKucie(IPlotno ctx, Sim sim, Camera cam, double teraz)
        {
            var w = sim.world;
            if (w.kucie.size == 0) return;
            var z = cam.zoom;
            var stare = new List<double>();
            ctx.save();
            ctx.lineCap = "round";
            ctx.lineJoin = "round";
            var pkt = new List<double>();
            foreach (var kv in w.kucie)
            {
                double i = kv.Key, f = kv.Value;
                // kafel zmienił się bokiem (osypał, otwarty rytuałem) — wpis już nic nie znaczy
                if (Tiles.PASSABLE.d[w.tile.d[(int)i]] == 1) { stare.Add(i); continue; }
                // nowe kopanie: kafel traci bryły na rycinie (Odlamki) — rysy nakładane na wierzch tylko w starym
                continue;
            }
            ctx.restore();
            foreach (var i in stare) w.kucie.delete(i);
        }
    }
}

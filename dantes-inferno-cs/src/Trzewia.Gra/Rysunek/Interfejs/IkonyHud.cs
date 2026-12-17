// Port: alpha-1/src/render/ikony-hud.ts — ikony interfejsu Alpha 1 rysowane kreską (placeholdery do podmiany przez
// grafika): pomieszczenia w menu „Budowa”, płyta „Budowa” i „odwołaj rozkaz”, możliwości w oknie postaci.
// Jasna kreska jak na rycinie, ogień i światło przez „lighter”. Nazwy zmiennych jednoliterowe jak w źródle.
using System;
using Trzewia.Plotna;
using JsM = Trzewia.Js.JsMath;

namespace Trzewia.Rysunek
{
    public static class IkonyHud
    {
        /// <summary>Jasna kreska (kość) i ogień.</summary>
        static Styl jasny(double a) => Barwa.Rgba(222, 206, 172, a);
        static Styl ognisty(double a) => Barwa.Rgba(255, 170, 80, a);
        const double PI = Math.PI;

        /// <summary>Kreskowanie wnętrza ścieżki: równoległe kreski co `B` pod kątem `C` — cień jak na rycinie.</summary>
        static void kreskuj(IPlotno ctx, Path2D M, double g, double B, double C = 0.8, double o = 0.4)
        {
            ctx.save(); ctx.clip(M); ctx.strokeStyle = jasny(o); ctx.lineWidth = Math.Max(0.6, g * 0.012);
            double E = g * 1.6, Q = JsM.Cos(C), I = JsM.Sin(C);
            ctx.beginPath();
            for (var Y = -E; Y <= E; Y += B) { ctx.moveTo(-I * Y - Q * E, Q * Y - I * E); ctx.lineTo(-I * Y + Q * E, Q * Y + I * E); }
            ctx.stroke(); ctx.restore();
        }

        /// <summary>Płomyk świecy z poświatą (drga, gdy wolno ruszać).</summary>
        static void plomyk(IPlotno ctx, double M, double g, double B, double C, double o = 1)
        {
            var E = Nastroj.wolnoRuszac() ? 0.85 + 0.15 * JsM.Sin(C * 0.011 + M) : 1;
            ctx.save(); ctx.globalCompositeOperation = "lighter";
            var Q = ctx.createRadialGradient(M, g, 0, M, g, B * 1.6 * E);
            Q.addColorStop(0, ognisty(0.45 * o)); Q.addColorStop(1, ognisty(0)); ctx.fillStyle = Q; ctx.fillRect(M - B * 1.6, g - B * 1.6, B * 3.2, B * 3.2);
            ctx.fillStyle = Barwa.Rgba(255, 214, 140, 0.9 * o); ctx.beginPath(); ctx.moveTo(M, g - B * 0.5 * E);
            ctx.quadraticCurveTo(M + B * 0.18, g, M, g + B * 0.15); ctx.quadraticCurveTo(M - B * 0.18, g, M, g - B * 0.5 * E); ctx.fill(); ctx.restore();
        }

        /// <summary>Ikona pomieszczenia (sypialnia, warsztat, kuźnia, korytarz, szyb, lina) w polu `C` × `C` o środku (g, B).</summary>
        public static void ikonaPomieszczenia(IPlotno ctx, string M, double g, double B, double C, double o, double E = 0.8)
        {
            ctx.save(); ctx.translate(g, B); ctx.lineJoin = "round"; ctx.lineCap = "round";
            var Q = Math.Max(1, C * 0.022);
            void I(Path2D i, double w = 0.9) { ctx.strokeStyle = jasny(w * E); ctx.lineWidth = Q; ctx.stroke(i); }
            var Y = Math.Max(2.2, C * 0.045);
            switch (M)
            {
                case "sypialnia":
                {
                    var i = new Path2D();
                    i.moveTo(-C * 0.42, C * 0.3); i.lineTo(-C * 0.42, -C * 0.1); i.quadraticCurveTo(-C * 0.42, -C * 0.36, -C * 0.12, -C * 0.36); i.lineTo(C * 0.42, -C * 0.36); i.lineTo(C * 0.42, C * 0.3); I(i, 0.45);
                    var w = new Path2D();
                    w.rect(-C * 0.36, C * 0.06, C * 0.72, C * 0.1); I(w); kreskuj(ctx, w, C, Y * 0.7, 0, 0.35 * E);
                    var G = new Path2D();
                    G.moveTo(-C * 0.12, C * 0.06); G.quadraticCurveTo(C * 0.1, -C * 0.06, C * 0.36, -C * 0); G.lineTo(C * 0.36, C * 0.06); G.closePath(); I(G); kreskuj(ctx, G, C, Y, 0.9, 0.5 * E);
                    var h = new Path2D();
                    h.ellipse(-C * 0.22, -C * 0, C * 0.07, C * 0.055, 0, 0, PI * 2); I(h);
                    var a = new Path2D();
                    a.moveTo(-C * 0.33, C * 0.16); a.lineTo(-C * 0.33, C * 0.26); a.moveTo(C * 0.33, C * 0.16); a.lineTo(C * 0.33, C * 0.26); I(a, 0.7);
                    var k = new Path2D();
                    k.rect(C * 0.24, -C * 0.24, C * 0.04, C * 0.1); I(k, 0.8); plomyk(ctx, C * 0.26, -C * 0.27, C * 0.09, o, E);
                    break;
                }
                case "warsztat":
                {
                    var i = new Path2D();
                    i.rect(-C * 0.4, C * 0.02, C * 0.8, C * 0.07); I(i); kreskuj(ctx, i, C, Y * 0.6, 0, 0.4 * E);
                    var w = new Path2D();
                    w.moveTo(-C * 0.32, C * 0.09); w.lineTo(-C * 0.34, C * 0.3); w.moveTo(C * 0.32, C * 0.09); w.lineTo(C * 0.34, C * 0.3); w.moveTo(-C * 0.33, C * 0.2); w.lineTo(C * 0.33, C * 0.2); I(w, 0.7);
                    var G = new Path2D();
                    G.rect(-C * 0.025, -C * 0.36, C * 0.05, C * 0.36); G.rect(-C * 0.11, -C * 0.27, C * 0.22, C * 0.045); ctx.save(); ctx.globalCompositeOperation = "lighter";
                    var h = ctx.createRadialGradient(0, -C * 0.2, 0, 0, -C * 0.2, C * 0.3);
                    h.addColorStop(0, Barwa.Rgba(230, 180, 90, 0.3 * E)); h.addColorStop(1, "rgba(230,180,90,0)"); ctx.fillStyle = h; ctx.fillRect(-C * 0.3, -C * 0.5, C * 0.6, C * 0.6); ctx.restore();
                    ctx.strokeStyle = Barwa.Rgba(236, 196, 120, 0.95 * E); ctx.lineWidth = Q; ctx.stroke(G);
                    var a = new Path2D();
                    a.moveTo(-C * 0.32, -C * 0); a.lineTo(-C * 0.16, -C * 0.07); a.moveTo(-C * 0.18, -C * 0.06); a.lineTo(-C * 0.13, -C * 0.08); a.moveTo(C * 0.16, -C * 0); a.lineTo(C * 0.3, -C * 0.1); a.rect(C * 0.27, -C * 0.15, C * 0.08, C * 0.05); I(a, 0.8);
                    break;
                }
                case "kuznia":
                {
                    var i = new Path2D();
                    i.moveTo(-C * 0.4, -C * 0.06); i.lineTo(C * 0.26, -C * 0.06); i.quadraticCurveTo(C * 0.42, -C * 0.04, C * 0.4, C * 0.04); i.lineTo(C * 0.1, C * 0.06); i.lineTo(C * 0.08, C * 0.16); i.lineTo(C * 0.2, C * 0.3); i.lineTo(-C * 0.24, C * 0.3); i.lineTo(-C * 0.12, C * 0.16); i.lineTo(-C * 0.14, C * 0.06); i.quadraticCurveTo(-C * 0.34, C * 0.04, -C * 0.4, -C * 0.06); i.closePath(); I(i); kreskuj(ctx, i, C, Y, 0.75, 0.45 * E);
                    var w = new Path2D();
                    w.moveTo(C * 0.02, -C * 0.12); w.lineTo(-C * 0.2, -C * 0.38); w.rect(-C * 0.3, -C * 0.44, C * 0.16, C * 0.08); I(w, 0.85);
                    ctx.save(); ctx.globalCompositeOperation = "lighter"; ctx.strokeStyle = ognisty(0.85 * E); ctx.lineWidth = Q * 1.6; ctx.beginPath(); ctx.moveTo(-C * 0.18, -C * 0.09); ctx.lineTo(C * 0.12, -C * 0.09); ctx.stroke();
                    var G = Nastroj.wolnoRuszac() ? o * 3e-3 : 0;
                    for (int h = 0; h < 5; h++)
                    {
                        double a = (G + h * 0.37) % 1, k = -PI / 2 + (h - 2) * 0.5;
                        ctx.fillStyle = ognisty((1 - a) * E); ctx.beginPath(); ctx.arc(JsM.Cos(k) * C * (0.06 + a * 0.24), -C * 0.1 + JsM.Sin(k) * C * (0.06 + a * 0.24), Math.Max(0.7, C * 0.015), 0, PI * 2); ctx.fill();
                    }
                    ctx.restore();
                    break;
                }
                case "korytarz":
                {
                    for (int G = 3; G >= 0; G--)
                    {
                        double h = 1 - G * 0.2, a = 0.95 - G * 0.22; var k = new Path2D();
                        k.moveTo(-C * 0.4 * h, C * 0.3 * h); k.lineTo(-C * 0.4 * h, -C * 0.05 * h); k.quadraticCurveTo(-C * 0.4 * h, -C * 0.36 * h, 0, -C * 0.36 * h); k.quadraticCurveTo(C * 0.4 * h, -C * 0.36 * h, C * 0.4 * h, -C * 0.05 * h); k.lineTo(C * 0.4 * h, C * 0.3 * h); I(k, a);
                    }
                    var i = new Path2D();
                    i.moveTo(-C * 0.4, C * 0.3); i.lineTo(-C * 0.16, C * 0.12); i.moveTo(C * 0.4, C * 0.3); i.lineTo(C * 0.16, C * 0.12); I(i, 0.5);
                    var w = ctx.createRadialGradient(0, C * 0.02, 0, 0, C * 0.02, C * 0.2);
                    w.addColorStop(0, "rgba(0,0,0,0.85)"); w.addColorStop(1, "rgba(0,0,0,0)"); ctx.fillStyle = w; ctx.fillRect(-C * 0.2, -C * 0.18, C * 0.4, C * 0.4);
                    break;
                }
                case "szyb":
                {
                    for (int h = 0; h < 6; h++)
                    {
                        var a = new Path2D(); double k = -C * 0.4 + h * C * 0.13, D = -C * 0.32 + h * C * 0.11;
                        a.moveTo(k, D); a.lineTo(k + C * 0.13, D); a.lineTo(k + C * 0.13, D + C * 0.11); I(a, 0.95 - h * 0.13);
                    }
                    var i = new Path2D();
                    i.moveTo(-C * 0.4, -C * 0.32); i.lineTo(-C * 0.4, C * 0.34); I(i, 0.6);
                    var w = new Path2D();
                    w.moveTo(-C * 0.4, -C * 0.32);
                    for (int h = 0; h < 6; h++) { w.lineTo(-C * 0.4 + (h + 1) * C * 0.13, -C * 0.32 + h * C * 0.11); w.lineTo(-C * 0.4 + (h + 1) * C * 0.13, -C * 0.32 + (h + 1) * C * 0.11); }
                    w.lineTo(-C * 0.4, C * 0.34); w.closePath(); kreskuj(ctx, w, C, Y, 0.8, 0.35 * E);
                    var G = ctx.createLinearGradient(0, -C * 0.1, 0, C * 0.4);
                    G.addColorStop(0, "rgba(0,0,0,0)"); G.addColorStop(1, "rgba(0,0,0,0.85)"); ctx.fillStyle = G; ctx.fillRect(-C * 0.45, -C * 0.1, C * 0.9, C * 0.5);
                    break;
                }
                case "dol":
                {
                    // dół na urobek (kopanie ziemi, C#): krawędź gruntu, w niej dół z urobkiem na dnie, przy krawędzi wał,
                    // a nad dołem przechylony kosz, z którego sypie się ziemia
                    var brzeg = new Path2D();
                    brzeg.moveTo(-C * 0.44, -C * 0.02); brzeg.lineTo(-C * 0.24, -C * 0.02); brzeg.lineTo(-C * 0.19, C * 0.3); brzeg.lineTo(C * 0.19, C * 0.3); brzeg.lineTo(C * 0.24, -C * 0.02); brzeg.lineTo(C * 0.44, -C * 0.02);
                    var grunt = new Path2D();
                    grunt.moveTo(-C * 0.44, -C * 0.02); grunt.lineTo(-C * 0.24, -C * 0.02); grunt.lineTo(-C * 0.19, C * 0.3); grunt.lineTo(C * 0.19, C * 0.3); grunt.lineTo(C * 0.24, -C * 0.02); grunt.lineTo(C * 0.44, -C * 0.02); grunt.lineTo(C * 0.44, C * 0.42); grunt.lineTo(-C * 0.44, C * 0.42); grunt.closePath();
                    kreskuj(ctx, grunt, C, Y, 0.8, 0.3 * E);
                    var cien = ctx.createLinearGradient(0, C * 0.2, 0, C * 0.44);
                    cien.addColorStop(0, "rgba(0,0,0,0)"); cien.addColorStop(1, "rgba(0,0,0,0.85)"); ctx.fillStyle = cien; ctx.fillRect(-C * 0.46, C * 0.2, C * 0.92, C * 0.26);
                    I(brzeg);
                    var urobek = new Path2D();
                    urobek.moveTo(-C * 0.205, C * 0.2); urobek.quadraticCurveTo(-C * 0.02, C * 0.04, C * 0.205, C * 0.2); urobek.lineTo(C * 0.19, C * 0.3); urobek.lineTo(-C * 0.19, C * 0.3); urobek.closePath();
                    I(urobek, 0.6); kreskuj(ctx, urobek, C, Y * 0.6, -0.6, 0.45 * E);
                    var wal = new Path2D();
                    wal.moveTo(-C * 0.44, -C * 0.02); wal.quadraticCurveTo(-C * 0.36, -C * 0.13, -C * 0.25, -C * 0.02); I(wal, 0.65);
                    ctx.save(); ctx.translate(C * 0.16, -C * 0.26); ctx.rotate(-2.2);
                    var kosz = new Path2D();
                    kosz.moveTo(-C * 0.1, -C * 0.08); kosz.lineTo(C * 0.1, -C * 0.08); kosz.lineTo(C * 0.07, C * 0.08); kosz.lineTo(-C * 0.07, C * 0.08); kosz.closePath();
                    I(kosz); kreskuj(ctx, kosz, C, Y * 0.8, 0, 0.4 * E); kreskuj(ctx, kosz, C, Y * 1.1, PI / 2, 0.3 * E);
                    ctx.restore();
                    var faza = Nastroj.wolnoRuszac() ? o * 1.2e-3 : 0.35;
                    ctx.fillStyle = jasny(0.75 * E);
                    for (int h = 0; h < 6; h++)
                    {
                        double a = (faza + h / 6.0) % 1;
                        ctx.beginPath(); ctx.arc(C * (0.085 - a * 0.04 + (h % 2 - 0.5) * 0.03), -C * 0.19 + a * C * 0.3, Math.Max(0.7, C * (0.018 - a * 0.006)), 0, PI * 2); ctx.fill();
                    }
                    break;
                }
                case "lina":
                {
                    var i = new Path2D();
                    i.moveTo(-C * 0.4, -C * 0.34); i.lineTo(C * 0.4, -C * 0.34); I(i, 0.7);
                    var w = new Path2D();
                    w.rect(-C * 0.4, -C * 0.44, C * 0.8, C * 0.1); kreskuj(ctx, w, C, Y * 0.8, 0.8, 0.4 * E);
                    var G = new Path2D();
                    G.moveTo(0, -C * 0.34); G.lineTo(0, -C * 0.26); G.arc(C * 0.04, -C * 0.26, C * 0.04, PI, 0, true); I(G);
                    var h = Nastroj.wolnoRuszac() ? JsM.Sin(o * 2e-3) * C * 0.03 : 0;
                    ctx.strokeStyle = jasny(0.9 * E); ctx.lineWidth = Q * 1.4; ctx.beginPath(); ctx.moveTo(C * 0.04, -C * 0.24); ctx.quadraticCurveTo(C * 0.04 + h, C * 0.05, C * 0.02 - h * 0.5, C * 0.36); ctx.stroke(); ctx.lineWidth = Math.Max(0.6, Q * 0.6);
                    for (int k = 0; k < 9; k++)
                    {
                        var D = -C * 0.2 + k * C * 0.06;
                        ctx.beginPath(); ctx.moveTo(C * 0.025, D); ctx.lineTo(C * 0.055, D + C * 0.02); ctx.stroke();
                    }
                    var a = ctx.createLinearGradient(0, C * 0.05, 0, C * 0.4);
                    a.addColorStop(0, "rgba(0,0,0,0)"); a.addColorStop(1, "rgba(0,0,0,0.9)"); ctx.fillStyle = a; ctx.fillRect(-C * 0.2, C * 0.05, C * 0.4, C * 0.38);
                    break;
                }
            }
            ctx.restore();
        }

        /// <summary>Ikona możliwości w oknie postaci (cud, modl, przerwij, oltarz, droga, naprawa, kociol, zaInnych, zbroja; warsztat, kuznia, sen — jak pomieszczenia).</summary>
        public static void ikonaMozliwosci(IPlotno ctx, string M, double g, double B, double C, double o, double E = 0.85)
        {
            if (M == "warsztat" || M == "kuznia" || M == "sen")
            {
                ikonaPomieszczenia(ctx, M == "sen" ? "sypialnia" : M, g, B, C, o, E);
                return;
            }
            ctx.save(); ctx.translate(g, B); ctx.lineJoin = "round"; ctx.lineCap = "round";
            var Q = Math.Max(1, C * 0.04);
            ctx.strokeStyle = jasny(0.9 * E); ctx.lineWidth = Q;
            switch (M)
            {
                case "cud":
                {
                    ctx.save(); ctx.globalCompositeOperation = "lighter";
                    var I = Nastroj.wolnoRuszac() ? 0.75 + 0.25 * JsM.Sin(o * 4e-3) : 0.9; var Y = ctx.createLinearGradient(-C * 0.16, 0, C * 0.16, 0);
                    Y.addColorStop(0, "rgba(255,230,170,0)"); Y.addColorStop(0.5, Barwa.Rgba(255, 236, 190, 0.55 * I * E)); Y.addColorStop(1, "rgba(255,230,170,0)"); ctx.fillStyle = Y; ctx.fillRect(-C * 0.16, -C * 0.46, C * 0.32, C * 0.82); ctx.restore();
                    ctx.beginPath(); ctx.arc(0, -C * 0.05, C * 0.06, 0, PI * 2); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(0, C * 0.01); ctx.lineTo(0, C * 0.24); ctx.lineTo(-C * 0.08, C * 0.38); ctx.moveTo(0, C * 0.24); ctx.lineTo(C * 0.08, C * 0.38); ctx.moveTo(0, C * 0.07); ctx.lineTo(-C * 0.13, -C * 0.12); ctx.moveTo(0, C * 0.07); ctx.lineTo(C * 0.13, -C * 0.12); ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(0, -C * 0.2, C * 0.1, C * 0.03, 0, 0, PI * 2); ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(0, C * 0.39, C * 0.3, C * 0.06, 0, 0, PI * 2); ctx.globalAlpha = 0.6; ctx.stroke();
                    break;
                }
                case "modl":
                case "przerwij":
                {
                    foreach (var I in new double[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(0, -C * 0.36); ctx.quadraticCurveTo(I * C * 0.18, -C * 0.2, I * C * 0.15, C * 0.1); ctx.lineTo(I * C * 0.22, C * 0.34); ctx.stroke(); }
                    ctx.beginPath(); ctx.moveTo(0, -C * 0.36); ctx.lineTo(0, C * 0.2); ctx.stroke();
                    if (M == "przerwij") { ctx.strokeStyle = Barwa.Rgba(200, 70, 50, 0.9 * E); ctx.beginPath(); ctx.moveTo(-C * 0.32, C * 0.32); ctx.lineTo(C * 0.32, -C * 0.32); ctx.stroke(); }
                    break;
                }
                case "oltarz":
                    ctx.strokeRect(-C * 0.26, C * 0.08, C * 0.52, C * 0.26); ctx.beginPath(); ctx.moveTo(0, C * 0.08); ctx.lineTo(0, -C * 0.38); ctx.moveTo(-C * 0.12, -C * 0.26); ctx.lineTo(C * 0.12, -C * 0.26); ctx.stroke();
                    plomyk(ctx, -C * 0.2, C * 0, C * 0.08, o, E); plomyk(ctx, C * 0.2, C * 0, C * 0.08, o, E);
                    break;
                case "droga":
                {
                    for (int I = 0; I < 4; I++)
                    {
                        double Y = -C * 0.36 + I * C * 0.16, i = -C * 0.28 + I * C * 0.14;
                        ctx.globalAlpha = 1 - I * 0.18; ctx.beginPath(); ctx.moveTo(Y, i); ctx.lineTo(Y + C * 0.16, i); ctx.lineTo(Y + C * 0.16, i + C * 0.14); ctx.stroke();
                    }
                    ctx.globalAlpha = 1; ctx.beginPath(); ctx.moveTo(C * 0.12, C * 0.32); ctx.lineTo(C * 0.32, -C * 0.1); ctx.stroke(); ctx.beginPath(); ctx.arc(C * 0.3, -C * 0.08, C * 0.18, PI * 0.8, PI * 1.95); ctx.stroke();
                    break;
                }
                case "naprawa":
                    ctx.beginPath(); ctx.moveTo(-C * 0.04, -C * 0.42); ctx.lineTo(-C * 0.03, -C * 0.08); ctx.moveTo(C * 0.04, C * 0.08); ctx.lineTo(C * 0.03, C * 0.42); ctx.stroke();
                    ctx.beginPath(); ctx.ellipse(0, 0, C * 0.14, C * 0.09, 0.6, 0, PI * 2); ctx.stroke();
                    ctx.strokeStyle = Barwa.Rgba(210, 80, 60, 0.85 * E); ctx.beginPath(); ctx.arc(0, 0, C * 0.3, 0.3, PI * 1.7); ctx.stroke();
                    break;
                case "kociol":
                {
                    // 6.11: kocioł na trójnogu, nad nim dwie smugi zaklęcia i krata bramy
                    ctx.beginPath(); ctx.moveTo(-C * 0.3, -C * 0.02); ctx.quadraticCurveTo(-C * 0.32, C * 0.3, 0, C * 0.3); ctx.quadraticCurveTo(C * 0.32, C * 0.3, C * 0.3, -C * 0.02); ctx.closePath(); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(-C * 0.34, -C * 0.02); ctx.lineTo(C * 0.34, -C * 0.02); ctx.moveTo(-C * 0.2, C * 0.26); ctx.lineTo(-C * 0.28, C * 0.42); ctx.moveTo(C * 0.2, C * 0.26); ctx.lineTo(C * 0.28, C * 0.42); ctx.stroke();
                    ctx.save(); ctx.strokeStyle = Barwa.Rgba(150, 220, 210, 0.85 * E);
                    var fal = Nastroj.wolnoRuszac() ? JsM.Sin(o * 3e-3) * C * 0.04 : 0;
                    foreach (var I in new double[] { -1, 1 }) { ctx.beginPath(); ctx.moveTo(I * C * 0.1, -C * 0.06); ctx.quadraticCurveTo(I * C * 0.22 + fal, -C * 0.24, I * C * 0.06, -C * 0.42); ctx.stroke(); }
                    ctx.restore();
                    break;
                }
                case "dzwignia":
                {
                    // etap 8: duża dźwignia na kamiennej skrzyni, lina od szczytu ramienia do ciągnącego (odchylony w tył)
                    ctx.strokeRect(-C * 0.36, C * 0.2, C * 0.3, C * 0.18);
                    var kat = Nastroj.wolnoRuszac() ? 0.25 + 0.1 * JsM.Sin(o * 3e-3) : 0.3;
                    double px = -C * 0.21, py = C * 0.2, tx = px + JsM.Sin(kat) * C * 0.6, ty = py - JsM.Cos(kat) * C * 0.6;
                    ctx.save(); ctx.lineWidth = Q * 2; ctx.beginPath(); ctx.moveTo(px, py); ctx.lineTo(tx, ty); ctx.stroke(); ctx.restore();
                    ctx.beginPath(); ctx.arc(tx, ty, C * 0.04, 0, PI * 2); ctx.stroke();
                    ctx.save(); ctx.globalAlpha = 0.8; ctx.beginPath(); ctx.moveTo(tx, ty); ctx.lineTo(C * 0.2, -C * 0.02); ctx.stroke(); ctx.restore();
                    // ciągnący: głowa, tułów odchylony w tył, ręce do liny, nogi w rozkroku
                    ctx.beginPath(); ctx.arc(C * 0.34, -C * 0.12, C * 0.06, 0, PI * 2); ctx.moveTo(C * 0.32, -C * 0.06); ctx.lineTo(C * 0.26, C * 0.16);
                    ctx.lineTo(C * 0.16, C * 0.38); ctx.moveTo(C * 0.26, C * 0.16); ctx.lineTo(C * 0.38, C * 0.38); ctx.moveTo(C * 0.3, 0); ctx.lineTo(C * 0.2, -C * 0.02); ctx.stroke();
                    break;
                }
                case "zaInnych":
                {
                    // 6.11: modlący się w środku, krąg światła wokół i dwie postaci, za które się modli
                    ctx.save(); ctx.globalAlpha = 0.6; ctx.beginPath(); ctx.ellipse(0, C * 0.36, C * 0.42, C * 0.09, 0, 0, PI * 2); ctx.stroke(); ctx.restore();
                    ctx.beginPath(); ctx.arc(0, -C * 0.26, C * 0.07, 0, PI * 2); ctx.moveTo(0, -C * 0.19); ctx.lineTo(0, C * 0.12); ctx.lineTo(-C * 0.08, C * 0.32); ctx.moveTo(0, C * 0.12); ctx.lineTo(C * 0.08, C * 0.32); ctx.moveTo(-C * 0.1, -C * 0.06); ctx.lineTo(0, -C * 0.14); ctx.lineTo(C * 0.1, -C * 0.06); ctx.stroke();
                    foreach (var I in new double[] { -1, 1 })
                    {
                        ctx.save(); ctx.globalAlpha = 0.75; ctx.beginPath(); ctx.arc(I * C * 0.34, -C * 0.02, C * 0.05, 0, PI * 2); ctx.moveTo(I * C * 0.34, C * 0.03); ctx.lineTo(I * C * 0.34, C * 0.26); ctx.stroke();
                        ctx.strokeStyle = Barwa.Rgba(255, 226, 150, 0.8 * E); ctx.beginPath(); ctx.moveTo(I * C * 0.06, -C * 0.2); ctx.quadraticCurveTo(I * C * 0.22, -C * 0.3, I * C * 0.32, -C * 0.1); ctx.stroke(); ctx.restore();
                    }
                    break;
                }
                case "zbroja":
                {
                    var I = new Path2D();
                    I.moveTo(-C * 0.26, C * 0.34); I.lineTo(-C * 0.26, -C * 0.1); I.quadraticCurveTo(0, -C * 0.46, C * 0.26, -C * 0.1); I.lineTo(C * 0.26, C * 0.34); I.closePath(); ctx.stroke(I); kreskuj(ctx, I, C, Math.Max(2, C * 0.06), 0.8, 0.35 * E);
                    ctx.fillStyle = "rgba(0,0,0,0.9)"; ctx.fillRect(-C * 0.2, -C * 0.04, C * 0.4, C * 0.06); ctx.beginPath(); ctx.moveTo(0, -C * 0.36); ctx.lineTo(0, C * 0.34); ctx.stroke();
                    break;
                }
                case "tobolek":
                case "upusc":
                case "wezWor":
                {
                    // (17.12) wór związany u góry; upuść — strzałka w dół, weź — w górę
                    var I = new Path2D();
                    I.moveTo(-C * 0.1, -C * 0.16); I.quadraticCurveTo(-C * 0.34, -C * 0.02, -C * 0.28, C * 0.22); I.quadraticCurveTo(-C * 0.22, C * 0.36, 0, C * 0.36);
                    I.quadraticCurveTo(C * 0.22, C * 0.36, C * 0.28, C * 0.22); I.quadraticCurveTo(C * 0.34, -C * 0.02, C * 0.1, -C * 0.16); I.closePath();
                    ctx.stroke(I); kreskuj(ctx, I, C, Math.Max(2, C * 0.06), 0.8, 0.3 * E);
                    ctx.beginPath(); ctx.moveTo(-C * 0.12, -C * 0.22); ctx.lineTo(C * 0.12, -C * 0.22); ctx.moveTo(-C * 0.08, -C * 0.22); ctx.lineTo(-C * 0.14, -C * 0.34); ctx.moveTo(C * 0.08, -C * 0.22); ctx.lineTo(C * 0.14, -C * 0.34); ctx.stroke();
                    if (M != "tobolek")
                    {
                        var d = M == "upusc" ? 1 : -1; double ax = C * 0.4, a0 = -C * 0.18 * d, a1 = C * 0.2 * d;
                        ctx.beginPath(); ctx.moveTo(ax, a0); ctx.lineTo(ax, a1); ctx.moveTo(ax - C * 0.07, a1 - C * 0.08 * d); ctx.lineTo(ax, a1); ctx.lineTo(ax + C * 0.07, a1 - C * 0.08 * d); ctx.stroke();
                    }
                    break;
                }
                case "taras":
                case "zejdz":
                {
                    // (17.12) lina w szybie i krawędź tarasu; strzałka w górę (na taras) albo w dół (do krypty)
                    ctx.beginPath(); ctx.moveTo(-C * 0.42, -C * 0.1); ctx.lineTo(-C * 0.06, -C * 0.1); ctx.lineTo(-C * 0.06, C * 0.4);
                    ctx.moveTo(C * 0.06, C * 0.4); ctx.lineTo(C * 0.06, -C * 0.1); ctx.lineTo(C * 0.42, -C * 0.1); ctx.stroke();
                    ctx.save(); ctx.setLineDash(Math.Max(1, C * 0.05), Math.Max(1, C * 0.04));
                    ctx.beginPath(); ctx.moveTo(0, -C * 0.42); ctx.lineTo(0, C * 0.4); ctx.stroke(); ctx.restore();
                    var d = M == "taras" ? -1 : 1; double ax = C * 0.28, a0 = C * 0.3 * -d, a1 = C * 0.3 * d;
                    ctx.beginPath(); ctx.moveTo(ax, a0 + C * 0.05); ctx.lineTo(ax, a1); ctx.moveTo(ax - C * 0.08, a1 - C * 0.09 * d); ctx.lineTo(ax, a1); ctx.lineTo(ax + C * 0.08, a1 - C * 0.09 * d); ctx.stroke();
                    break;
                }
                case "glowy":
                {
                    // (17.12) trzy ścięte łby Cerbera na płycie ołtarza, krew ścieka po kamieniu
                    ctx.beginPath(); ctx.moveTo(-C * 0.42, C * 0.24); ctx.lineTo(C * 0.42, C * 0.24); ctx.moveTo(-C * 0.36, C * 0.24); ctx.lineTo(-C * 0.36, C * 0.4); ctx.moveTo(C * 0.36, C * 0.24); ctx.lineTo(C * 0.36, C * 0.4); ctx.stroke();
                    for (int i = -1; i <= 1; i++)
                    {
                        double hx = i * C * 0.25, hy = C * 0.06 - (i == 0 ? C * 0.05 : 0);
                        ctx.beginPath(); ctx.arc(hx, hy, C * 0.1, 0, PI * 2); ctx.moveTo(hx + C * 0.08, hy - C * 0.03); ctx.lineTo(hx + C * 0.2, hy + C * 0.02); ctx.lineTo(hx + C * 0.08, hy + C * 0.07);
                        ctx.moveTo(hx - C * 0.07, hy - C * 0.07); ctx.lineTo(hx - C * 0.04, hy - C * 0.18); ctx.lineTo(hx, hy - C * 0.09); ctx.stroke();
                    }
                    ctx.fillStyle = Barwa.Rgba(200, 30, 24, 0.9 * E);
                    ctx.beginPath(); ctx.ellipse(-C * 0.1, C * 0.32, C * 0.025, C * 0.05, 0, 0, PI * 2); ctx.ellipse(C * 0.16, C * 0.3, C * 0.02, C * 0.04, 0, 0, PI * 2); ctx.fill();
                    break;
                }
            }
            ctx.restore();
        }
    }
}

/**
 * POLECENIA (Alpha, etap 2) — rozkazy gracza dla zaznaczonych postaci ludu. Liczby w src/nastawy/polecenia.ts.
 *
 * Szept rozkazu nic nie kosztuje — to sterowanie, nie cud:
 *  - „idź tam” — postać idzie we wskazane miejsce i trzyma tam posterunek (pobożny modli się, rycerz pilnuje),
 *    aż rozkaz odwołasz. Pobożny i rycerz idą tylko tam, dokąd prowadzi droga — inaczej odmawiają (dymek
 *    nad głową, kręcą głową). Robotnik, gdy drogi nie ma, wykuwa sobie przejście sam (sim/droga.ts: szukajKopiac).
 *  - wskazanie litej skały robotnikowi — „kop tam”: przekopuje się do tego kafla i go wykuwa.
 *    Gdy wskażesz rudę (żelazo, złoto), to „kop żyłę”: po tym kaflu bierze kolejne odsłonięte kafle
 *    tej samej rudy (etap 3b; nastepnyKafelZyly), aż kępa się skończy.
 *  - „kop drogę wiernych” (robotnik) — kopie czoło złotej kreski (plan drogi pod rdzeń), aż będzie gotowa.
 *  - etap 3c: wskazanie planu pomieszczenia — robotnicy go kują (kafel po kaflu, „kop” z polem `pom`); wskazanie
 *    gotowego warsztatu albo kuźni — robotnik w nim pracuje („praca”); sypialni — każdy idzie spać („sen”).
 *    Wolni robotnicy sami nic z tego nie biorą (sim/pomieszczenia.ts).
 *  - etap 3f: wskazanie kuźni rycerzowi — „zbroja”: idzie pod wieszak i zakłada wykute części (sim/zbroja.ts);
 *    gdy nic tam nie wisi, odmawia.
 *  - etap 4: „napraw linę” (przycisk przy medalionach i na karcie postaci) — „naprawa”: idzie pod przeciętą linę
 *    wiadra, wspina się i ją skleja (sim/lina-wiadra.ts). Skleja jeden naraz.
 * Robotnicy nie kopią już sami: bez rozkazu tylko noszą jedzenie i odpoczywają przy obozie.
 * Rozkaz wykonuje planer ludu (creatures.ts: planPolecenia); przerywa go tylko to, co pilne —
 * głód, fala Strażników, walka — a potem postać wraca do rozkazu.
 */
import type { Sim } from './sim';
import type { Creature } from './creatures';
import { Job, Thought } from './creatures';
import { BRAMA } from '../nastawy/loch';
import { POLECENIA as P } from '../nastawy/polecenia';
import { T } from './tiles';
import { rolaPostaci } from './lud';
import { szukajDrogi, szukajKopiac, kosztKuciaLudu, budzetDrog, nowyTik, stoi, podDroga, blokWiadra, tylkoPoSchodach } from './droga';
import { czoloDrogi, nieWykopane } from './pielgrzymka';
import { zadanieBudowy, trwaBudowaSchodow } from './budowa-schodow';
import { zapisz, kto } from './dziennik';
import { kruszecKafla, type RodzajKruszcu } from './kruszce';
import { kafleDoKucia, siegaPlanu, miejsceWPom, type Pomieszczenie } from './pomieszczenia';
import { NAZWA_POMIESZCZENIA } from '../nastawy/pomieszczenia';
import { naWieszaku, miejscePodWieszakiem } from './zbroja';
import { linaPrzecieta, sklejajacy, przerwijNaprawe } from './lina-wiadra';

export type TypPolecenia = 'idz' | 'kop' | 'droga' | 'praca' | 'sen' | 'zbroja' | 'naprawa';

export interface Polecenie {
  typ: TypPolecenia;
  /** kafel celu: przy „idź” — podłoga, na której stanie; przy „kop” — lity kafel do wykucia */
  x: number; y: number;
  /** tik wydania (znacznik celu na płycie) */
  od: number;
  /** doszedł — trzyma posterunek */
  na?: boolean;
  /** ile razy w drodze szukał nowego przejścia */
  prob?: number;
  /** Alpha, etap 3b: „kop żyłę” — jaką rudę kuje, skąd zaczął (zasięg) i ile kafli już wykuł */
  zyla?: RodzajKruszcu; zx?: number; zy?: number; zylaIle?: number;
  /**
   * Zaznaczanie prostokątem (propozycja Pawła, 25.10): kafle skały oznaczone ramką do wykucia — po wskazanym bierze
   * następny odsłonięty z tej listy (najbliższy), aż wszystkie będą pustką.
   */
  obszar?: number[];
  /** Ramka: ile kafli z rzędu pominął jako nieosiągalne (zeruje się przy każdym wykutym). */
  pomin?: number;
  /** 6.11: pobożny idzie do kotła w starej komnacie i tam rzuca zaklęcia (podnoszą bramę lochu — sim/brama.ts). */
  zaklinaj?: boolean;
  /** 6.11: pobożny zostaje, gdzie stoi, i modli się za innych — leczy i błogosławi tych wokół (sim/blogoslawienstwo.ts). */
  zaInnych?: boolean;
  /** 6.11: „kop drogę wiernych” wydane po wykopie — robotnik buduje schody (sim/budowa-schodow.ts), póki trwa budowa. */
  budowa?: boolean;
  /**
   * Alpha, etap 3c: pomieszczenie (sim/pomieszczenia.ts) — plan do wykucia („kop”), warsztat albo kuźnia („praca”),
   * sypialnia („sen”); etap 3f: kuźnia, do której poszedł rycerz po zbroję z wieszaka („zbroja”)
   */
  pom?: number;
}

/** Odmowa wykonania rozkazu — dymek nad głową i kręcenie głową (render/lud/ruch.ts). */
export interface Odmowa { od: number; tekst: string }

/** Czy postać właśnie odmawia (dymek jeszcze wisi). */
export function odmawia(sim: Sim, c: Creature): boolean {
  return !!c.odmowa && sim.tick - c.odmowa.od < P.odmowaTikow;
}

/** Odmowa: zapisuje ją postaci (rysunek) i zwraca tekst dla gracza. */
export function odmow(sim: Sim, c: Creature, tekst: string): string {
  c.odmowa = { od: sim.tick, tekst };
  return tekst;
}

/** Podłoga pod wskazanym miejscem w pustce: w dół do pierwszego kafla, na którym się stoi (albo null). */
export function podlogaPod(sim: Sim, x: number, y: number): [number, number] | null {
  const w = sim.world;
  if (!w.inb(x, y) || !w.passable(x, y)) return null;
  for (let yy = y, k = 0; k <= P.podlogaNizej && yy < w.h - 1; yy++, k++) {
    if (!w.passable(x, yy)) return null;
    if (stoi(sim, x, yy)) return [x, yy];
  }
  return null;
}

/** Najbliższe miejsce do stania wokół (x, y), najwyżej `promien` kafli dalej (albo null). */
export function najblizszaPodloga(sim: Sim, x: number, y: number, promien: number): [number, number] | null {
  const w = sim.world;
  for (let r = 0; r <= promien; r++) {
    for (let dy = -r; dy <= r; dy++) for (let dx = -r; dx <= r; dx++) {
      if (Math.max(Math.abs(dx), Math.abs(dy)) !== r) continue;
      const xx = x + dx, yy = y + dy;
      if (w.inb(xx, yy) && w.passable(xx, yy) && stoi(sim, xx, yy) && w.magma[w.idx(xx, yy)] === 0) return [xx, yy];
    }
  }
  return null;
}

/** Szukanie drogi na rozkaz — poza budżetem tiku (rozkazy są rzadkie, a „nie było czasu szukać” to nie odmowa). */
function drogaTeraz(sim: Sim, c: Creature, cel: (x: number, y: number) => boolean, limit: number): number[] | null {
  const zostalo = budzetDrog();
  nowyTik(1);
  const d = szukajDrogi(sim, c, (_i, x, y) => cel(x, y), limit);
  nowyTik(zostalo);
  return d;
}

/**
 * 29.11: odmowa, gdy nie ma drogi. Rycerz i pobożni nie chodzą po linach ani po drabinie w szybie drogi wiernych, póki
 * nie stoją w nim schody (droga.ts: bezSchodow) — gdy tylko tamtędy dałoby się dojść, mówią to wprost.
 */
function odmowaBezDrogi(sim: Sim, c: Creature, cel: (x: number, y: number) => boolean, tekst: string): string {
  if (tylkoPoSchodach(c)) {
    const zostalo = budzetDrog();
    nowyTik(1);
    const poLinie = szukajDrogi(sim, c, (_i, x, y) => cel(x, y), P.szukanieDrogi, true);
    nowyTik(zostalo);
    if (poLinie) return odmow(sim, c, 'po linie ani po drabinie nie chodzę — tylko po schodach');
  }
  return odmow(sim, c, tekst);
}

/** Czy robotnik da radę się tam dokopać (bez budżetu tiku). */
function dokopieSie(sim: Sim, c: Creature, cel: (i: number, x: number, y: number) => boolean): boolean {
  const w = sim.world;
  const cx = Math.floor(c.x), cy = Math.floor(c.y);
  if (!w.inb(cx, cy)) return false;
  return !!szukajKopiac(sim, [w.idx(cx, cy)], cel, { koszt: kosztKuciaLudu(sim, true), limit: P.szukanieKopania, zBudzetu: false });
}

/** Postać przestaje robić to, co robiła — planer ludu weźmie rozkaz od razu. */
function przerwij(sim: Sim, c: Creature): void {
  c.wyprawa = false;
  if (c.job === Job.PIELGRZYM) c.job = Job.WANDER;
  if (c.thought === Thought.PRAY_CORE) c.thought = Thought.NONE;
  c.kopieDroge = false;
  c.modliPrzyObozie = false;
  c.posterunek = undefined;
  c.budowa = undefined; c.bezczynnyOd = undefined;
  c.droga = undefined; c.drogaKopie = false;
  c.jt = 0; c.zamiarDo = sim.tick;
}

/**
 * Rozkaz dla jednej postaci: „idź tam” (albo „kop tam”, gdy robotnikowi wskażesz litą skałę) albo
 * „kop drogę wiernych”. Zwraca powód odmowy albo null, gdy postać przyjęła rozkaz.
 */
export function wydajPolecenie(sim: Sim, c: Creature, typ: 'idz' | 'droga', x: number, y: number): string | null {
  const w = sim.world;
  const rola = rolaPostaci(c);
  if (c.dead || !rola) return 'To nie twój lud.';
  if (typ === 'droga') {
    if (rola !== 'robotnik') return odmow(sim, c, 'kopią tylko robotnicy');
    const cz = czoloDrogi(sim);
    if (cz < 0) {
      // 6.11: wykopana — rozkaz przechodzi w budowę schodów (sim/budowa-schodow.ts), póki trwa
      const zad = sim.planDrogi && !sim.rytual.otwarta ? zadanieBudowy(sim, c, false) : null;
      if (!zad) {
        return odmow(sim, c, sim.rytual.otwarta ? 'skorupa już otwarta' : !sim.planDrogi ? 'nie wiem, którędy kopać'
          : trwaBudowaSchodow(sim) ? 'przy schodach nie ma już miejsca' : 'droga wiernych już gotowa');
      }
      const przyBudowie = (xx: number, yy: number) => Math.abs(xx - zad.x) <= 1 && Math.abs(yy - zad.y) <= 1;
      if (!drogaTeraz(sim, c, przyBudowie, P.szukanieDrogi)) return odmow(sim, c, 'nie dojdę do schodów');
      przerwij(sim, c);
      c.polecenie = { typ: 'droga', x: zad.x, y: zad.y, od: sim.tick, budowa: true };
      c.odmowa = undefined;
      zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — buduj schody drogi wiernych`, c.x, c.y);
      return null;
    }
    // dojdzie na miejsce tuż przy czole albo przekopie się do niego — inaczej odmawia od razu
    // (z dna jaskini pod czołem, kilkadziesiąt kafli niżej, nie wejdzie: lud nie wspina się po ścianach)
    // (na drodze w dół dalszy kawałek kreski też się liczy — kto zszedł niżej, kuje to, do czego dojdzie;
    // drogę schodami kopie się tylko od czoła)
    const reszta = new Set(sim.planDrogi?.dwukierunkowa ? [cz] : nieWykopane(sim));
    const przyKresce = (xx: number, yy: number) => {
      if (!stoi(sim, xx, yy)) return false;
      for (let dy = -1; dy <= 1; dy++) for (let dx = -1; dx <= 1; dx++) if ((dx || dy) && w.inb(xx + dx, yy + dy) && reszta.has(w.idx(xx + dx, yy + dy))) return true;
      return false;
    };
    if (!drogaTeraz(sim, c, przyKresce, P.szukanieDrogi) && !dokopieSie(sim, c, (i) => i === cz)) return odmow(sim, c, 'nie dojdę do drogi wiernych');
    przerwij(sim, c);
    c.polecenie = { typ: 'droga', x: cz % w.w, y: (cz / w.w) | 0, od: sim.tick };
    c.odmowa = undefined;
    zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — kop drogę wiernych`, c.x, c.y);
    return null;
  }
  if (!w.inb(x, y)) return odmow(sim, c, 'tam nie sięgnę');
  // lita skała: robotnik się do niej przekopie, reszta stanie najbliżej, jak się da
  if (w.solid(x, y)) {
    if (rola === 'robotnik' && w.hardness(x, y) > 0) {
      const cel = w.idx(x, y);
      // (Alpha, jedno wiadro: podłoga drogi wiernych — wykuta urwałaby drogę do wiadra)
      if (podDroga(sim, cel)) return odmow(sim, c, 'to podłoga drogi wiernych');
      // rozkaz wprost na blok pod wiadrem odblokowuje kolumnę szybu (do końca partii) — inaczej nikt jej nie ruszy
      if (cel === blokWiadra(sim)) {
        sim.wiadroOdblokowane = true;
        zapisz(sim, 'praca', 'blok pod wiadrem odblokowany — kolumnę szybu wolno kuć', x, y);
      }
      // stoi obok albo dojdzie obok — kuje stamtąd; inaczej przekopuje się przez skałę
      const obok = (xx: number, yy: number) => Math.abs(xx - x) <= 1 && Math.abs(yy - y) <= 1 && stoi(sim, xx, yy);
      if (!drogaTeraz(sim, c, obok, P.szukanieDrogi) && !dokopieSie(sim, c, (i) => i === cel)) return odmow(sim, c, 'tam się nie dokopię');
      przerwij(sim, c);
      // ruda: kuje całą żyłę, nie jeden kafel
      const zyla = kruszecKafla(w.get(x, y)) ?? undefined;
      c.polecenie = zyla ? { typ: 'kop', x, y, od: sim.tick, zyla, zx: x, zy: y, zylaIle: 0 } : { typ: 'kop', x, y, od: sim.tick };
      c.odmowa = undefined;
      zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — ${zyla ? `kop żyłę ${zyla === 'zelazo' ? 'żelaza' : 'złota'} od` : 'kop do'} (${x}, ${y})`, x, y);
      return null;
    }
    const p = najblizszaPodloga(sim, x, y, P.celPromien);
    if (!p) return odmow(sim, c, rola === 'robotnik' ? 'tej skały nie ruszę' : 'tam jest lita skała');
    x = p[0]; y = p[1];
  } else {
    const p = podlogaPod(sim, x, y) ?? najblizszaPodloga(sim, x, y, P.celPromien);
    if (!p) return odmow(sim, c, 'tam nie ma na czym stanąć');
    x = p[0]; y = p[1];
  }
  const tam = (xx: number, yy: number) => Math.abs(xx - x) <= 1 && Math.abs(yy - y) <= 1 && stoi(sim, xx, yy);
  if (!drogaTeraz(sim, c, tam, P.szukanieDrogi)) {
    // pobożny i rycerz nie kują sobie drogi — odmawiają; robotnik przekopie się sam
    if (rola !== 'robotnik') return odmowaBezDrogi(sim, c, tam, 'nie dojdę tam — nie ma drogi');
    if (!dokopieSie(sim, c, (_i, xx, yy) => tam(xx, yy))) return odmow(sim, c, 'tam się nie dokopię');
  }
  przerwij(sim, c);
  c.polecenie = { typ: 'idz', x, y, od: sim.tick };
  c.odmowa = undefined;
  zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — idź do (${x}, ${y})`, x, y);
  return null;
}

/**
 * „Kop żyłę”: wskazany kafel rudy już wykuty — następny odsłonięty kafel tej samej rudy, najbliżej robotnika
 * (albo null, gdy kępa się skończyła). W dół schodzi stopniami — najwyżej kafel niżej niż stopy robotnika albo
 * dopiero co wykuty kafel (w ten wejdzie) — tyle, ile lud wejdzie z powrotem; głębszą jamę robotnik i tak umie
 * opuścić: wykuje sobie schody. Nie rusza podłogi pod złotą kreską drogi wiernych — dół w niej odciąłby
 * pobożnych, którzy nie kują (podłoga sali rudy nie ma — generator ją stamtąd usuwa).
 */
export function nastepnyKafelZyly(sim: Sim, c: Creature, p: Polecenie): [number, number] | null {
  const w = sim.world;
  if (!p.zyla || (p.zylaIle ?? 0) >= P.zylaKafli) return null;
  const R = P.zylaZasieg;
  const zx = p.zx ?? p.x, zy = p.zy ?? p.y;
  const cx = Math.floor(c.x), cy = Math.floor(c.y);
  const sciezka = sim.planDrogi ? new Set(sim.planDrogi.sciezka) : null;
  let best: [number, number] | null = null, bestD = Infinity;
  for (let y = Math.max(0, zy - R); y <= Math.min(w.h - 1, zy + R, Math.max(cy, p.y) + 1); y++) {
    for (let x = Math.max(0, zx - R); x <= Math.min(w.w - 1, zx + R); x++) {
      if (!w.solid(x, y) || kruszecKafla(w.get(x, y)) !== p.zyla || w.hardness(x, y) <= 0) continue;
      // odsłonięty: obok jest pustka — żyła rośnie od tego, co już wykute
      if (!(w.passable(x - 1, y) || w.passable(x + 1, y) || w.passable(x, y - 1) || w.passable(x, y + 1))) continue;
      if (sciezka?.has(w.idx(x, y - 1))) continue;
      const d = Math.abs(x - cx) + Math.abs(y - cy);
      if (d < bestD) { bestD = d; best = [x, y]; }
    }
  }
  return best;
}

/**
 * Rozkaz dla grupy: każdy dostaje własne miejsce obok wskazanego (co dwa kafle w bok, po podłodze),
 * żeby nie stanęli jeden na drugim. Zwraca, ilu przyjęło rozkaz, i odmowy.
 */
export function wydajGrupie(sim: Sim, ids: readonly number[], x: number, y: number): { przyjeli: number; odmowy: string[] } {
  const w = sim.world;
  const lud = ids.map((id) => sim.creatureById(id)).filter((c): c is Creature => !!c && !c.dead && !!rolaPostaci(c));
  // miejsca w szeregu wokół wskazanego: 0, +2, −2, +4, −4… — tylko tam, gdzie da się stanąć
  const baza = w.inb(x, y) && !w.solid(x, y) ? (podlogaPod(sim, x, y) ?? [x, y]) : [x, y];
  const miejsca: [number, number][] = [];
  for (let k = 0; miejsca.length < lud.length && k < 24; k++) {
    const dx = k === 0 ? 0 : (k % 2 ? 1 : -1) * Math.ceil(k / 2) * 2;
    const mx = baza[0] + dx, my = baza[1];
    if (k === 0 || (w.inb(mx, my) && w.passable(mx, my) && stoi(sim, mx, my))) miejsca.push([mx, my]);
  }
  let przyjeli = 0;
  const odmowy: string[] = [];
  lud.forEach((c, i) => {
    const [mx, my] = miejsca[i] ?? baza;
    const powod = wydajPolecenie(sim, c, 'idz', mx, my);
    if (powod) odmowy.push(powod); else przyjeli++;
  });
  return { przyjeli, odmowy };
}

/** Czy ten kafel wolno oznaczyć ramką do wykucia (lita skała, którą lud rusza; nie podłoga drogi wiernych). */
export function doWykuciaRamka(sim: Sim, i: number): boolean {
  const w = sim.world;
  const x = i % w.w, y = (i / w.w) | 0;
  return w.inb(x, y) && w.solid(x, y) && w.hardness(x, y) > 0 && w.get(x, y) !== T.CORE && !podDroga(sim, i);
}

/**
 * Ramka „do wykopania” (propozycja Pawła, 25.10): zaznaczeni robotnicy kują litą skałę z prostokąta — każdy zaczyna
 * od kafla, do którego dojdzie najbliżej, i bierze dalej następne odsłonięte. Ramka obejmująca blok pod wiadrem
 * liczy się jak rozkaz wprost na niego (odblokowuje kolumnę szybu wiadra). Zwraca, ilu przyjęło rozkaz, i odmowy.
 */
export function wydajObszar(sim: Sim, ids: readonly number[], kafle: readonly number[]): { przyjeli: number; odmowy: string[]; kafli: number } {
  const w = sim.world;
  const wiadro = blokWiadra(sim);
  if (wiadro >= 0 && kafle.includes(wiadro)) {
    sim.wiadroOdblokowane = true;
    zapisz(sim, 'praca', 'blok pod wiadrem odblokowany ramką — kolumnę szybu wolno kuć', wiadro % w.w, (wiadro / w.w) | 0);
  }
  const obszar = kafle.filter((i) => doWykuciaRamka(sim, i));
  let przyjeli = 0;
  const odmowy: string[] = [];
  if (!obszar.length) return { przyjeli, odmowy: ['tu nie ma czego kuć'], kafli: 0 };
  for (const id of ids) {
    const c = sim.creatureById(id);
    if (!c || c.dead || rolaPostaci(c) !== 'robotnik') continue;
    // najpierw odsłonięte kafle (od tych zaczyna się kuć), najbliżej robotnika, i nie te, w które biją już inni
    // (ramka nie ma limitu, 6.11: cztery najlepsze w jednym przejściu — sortowanie całego obszaru przycinało grę)
    const kolejnosc = kafleObszaru(sim, c, { typ: 'kop', x: 0, y: 0, od: sim.tick, obszar }, 4).map(([x, y]) => w.idx(x, y));
    let powod: string | null = 'tam się nie dokopię';
    for (const i of kolejnosc) {
      powod = wydajPolecenie(sim, c, 'idz', i % w.w, (i / w.w) | 0);
      if (!powod) break;
    }
    if (powod || c.polecenie?.typ !== 'kop') { odmowy.push(powod ?? 'tam się nie dokopię'); continue; }
    c.polecenie.zyla = undefined;
    c.polecenie.obszar = obszar;
    przyjeli++;
  }
  return { przyjeli, odmowy, kafli: obszar.length };
}

/** Czy obok kafla jest pustka — od takich zaczyna się kuć. */
function odsloniety(sim: Sim, i: number): boolean {
  const w = sim.world;
  const x = i % w.w, y = (i / w.w) | 0;
  return w.passable(x - 1, y) || w.passable(x + 1, y) || w.passable(x, y - 1) || w.passable(x, y + 1);
}

/**
 * Ramka: do `n` następnych kafli do wykucia — odsłonięte, najbliżej robotnika. Kafel, w który już bije inny robotnik
 * z ramki, liczy się jak o `P.ramkaZajety` kafli dalej (6.11: każdy bierze swój — wcześniej cała trójka stała nad
 * jednym kaflem, a gdy ten był nieosiągalny, wszyscy porzucali ramkę).
 */
export function kafleObszaru(sim: Sim, c: Creature, p: Polecenie, n: number): [number, number][] {
  const w = sim.world;
  if (!p.obszar) return [];
  p.obszar = p.obszar.filter((i) => doWykuciaRamka(sim, i));
  const zajete = new Set<number>();
  for (const o of sim.creatures) {
    const q = o.polecenie;
    if (o !== c && !o.dead && q?.typ === 'kop' && q.obszar) zajete.add(w.idx(q.x, q.y));
  }
  const cx = Math.floor(c.x), cy = Math.floor(c.y);
  const wynik: number[] = [], klucze: number[] = [];
  for (const i of p.obszar) {
    const k = Math.abs((i % w.w) - cx) + Math.abs(((i / w.w) | 0) - cy) + (odsloniety(sim, i) ? 0 : 1000) + (zajete.has(i) ? P.ramkaZajety : 0);
    if (wynik.length === n && k >= klucze[n - 1]) continue;
    let j = Math.min(wynik.length, n - 1);
    while (j > 0 && klucze[j - 1] > k) j--;
    wynik.splice(j, 0, i); klucze.splice(j, 0, k);
    if (wynik.length > n) { wynik.pop(); klucze.pop(); }
  }
  return wynik.map((i) => [i % w.w, (i / w.w) | 0]);
}

/** Ramka: następny kafel do wykucia (albo null, gdy cały obszar jest już pustką). */
export function nastepnyWObszarze(sim: Sim, c: Creature, p: Polecenie): [number, number] | null {
  return kafleObszaru(sim, c, p, 1)[0] ?? null;
}

/**
 * Ramka: do wskazanego kafla nie da się dojść ani dokopać — robotnik go pomija i bierze następny z ramki
 * (6.11: ramka bez limitu bywa duża; jeden nieosiągalny kafel nie może kasować całego rozkazu). Po
 * `P.ramkaPomin` pominiętych z rzędu (bez wykutego między nimi) — false: ramkę porzuca.
 */
export function pominKafelObszaru(sim: Sim, c: Creature, p: Polecenie): boolean {
  if (!p.obszar || (p.pomin ?? 0) >= P.ramkaPomin) return false;
  const cel = sim.world.idx(p.x, p.y);
  p.obszar = p.obszar.filter((i) => i !== cel);
  const nast = nastepnyWObszarze(sim, c, p);
  if (!nast) return false;
  p.x = nast[0]; p.y = nast[1]; p.na = false; p.prob = 0;
  p.pomin = (p.pomin ?? 0) + 1;
  return true;
}

/** Robotnik idzie kuć plan: pierwszy kafel, do którego dojdzie (inaczej przekopie się do najbliższego). */
function kujPlan(sim: Sim, c: Creature, pom: Pomieszczenie): string | null {
  const w = sim.world;
  const cx = Math.floor(c.x), cy = Math.floor(c.y);
  const kafle = kafleDoKucia(sim, c, pom, 4);
  if (!kafle.length) return odmow(sim, c, 'nie ma tu czego kuć');
  let cel: [number, number] | null = null;
  for (const [x, y] of kafle) {
    const obok = (xx: number, yy: number) => siegaPlanu(xx, yy, x, y) && stoi(sim, xx, yy);
    if (obok(cx, cy) || drogaTeraz(sim, c, obok, P.szukanieDrogi)) { cel = [x, y]; break; }
  }
  if (!cel && dokopieSie(sim, c, (i) => i === w.idx(kafle[0][0], kafle[0][1]))) cel = kafle[0];
  if (!cel) return odmow(sim, c, 'nie dojdę do planu');
  przerwij(sim, c);
  c.polecenie = { typ: 'kop', x: cel[0], y: cel[1], od: sim.tick, pom: pom.id };
  c.odmowa = undefined;
  zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — kuj plan (${NAZWA_POMIESZCZENIA[pom.rodzaj]})`, cel[0], cel[1]);
  return null;
}

/** Do gotowego pomieszczenia: pracować przy stole albo kowadle („praca”) albo spać na posłaniu („sen”). */
function doPomieszczenia(sim: Sim, c: Creature, pom: Pomieszczenie, typ: 'praca' | 'sen', n: number): string | null {
  const [mx, my] = miejsceWPom(pom, n);
  const tam = (x: number, y: number) => Math.abs(x - mx) <= 1 && y === my && stoi(sim, x, y);
  if (!tam(Math.floor(c.x), Math.floor(c.y)) && !drogaTeraz(sim, c, tam, P.szukanieDrogi)) return odmowaBezDrogi(sim, c, tam, 'nie dojdę tam — nie ma drogi');
  przerwij(sim, c);
  c.polecenie = { typ, x: mx, y: my, od: sim.tick, pom: pom.id };
  c.odmowa = undefined;
  c.snu = 0;
  zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — ${typ === 'sen' ? 'śpij w sypialni' : `pracuj: ${NAZWA_POMIESZCZENIA[pom.rodzaj]}`}`, mx, my);
  return null;
}

/** Etap 3f: rycerz idzie do kuźni zakładać części, które wiszą na wieszaku. */
function poZbroje(sim: Sim, c: Creature, pom: Pomieszczenie): string | null {
  if (!naWieszaku(sim).length) return odmow(sim, c, 'nie ma części na wieszaku');
  const [mx, my] = miejscePodWieszakiem(pom);
  const tam = (x: number, y: number) => Math.abs(x - mx) <= 1 && y === my && stoi(sim, x, y);
  if (!tam(Math.floor(c.x), Math.floor(c.y)) && !drogaTeraz(sim, c, tam, P.szukanieDrogi)) return odmowaBezDrogi(sim, c, tam, 'nie dojdę do kuźni — nie ma drogi');
  przerwij(sim, c);
  c.polecenie = { typ: 'zbroja', x: mx, y: my, od: sim.tick, pom: pom.id };
  c.odmowa = undefined;
  zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — załóż zbroję z wieszaka`, mx, my);
  return null;
}

/**
 * Alpha, etap 3c: zaznaczonym wskazano plan albo gotowe pomieszczenie. Plan — robotnicy go kują (reszta odmawia:
 * kują tylko robotnicy). Warsztat i kuźnia — robotnicy pracują, reszta wchodzi do środka. Sypialnia — każdy idzie
 * spać. Zwraca, ilu przyjęło rozkaz, i odmowy.
 */
export function wydajNaPomieszczenie(sim: Sim, ids: readonly number[], pom: Pomieszczenie): { przyjeli: number; odmowy: string[] } {
  const lud = ids.map((id) => sim.creatureById(id)).filter((c): c is Creature => !!c && !c.dead && !!rolaPostaci(c));
  // miejsca przy stole, kowadle i na posłaniach liczą się od tych, którzy już tam są
  let zajete = sim.creatures.filter((o) => !o.dead && !ids.includes(o.id) && o.polecenie?.pom === pom.id && (o.polecenie.typ === 'praca' || o.polecenie.typ === 'sen')).length;
  let przyjeli = 0;
  const odmowy: string[] = [];
  for (const c of lud) {
    const rola = rolaPostaci(c);
    let powod: string | null;
    if (!pom.gotowe) powod = rola === 'robotnik' ? kujPlan(sim, c, pom) : odmow(sim, c, 'kują tylko robotnicy');
    else if (pom.rodzaj === 'sypialnia') powod = doPomieszczenia(sim, c, pom, 'sen', zajete);
    else if (rola === 'robotnik') powod = doPomieszczenia(sim, c, pom, 'praca', zajete);
    else if (rola === 'rycerz' && pom.rodzaj === 'kuznia') powod = poZbroje(sim, c, pom);
    else { const [mx, my] = miejsceWPom(pom, 2); powod = wydajPolecenie(sim, c, 'idz', mx, my); }
    if (powod) odmowy.push(powod);
    else { przyjeli++; if (c.polecenie?.typ === 'praca' || c.polecenie?.typ === 'sen') zajete++; }
  }
  return { przyjeli, odmowy };
}

/** „Kop drogę wiernych” dla zaznaczonych robotników. */
export function drogaGrupie(sim: Sim, ids: readonly number[]): { przyjeli: number; odmowy: string[] } {
  let przyjeli = 0;
  const odmowy: string[] = [];
  for (const id of ids) {
    const c = sim.creatureById(id);
    if (!c || c.dead || rolaPostaci(c) !== 'robotnik') continue;
    const powod = wydajPolecenie(sim, c, 'droga', 0, 0);
    if (powod) odmowy.push(powod); else przyjeli++;
  }
  return { przyjeli, odmowy };
}

/**
 * Etap 4: „napraw linę”. Zaznaczeni (pierwszy, który dojdzie), a gdy nikogo nie zaznaczono — najbliższy z ludu, który
 * dojdzie, idzie skleić przeciętą linę wiadra. Kto już na niej wisi i wiąże, tego się nie zmienia; kto dopiero szedł —
 * oddaje rozkaz nowemu. Zwraca, kto poszedł, albo odmowy.
 */
export function wydajNaprawe(sim: Sim, ids: readonly number[]): { kto: Creature | null; odmowy: string[] } {
  const lp = linaPrzecieta(sim);
  if (!lp) return { kto: null, odmowy: ['lina jest cała'] };
  const wisi = sklejajacy(sim);
  if (wisi) return { kto: null, odmowy: ['już ktoś na niej wisi i ją skleja'] };
  let lud = ids.map((id) => sim.creatureById(id)).filter((c): c is Creature => !!c && !c.dead && !!rolaPostaci(c));
  // 29.11: po linie wchodzi tylko robotnik — rycerz i pobożni po linach nie chodzą (droga.ts: tylkoPoSchodach)
  const odmowy: string[] = [];
  for (const c of lud) if (tylkoPoSchodach(c)) odmowy.push(odmow(sim, c, 'po linie nie chodzę — linę sklei robotnik'));
  lud = lud.filter((c) => !tylkoPoSchodach(c));
  if (!lud.length && !odmowy.length) {
    lud = sim.creatures.filter((c) => !c.dead && rolaPostaci(c) === 'robotnik' && !c.straznik)
      .sort((a, b) => Math.hypot(a.x - lp.x, a.y - lp.dno) - Math.hypot(b.x - lp.x, b.y - lp.dno));
  }
  const tam = (x: number, y: number) => x === lp.x && y === lp.dno && stoi(sim, x, y);
  for (const c of lud) {
    if (!(Math.floor(c.x) === lp.x && Math.floor(c.y) === lp.dno) && !drogaTeraz(sim, c, tam, P.szukanieDrogi)) {
      if (ids.length) odmowy.push(odmow(sim, c, 'nie dojdę do liny — nie ma drogi'));
      continue;
    }
    // jeden naraz: kto dotąd szedł skleić linę, wraca do swoich zajęć
    for (const o of sim.creatures) if (o !== c && !o.dead && o.polecenie?.typ === 'naprawa') odwolajPolecenie(sim, o);
    przerwij(sim, c);
    c.polecenie = { typ: 'naprawa', x: lp.x, y: lp.dno, od: sim.tick };
    c.odmowa = undefined;
    zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — napraw linę wiadra`, lp.x, lp.dno);
    return { kto: c, odmowy };
  }
  if (!odmowy.length) odmowy.push('żaden robotnik nie dojdzie do liny');
  return { kto: null, odmowy };
}

/** Odwołuje rozkaz — postać wraca do swoich zajęć (robotnik do noszenia jedzenia, reszta do obozu). */
export function odwolajPolecenie(sim: Sim, c: Creature): void {
  if (c.naprawia) przerwijNaprawe(sim, c);
  if (!c.polecenie) return;
  c.polecenie = undefined;
  c.kopieDroge = false;
  c.modliPrzyObozie = false;
  c.droga = undefined; c.drogaKopie = false;
  c.jt = 0; c.zamiarDo = sim.tick;
}

/**
 * Alpha, etap 3d: zaznaczonym wskazano ołtarz — idą do niego i zostają (pobożny modli się tuż przy nim, na dwa
 * kafle od krzyża; reszta staje dalej, żeby nie zasłaniać). Zwraca, ilu przyjęło rozkaz, i odmowy.
 */
export function wydajDoOltarza(sim: Sim, ids: readonly number[]): { przyjeli: number; odmowy: string[] } {
  const o = sim.world.oltarz;
  const lud = ids.map((id) => sim.creatureById(id)).filter((c): c is Creature => !!c && !c.dead && !!rolaPostaci(c));
  lud.sort((a, b) => (rolaPostaci(a) === 'pobozny' ? 0 : 1) - (rolaPostaci(b) === 'pobozny' ? 0 : 1));
  const zajete = new Set<number>();
  let przyjeli = 0;
  const odmowy: string[] = [];
  for (const c of lud) {
    // po tej stronie ołtarza, po której stoi — nie przechodzi przez niego bez potrzeby
    const s = c.x < o.x + 0.5 ? -1 : 1;
    const od = rolaPostaci(c) === 'pobozny' ? 2 : 3;
    const dx = [od, -od, od + 1, -(od + 1), od + 2, -(od + 2), od + 3, -(od + 3)].map((d) => d * s).find((d) => !zajete.has(d)) ?? s * od;
    zajete.add(dx);
    const powod = wydajPolecenie(sim, c, 'idz', o.x + dx, o.y);
    if (powod) odmowy.push(powod); else przyjeli++;
  }
  return { przyjeli, odmowy };
}

/**
 * 6.11: „Do kotła” — pobożni idą do kotła w starej komnacie (zakręt drogi wiernych) i tam rzucają zaklęcia. Dwóch naraz
 * podnosi stalową bramę lochu (sim/brama.ts); każdy staje na swoim miejscu przy kotle, na zmianę po obu stronach.
 */
export function wydajDoKotla(sim: Sim, ids: readonly number[]): { przyjeli: number; odmowy: string[] } {
  const w = sim.world, k = w.kociol;
  if (w.komnata.x1 < w.komnata.x0) return { przyjeli: 0, odmowy: ['w tej górze nie ma kotła'] };
  const pobozni = ids.map((id) => sim.creatureById(id)).filter((c): c is Creature => !!c && !c.dead && rolaPostaci(c) === 'pobozny');
  // miejsca zajęte przez tych, którzy już zaklinają (albo do kotła idą)
  const zajete = new Set<number>();
  for (const c of sim.creatures) if (!c.dead && c.polecenie?.zaklinaj && !pobozni.includes(c)) zajete.add(c.polecenie.x - k.x);
  let przyjeli = 0;
  const odmowy: string[] = [];
  for (const c of pobozni) {
    const dx = BRAMA.miejscaPrzyKotle.find((d) => !zajete.has(d)) ?? BRAMA.miejscaPrzyKotle[0];
    zajete.add(dx);
    const powod = wydajPolecenie(sim, c, 'idz', k.x + dx, k.y);
    if (powod || !c.polecenie) { odmowy.push(powod ?? 'nie dojdę do kotła'); continue; }
    c.polecenie.zaklinaj = true;
    zapisz(sim, 'praca', `${kto(sim, c)}: rozkaz — do kotła, rzucać zaklęcia (brama lochu)`, k.x, k.y);
    przyjeli++;
  }
  return { przyjeli, odmowy };
}

/** 6.11: „Módl się za innych” — pobożny zostaje, gdzie stoi, i modli się za tych wokół (leczy ich i błogosławi). */
export function wydajModlitweZaInnych(sim: Sim, ids: readonly number[]): { przyjeli: number; odmowy: string[] } {
  let przyjeli = 0;
  const odmowy: string[] = [];
  for (const id of ids) {
    const c = sim.creatureById(id);
    if (!c || c.dead || rolaPostaci(c) !== 'pobozny') continue;
    const powod = wydajPolecenie(sim, c, 'idz', Math.floor(c.x), Math.floor(c.y));
    if (powod || !c.polecenie) { odmowy.push(powod ?? 'tu nie stanie'); continue; }
    c.polecenie.zaInnych = true;
    przyjeli++;
  }
  return { przyjeli, odmowy };
}

/** Alpha, etap 3d: okno ołtarza — „przywołaj pobożnego”: najbliższy, który dojdzie, idzie do ołtarza i tam zostaje. */
export function przywolajDoOltarza(sim: Sim): string | null {
  const o = sim.world.oltarz;
  const pobozni = sim.creatures.filter((c) => !c.dead && rolaPostaci(c) === 'pobozny')
    .sort((a, b) => Math.hypot(a.x - o.x, a.y - o.y) - Math.hypot(b.x - o.x, b.y - o.y));
  if (!pobozni.length) return 'nie żyje żaden pobożny';
  let powod: string | null = 'nie dojdzie';
  for (const c of pobozni) {
    powod = wydajPolecenie(sim, c, 'idz', o.x + (c.x < o.x + 0.5 ? -2 : 2), o.y);
    if (!powod) return null;
  }
  return powod;
}

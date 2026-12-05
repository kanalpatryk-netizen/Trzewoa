import json, math, subprocess, sys, re, numpy as np, soundfile as sf
from PIL import Image, ImageDraw, ImageFont
from words import parse
import os
S=os.path.dirname(os.path.abspath(__file__))
VD=sys.argv[1]; OUT=sys.argv[2]
segs=json.load(open(f"{S}/script.json")); durs=json.load(open(f"{VD}/durs.json"))
W,H,FPS=1080,1920,30
LEAD=0.4; GAP=0.3; TAIL=1.0
starts=[]; t=LEAD
for d in durs: starts.append(t); t+=d+GAP
TOTAL=t-GAP+TAIL; print("total",round(TOTAL,2))
# ---------------- audio
SR=sf.info(f"{VD}/seg00.wav").samplerate; N=int(TOTAL*SR)
voice=np.zeros(N,np.float32); wavs=[]
for i,st in enumerate(starts):
    x,_=sf.read(f"{VD}/seg{i:02d}.wav",dtype="float32"); wavs.append(x); a=int(st*SR); voice[a:a+len(x)]+=x
voice*=0.9/(np.abs(voice).max()+1e-9)
rng=np.random.default_rng(7); BPM=88; BEAT=60/BPM; mus=np.zeros(N,np.float32)
def put(sig,t0,g=1.0):
    a=int(t0*SR); b=min(N,a+len(sig))
    if a<N: mus[a:b]+=g*sig[:b-a]
tt=np.arange(int(0.45*SR))/SR; kick=np.sin(2*np.pi*(45+90*np.exp(-tt*30))*tt)*np.exp(-tt*7)
ts=np.arange(int(0.25*SR))/SR; snare=(rng.standard_normal(len(ts))*0.7+np.sin(2*np.pi*190*ts)*0.5)*np.exp(-ts*18)
th=np.arange(int(0.05*SR))/SR; hat=np.diff(rng.standard_normal(len(th)+1))*np.exp(-th*90)*0.35
chords=[[57,60,64],[53,57,60],[55,59,62],[52,55,59]]
mtof=lambda m:440*2**((m-69)/12); BAR=4*BEAT
for b in range(int(TOTAL/BAR)+1):
    t0=b*BAR
    for k in (0,2.5): put(kick,t0+k*BEAT,0.9)
    for k in (1,3): put(snare,t0+k*BEAT,0.5)
    for k in range(8): put(hat,t0+k*BEAT/2+(0.03 if k%2 else 0),0.6 if k%2 else 0.9)
    ch=chords[b%4]; tp=np.arange(int(BAR*SR))/SR
    pad=sum(np.sin(2*np.pi*mtof(m)*tp+0.3*np.sin(2*np.pi*0.5*tp)) for m in ch)/3*np.minimum(1,tp*4)*np.minimum(1,(BAR-tp)*4)*0.12
    bass=np.sin(2*np.pi*mtof(ch[0]-24)*tp)*np.exp(-(tp%(2*BEAT))*2.5)*0.35
    put(pad+bass,t0)
mus=np.convolve(mus,np.ones(6)/6,mode="same").astype(np.float32); mus/=np.abs(mus).max()+1e-9
k=int(0.15*SR); env=np.convolve(np.abs(voice),np.ones(k)/k,mode="same")
duck=np.where(env>0.02,0.15,0.3); k=int(0.2*SR); duck=np.convolve(duck,np.ones(k)/k,mode="same")
n=np.arange(N); fade=np.minimum(1,np.minimum(n/(0.3*SR),(N-n)/(1.0*SR)))
mix=voice+mus*duck*fade; mix*=0.95/np.abs(mix).max()
sf.write(f"{S}/mix.wav",mix,SR)
COMP="acompressor=threshold=-20dB:ratio=3:attack=5:release=90:makeup=2,alimiter=limit=0.84:level=false"
r=subprocess.run(["ffmpeg","-hide_banner","-i",f"{S}/mix.wav","-af",COMP+",loudnorm=I=-14:TP=-1.5:LRA=11:print_format=json","-f","null","-"],capture_output=True,text=True).stderr
m=json.loads(r[r.rindex("{"):r.rindex("}")+1])
subprocess.run(["ffmpeg","-y","-loglevel","error","-i",f"{S}/mix.wav","-af",
  COMP+f",loudnorm=I=-14:TP=-1.5:LRA=11:measured_I={m['input_i']}:measured_TP={m['input_tp']}:measured_LRA={m['input_lra']}:measured_thresh={m['input_thresh']}:offset={m['target_offset']}:linear=true",
  "-ar","48000",f"{S}/mix_ln.wav"],check=True)
# ---------------- caption timing (pauses in speech -> phrase boundaries)
def word_times(i):
    x=wavs[i]; d=len(x)/SR; hop=int(0.01*SR)
    rms=np.sqrt(np.convolve(x**2,np.ones(hop)/hop,mode="same")[::hop]); thr=rms.max()*0.03
    sil=[]; run=None
    for j,v in enumerate(rms):
        if v<thr: run=j if run is None else run
        else:
            if run is not None and j-run>=8 and run>0: sil.append((run*0.01,j*0.01))
            run=None
    ws=parse(segs[i]["text"]); L=[len(s)+1 for _,s in ws]; cum=np.concatenate([[0],np.cumsum(L)]); tot=cum[-1]
    bidx=[j for j,(_,s) in enumerate(ws[:-1]) if re.search(r"[,.;:?!]”?$",s)]
    # boundaries: match each to nearest unused silence after previous, near proportional time
    bounds=[]; last=0.0
    for j in bidx:
        exp=d*cum[j+1]/tot
        cand=[s for s in sil if s[0]>last and abs((s[0]+s[1])/2-exp)<0.9]
        if cand:
            s=min(cand,key=lambda s:abs((s[0]+s[1])/2-exp)); bounds.append((j,s[0],s[1])); last=s[1]
    # phrases
    times=[None]*len(ws); edges=[(-1,0.0,0.0)]+bounds+[(len(ws)-1,d,d)]
    for (ja,_,ta),(jb,tb,_) in zip(edges[:-1],edges[1:]):
        idx=list(range(ja+1,jb+1)); ln=[L[q] for q in idx]; c=np.concatenate([[0],np.cumsum(ln)])
        for q,cc in zip(idx,c[:-1]): times[q]=ta+(tb-ta)*cc/c[-1]
    return ws,times,len(bounds),len(bidx)
SINGLE={"w","z","o","a","i","u","we","ze"}
caps=[]  # (t_start, t_end, [(word, t_word)])
for i,st in enumerate(starts):
    ws,times,nb,nexp=word_times(i); print(f"seg{i}: matched {nb}/{nexp} pauses")
    # units: short quoted titles stay together; single-letter words glue to the next word
    toks=[(w,st+tw) for (w,_),tw in zip(ws,times)]
    units=[]; pend=[]; q=0
    while q<len(toks):
        w=toks[q][0]
        if w.lstrip("„").lower() in SINGLE and w.startswith("„")==False:
            pend.append(toks[q]); q+=1; continue
        if w.startswith("„") and "”" not in w:
            r=q
            while r<len(toks) and "”" not in toks[r][0]: r+=1
            grp=toks[q:r+1]
            if sum(len(x)+1 for x,_ in grp)<=24:
                units.append(pend+grp); pend=[]; q=r+1; continue
        units.append(pend+[toks[q]]); pend=[]; q+=1
    if pend: units.append(pend)
    chunks=[]; cur=[]
    def ulen(u): return sum(len(w)+1 for w,_ in u)
    for u in units:
        if cur and sum(ulen(x) for x in cur)+ulen(u)>18: chunks.append(cur); cur=[]
        cur.append(u)
        if re.search(r"[,.;:?!]”?$",u[-1][0]): chunks.append(cur); cur=[]
    if cur: chunks.append(cur)
    for c in chunks: caps.append([c[0][0][1],None,c,st+durs[i]])
for j in range(len(caps)): caps[j][1]=min(caps[j+1][0] if j+1<len(caps) else TOTAL, caps[j][3]+0.15)
# ---------------- visuals
F="/usr/share/fonts/opentype/inter/"
_fc={}
def font(name,size):
    key=(name,int(size))
    if key not in _fc: _fc[key]=ImageFont.truetype(F+name,int(size))
    return _fc[key]
BLACK="InterDisplay-Black.otf"
YEL=(255,214,0); RED=(255,64,52); WHITE=(255,255,255)
def ease(x): x=max(0,min(1,x)); return 1-(1-x)**3
yy,xx=np.mgrid[0:H,0:W].astype(np.float32)
grains=[(rng.standard_normal((H//2,W//2))*4.5).astype(np.float32) for _ in range(4)]
HUES=[(30,12,60),(70,12,30),(10,35,75),(70,40,6),(10,60,40),(65,12,60),(30,12,60)]
def background(t,idx,local):
    hue=np.array(HUES[idx],np.float32)
    if local<0.3 and idx>0: hue=np.array(HUES[idx-1])*(1-ease(local/0.3))+hue*ease(local/0.3)
    pulse=1+0.18*math.exp(-((t%BEAT))*7)
    cx=W*(0.5+0.32*math.sin(t*0.4)); cy=H*(0.33+0.12*math.cos(t*0.3))
    glow=np.clip(1-np.sqrt((xx-cx)**2+(yy-cy)**2)/1350,0,1)**2*pulse
    img=8+glow[...,None]*hue[None,None,:]*1.9
    img+=np.kron(grains[int(t*4)%4],np.ones((2,2),np.float32))[...,None]
    return Image.fromarray(np.clip(img,0,255).astype(np.uint8)).convert("RGBA")
def fit(text,name,size,maxw,d):
    while size>40 and d.textlength(text,font=font(name,size))>maxw: size-=2
    return font(name,size),size
CAPW=820; CAPY=1320
proc=subprocess.Popen(["ffmpeg","-y","-loglevel","error","-f","rawvideo","-pix_fmt","rgb24","-s",f"{W}x{H}","-r",str(FPS),"-i","-",
  "-i",f"{S}/mix_ln.wav","-c:v","libx264","-preset","slow","-crf","21","-maxrate","12M","-bufsize","24M","-pix_fmt","yuv420p",
  "-c:a","aac","-b:a","192k","-shortest","-movflags","+faststart",OUT],stdin=subprocess.PIPE)
for f in range(int(TOTAL*FPS)):
    t=f/FPS
    idx=max([i for i,st in enumerate(starts) if st-0.2<=t] or [0]); local=t-(starts[idx]-0.2)
    im=background(t,idx,local); ov=Image.new("RGBA",(W,H),(0,0,0,0)); d=ImageDraw.Draw(ov)
    # header + progress
    d.text((W//2,250),"CIEKAWOSTKI  •  POLSKI RAP",font=font("Inter-Bold.otf",32),fill=(255,255,255,190),anchor="mm")
    d.rounded_rectangle([220,288,860,296],radius=4,fill=(255,255,255,50))
    d.rounded_rectangle([220,288,220+int(640*min(1,t/TOTAL)),296],radius=4,fill=YEL+(255,))
    s=segs[idx]; y=470
    if s["tag"]:
        sc=1+0.3*(1-ease(local/0.25)); a=int(255*ease(local/0.15))
        d.text((W//2,y),s["tag"],font=font(BLACK,170*sc),fill=YEL+(a,),anchor="mm",stroke_width=6,stroke_fill=(0,0,0,a)); y+=175
    else: y+=40
    accent=YEL if s["tag"] else RED
    for li,ln in enumerate(s["title"]):
        la=ease((local-0.07*li)/0.35); a=int(255*la); off=int((1-la)*70)
        fnt,sz=fit(ln,BLACK,112,W-140,d)
        d.text((W//2,y+off),ln,font=fnt,fill=(WHITE if li==0 else accent)+(a,),anchor="mm",stroke_width=5,stroke_fill=(0,0,0,a)); y+=int(sz*1.12)
    y+=28; sa=ease((local-0.35)/0.4)
    if sa>0:
        fs=font("Inter-Bold.otf",46)
        words=s["sub"].split(); line=""; lines=[]
        for w in words:
            tr=(line+" "+w).strip()
            if d.textlength(tr,font=fs)<=W-180: line=tr
            else: lines.append(line); line=w
        lines.append(line)
        # no single-letter word at line end
        for q in range(len(lines)-1):
            parts=lines[q].split()
            if len(parts)>1 and parts[-1].lower() in SINGLE: lines[q]=" ".join(parts[:-1]); lines[q+1]=parts[-1]+" "+lines[q+1]
        for ln in lines: d.text((W//2,y),ln,font=fs,fill=(225,225,225,int(255*sa)),anchor="mm"); y+=58
    # captions with active word
    cur=[c for c in caps if c[0]<=t<c[1]]
    if cur:
        c0,c1,units,_=cur[0]; pa=ease((t-c0)/0.12); fsz=74*(0.86+0.14*pa); fc=font(BLACK,fsz)
        sp=d.textlength(" ",font=fc)
        flat=[tw for u in units for _,tw in u]
        active=max([j for j,tw in enumerate(flat) if tw<=t] or [0])
        # measure units, wrap by units
        U=[]; j=0
        for u in units:
            items=[]
            for w,tw in u: items.append((w.upper(),j,d.textlength(w.upper(),font=fc))); j+=1
            U.append((items,sum(x[2] for x in items)+sp*(len(items)-1)))
        lines=[]; line=[]; lw=0
        U2=[]
        for items,uw in U:
            if uw>CAPW: U2+= [([it],it[2]) for it in items]
            else: U2.append((items,uw))
        for items,uw in U2:
            if line and lw+sp+uw>CAPW: lines.append((line,lw)); line=[]; lw=0
            lw=uw if not line else lw+sp+uw; line.append(items)
        lines.append((line,lw))
        lh=int(fsz*1.3); y0=CAPY-(len(lines)-1)*lh//2; maxw=max(l for _,l in lines)
        d.rounded_rectangle([W//2-maxw/2-30,y0-lh//2-6,W//2+maxw/2+30,y0+(len(lines)-1)*lh+lh//2+2],radius=24,fill=(0,0,0,215))
        for li,(line,lw) in enumerate(lines):
            x=W//2-lw/2
            for items in line:
                for w,jj,ww in items:
                    d.text((x,y0+li*lh),w,font=fc,fill=(YEL if jj==active else WHITE)+(255,),anchor="lm"); x+=ww+sp
    im=Image.alpha_composite(im,ov).convert("RGB")
    proc.stdin.write(im.tobytes())
proc.stdin.close(); proc.wait(); print("done",OUT)

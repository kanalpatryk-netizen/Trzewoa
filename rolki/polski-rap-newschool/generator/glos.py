import sys, json, re, difflib, numpy as np, soundfile as sf, scipy.signal as ss, warnings, sherpa_onnx
warnings.filterwarnings("ignore")
from piper import PiperVoice, SynthesisConfig
from words import say, cap
import os
S=os.path.dirname(os.path.abspath(__file__))
voice=sys.argv[1]; out=sys.argv[2]; ls=float(sys.argv[3]); N=int(sys.argv[4])
A=f"{S}/asr/sherpa-onnx-whisper-turbo"
rec=sherpa_onnx.OfflineRecognizer.from_whisper(encoder=f"{A}/turbo-encoder.int8.onnx",decoder=f"{A}/turbo-decoder.int8.onnx",tokens=f"{A}/turbo-tokens.txt",language="pl",num_threads=4)
v=PiperVoice.load(f"{S}/models/vits-piper-pl_PL-{voice}/pl_PL-{voice}.onnx"); sr=v.config.sample_rate
cfg=SynthesisConfig(length_scale=ls,noise_scale=0.667,noise_w_scale=0.8)
def norm(t): return re.sub(r"[^a-ząćęłńóśźż0-9 ]"," ",t.lower()).split()
def asr(x):
    y=np.concatenate([np.zeros(sr//4,np.float32),x,np.zeros(sr//4,np.float32)])
    y=ss.resample_poly(y,16000,sr).astype(np.float32)
    st=rec.create_stream(); st.set_option("max_tokens_per_second","20"); st.accept_waveform(16000,y); rec.decode_stream(st); return st.result.text.strip()
segs=json.load(open(f"{S}/script.json")); tot=0
import os
only=[int(q) for q in sys.argv[5].split(",")] if len(sys.argv)>5 else list(range(len(segs)))
meta=json.load(open(f"{out}/durs.json")) if os.path.exists(f"{out}/durs.json") else [0]*len(segs)
for i,s in enumerate(segs):
    if i not in only: continue
    best=None
    for k in range(N):
        x=np.concatenate([c.audio_float_array for c in v.synthesize(say(s["text"]),syn_config=cfg)])
        nz=np.where(np.abs(x)>0.004)[0]; x=x[max(0,nz[0]-int(0.06*sr)):min(len(x),nz[-1]+int(0.08*sr))]
        h=asr(x)
        r=max(difflib.SequenceMatcher(None,norm(cap(s["text"])),norm(h)).ratio(),difflib.SequenceMatcher(None,norm(say(s["text"])),norm(h)).ratio())
        if best is None or r>best[0]: best=(r,x,h)
    r,x,h=best; tot+=r
    sf.write(f"{out}/seg{i:02d}.wav",x,sr); meta[i]=round(len(x)/sr,3); print(f"seg{i} {r:.2f} {len(x)/sr:.2f}s | {h}",flush=True)
json.dump(meta,open(f"{out}/durs.json","w")); print(voice,"MEAN",round(tot/len(only),3),"SUM",round(sum(meta),2))

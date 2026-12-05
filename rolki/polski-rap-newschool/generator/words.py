import re
TOK=re.compile(r'([^\s{]+)\{([^}]*)\}|(\S+)')
def parse(text):
    """list of (cap_word, say_word)"""
    out=[]
    for m in TOK.finditer(text):
        if m.group(3): out.append((m.group(3),m.group(3)))
        else: out.append((m.group(1),m.group(2)))
    return out
def say(text): return " ".join(s for _,s in parse(text))
def cap(text): return " ".join(c for c,_ in parse(text))

import sys,os,glob
import numpy as np
from PIL import Image, ImageDraw
# usage: pack.py outdir ncols guidedir...
out=sys.argv[1]; NC=int(sys.argv[2]); dirs=sys.argv[3:]
TOTW=1560; GAP=6; COLW=(TOTW-GAP*(NC-1))//NC; MAXH=1900
def trim(im):
    a=np.asarray(im.convert('L'))<200
    h,w=a.shape
    rows=a.sum(1)>3
    ys=np.where(rows)[0]
    if len(ys)==0: return im
    # runs
    runs=[];s=ys[0];p=ys[0]
    for y in ys[1:]:
        if y!=p+1: runs.append((s,p)); s=y
        p=y
    runs.append((s,p))
    while len(runs)>1 and runs[-1][1]-runs[-1][0]<=2 and runs[-1][0]>0.85*h: runs.pop()
    while len(runs)>1 and runs[0][1]-runs[0][0]<=2 and runs[0][1]<0.1*h: runs.pop(0)
    top,bot=runs[0][0],runs[-1][1]
    cols=np.where(a[top:bot+1].sum(0)>1)[0]
    l,r=(cols[0],cols[-1]) if len(cols) else (0,w-1)
    return im.crop((max(0,l-4),max(0,top-4),min(w,r+5),min(h,bot+5)))
tiles=[]
for d in dirs:
    g=os.path.basename(d.rstrip('/')).split('_')[0]
    fs=sorted(glob.glob(os.path.join(d,'p*.jpg'))+glob.glob(os.path.join(d,'p*.png')))
    for f in fs:
        im=trim(Image.open(f).convert('RGB'))
        s=min(1.0,COLW/im.width) if im.width<COLW else COLW/im.width
        nw=int(im.width*s); im=im.resize((nw,max(1,int(im.height*s))),Image.LANCZOS)
        lab=f"{g} {os.path.splitext(os.path.basename(f))[0]}"
        t=Image.new('RGB',(COLW,im.height+12),'white'); t.paste(im,(0,12))
        ImageDraw.Draw(t).text((2,0),lab,fill=(220,0,0))
        while t.height>MAXH:
            tiles.append(t.crop((0,0,COLW,MAXH))); t=t.crop((0,MAXH-40,COLW,t.height))
        tiles.append(t)
sheets=[]
def new(): return {'cols':[[] for _ in range(NC)],'h':[0]*NC}
cur=new()
for t in tiles:
    order=sorted(range(NC),key=lambda c:cur['h'][c])
    placed=False
    for c in order:
        if cur['h'][c]+t.height<=MAXH: cur['cols'][c].append(t); cur['h'][c]+=t.height+GAP; placed=True; break
    if not placed:
        sheets.append(cur); cur=new(); cur['cols'][0].append(t); cur['h'][0]+=t.height+GAP
sheets.append(cur)
os.makedirs(out,exist_ok=True); paths=[]
for i,s in enumerate(sheets):
    H=max(s['h']); can=Image.new('RGB',(COLW*NC+GAP*(NC-1),max(H,10)),(225,225,225))
    for c in range(NC):
        y=0
        for t in s['cols'][c]: can.paste(t,(c*(COLW+GAP),y)); y+=t.height+GAP
    p=os.path.join(out,f"s{i+1:03d}.jpg"); can.save(p,quality=85); paths.append(p)
print(len(tiles),'tiles ->',len(paths),'sheets')

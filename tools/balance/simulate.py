"""Balance simulation of the whole game: python tools/balance/simulate.py

Reads the upgrades from UpgradeTable.cs. Floors and boxes are copied from the assets in BASE and BOX,
the wishes, the shelf, the floor events and the giant gift from ExtrasData.cs in EXTRAS.
"""
import re,random,math,os
def read_table():
    src=open(os.path.dirname(os.path.abspath(__file__))+'/../../Assets/_Project/Scripts/Editor/UpgradeTable.cs',encoding='utf-8').read()
    table=[]
    for chunk in src.split('new Offer(')[1:]:
        m=re.match(r'"(\w+)", (null|"\w+"), (\d+), UpgradeBranch\.\w+, -?\d+, -?\d+,\s*StatId\.(\w+), StatChange\.(\w+), "[^"]*", ([\d.]+)f',chunk)
        levels=re.findall(r'L\((\d), ([\d.e+]+)d, ([\d.]+)f\)',chunk)
        table.append(dict(id=m[1],parent=None if m[2]=='null' else m[2].strip('"'),pl=int(m[3]),stat=m[4],mode=m[5],
            vals=[float(m[6])]+[float(v) for _,_,v in levels],floors=[int(f) for f,_,_ in levels],costs=[float(c) for _,c,_ in levels]))
    return table
BASE=[dict(n=1200,v=1,t=1),dict(n=3000,v=2,t=5),dict(n=6000,v=4.4,t=20),dict(n=9000,v=9.8,t=90),dict(n=10000,v=23,t=400)]
# strokes, mean value, weight, first floor, kind
BOX=[('small',6,1.54,70,1),('ribboned',8,4.7,23,1),('giant',14,20,5,1),('star',6,14.5,1,1),('blast',10,8,1,1),('matryoshka',12,28.75,1.2,2),('locked',5,47.5,1,3),('runner',6,30,1,4)]
ONE={'Reach','WalkSpeed','ComboPower','ToyValue','GoldenToyPower','LoadBonus','ElfValue','StormPower','StoveSeconds','StovePower','GiantPower'}
# (targets, how many average toys of Joy each pays) of the floor event.
EXTRAS=[(8,25),(7,25),(6,35),(0,0),(10,25)]
# Seconds to pick up one ball of paper (the button held, the eye sweeping), and to walk to the stove.
PICK,STOVE=.2,3
def run(seed=1,lag=0.0,idle=0.0,brk=0.0,slot=0.0,clicks=5,F=BASE,up=None,look=40,stop=None,extras=.7):
    """extras: how much of the wishes and events the player uses, 0 = the game without them
    lag: extra s per box; idle: share of extra time in which only elves work; brk: chance per box that the combo dies"""
    up=up or read_table();r=random.Random(seed);D={n['id']:n for n in up};IDS=[n['id'] for n in up if n['stat']!='SlotPower'];L={i:0 for i in IDS};S={}
    def calc():
        b={};a={};m={}
        for i in IDS:
            n=D[i];s=n['stat'];v=n['vals'][L[i]]
            if n['mode']=='Set': b[s]=v
            elif n['mode']=='Add': a[s]=a.get(s,0)+v
            else: m[s]=m.get(s,1)*v
        for s in {D[i]['stat'] for i in IDS}: S[s]=(b.get(s,1 if s in ONE else 0)+a.get(s,0))*m.get(s,1)
        if 'stove' in boost: S['GrinderPower']*=1+.5*S['StovePower'];S['GrinderSeconds']*=.75
        if 'eventall' in boost: S['ToyValue']*=2
        if 'eventmiss' in boost: S['ToyValue']*=.7
        if 'boiler' in boost: S['GrinderPower']*=2;S['GrinderSeconds']*=.5
        S['ToyValue']*=1+.01*found+.02*gold
    boost={};found=gold=golds=0.;nextwish=90;nextevent=120
    calc();t=joy=gn=gv=gfree=bagn=bagv=combo=elfacc=0.;storm=-1;lastbuy=lasttrip=lastlook=0;gaps=[];rows=[]
    cost=lambda i:D[i]['costs'][L[i]]
    hand=elf=bl=paper=0
    def pay():
        nonlocal gn,gv,gfree,joy
        if gn>=20 and gfree<=t:
            joy+=gv*S['GrinderPower']*(1+.004*S['LoadBonus']*max(0,gn-20))*(1-slot);gn=0;gv=0;gfree=t+S['GrinderSeconds']
    for fi,f in enumerate(F,1):
        t0=t;left=f['n'];b0=sum(L.values());h0=hand
        bx=[b for b in BOX if b[4]<=fi];w=[b[3] for b in bx];avg=sum(b[2]*b[3] for b in bx)/sum(w)
        tv=lambda:f['v']*S['ToyValue']*(3*S['StormPower'] if t<storm else 1)
        def elves(dt):
            nonlocal elfacc,left,gn,gv,elf
            if S['ElfSeconds']:
                elfacc+=dt*S['ElfCount']/max(S['ElfSeconds'],2.5);k=min(int(elfacc),left);elfacc-=int(elfacc);left-=k;elf+=k;gn+=k;gv+=k*avg*tv()*S['ElfValue']
        while left>0:
            nm,s,val,_,_=r.choices(bx,w)[0]
            n=max(1,math.ceil(s*f['t']/S['StrokePower']-.001));hold=S['HoldRate']
            dt=(.12 if hold else .4)+S['FetchSeconds']+(n-1)/max(clicks,hold)+(.25 if S['AutoCollect'] or hold else .45)+lag
            dt*=1+idle;t+=dt;left-=1;hand+=1;combo=0 if r.random()<brk else combo+1
            if nm=='star' or r.random()*100<S['StormChance']: storm=t+20+S['StormSeconds']
            m=5 if combo>=100 else 3 if combo>=50 else 2 if combo>=25 else 1.5 if combo>=10 else 1
            m=1+(m-1)*S['ComboPower'];g=10*S['GoldenToyPower'] if r.random()*100<S['GoldenToyChance'] else 1
            golds+=g>1
            if S['SweeperSpeed'] and extras:
                # The sweeper elf burns the paper as it comes.
                long=S['StoveSeconds'];boost['stove']=min(t+240*long,max(boost.get('stove',t),t)+2*long*extras)
            else: paper+=1
            bagn+=1;bagv+=val*m*g*tv()
            k=(2+S['BlastSize'] if r.random()*100<S['BlastChance'] else 0)+(6+S['BlastSize'] if nm=='blast' else 0)
            k=min(int(k),left);left-=k;bl+=k;gn+=k;gv+=k*avg*tv()
            if r.random()*100<S['LuckyChance']: gn+=1;gv+=val*tv()
            if left>0 and r.random()*100<S['TwinChance']: left-=1;gn+=1;gv+=avg*tv()
            elves(dt);pay()
            if extras:
                found=35*(1-math.exp(-hand/150));gold=35*(1-math.exp(-golds/60))
                count,worth=EXTRAS[fi-1];toys=avg*tv()*S['GrinderPower']*(1-slot)
                if t>nextwish:
                    nextwish=t+150/extras;t+=3;joy+=200*toys
                if t>nextevent:
                    nextevent=t+235
                    if count:
                        # Every catch pays at once; all of them double the toys for a minute, a miss costs 30 % for 45 s.
                        t+=25*extras;joy+=count*extras*worth*toys
                        if r.random()<extras*.7: boost['eventall']=t+60
                        else: boost['eventmiss']=t+45
                    else: boost['boiler']=t+40
                for c in [c for c in boost if boost[c]<t]: del boost[c]
                calc()
            # With the belt a full bag empties by itself: no walk, no broken combo.
            belt=S['ConveyorRate'] and bagn>=S['BagCapacity'] and left>0 and not (extras and paper>=S['SackCapacity'])
            if bagn>=S['BagCapacity'] or (t-lasttrip>150 and bagn>=60 and not S['ConveyorRate']) or left<=0 or (extras and paper>=S['SackCapacity']):
                if extras and paper:
                    # Pick up every ball, walk to the stove, burn it all.
                    # The magnet brings the balls around the picked one; a full sack needs its own walk to the stove.
                    trips=math.ceil(paper/S['SackCapacity']);long=S['StoveSeconds']
                    t+=0 if S['SweeperSpeed'] else (paper*PICK/(1+S['TrashSweep'])+STOVE*trips)*extras
                    boost['stove']=min(t+240*long,max(boost.get('stove',t),t)+paper*2*long*extras);paper=0;calc()
                lasttrip=t;ts=t;tr=bagn/S['ConveyorRate'] if belt else (5/S['WalkSpeed']+(1.2 if S['AutoFeed'] else 2)+min(5,bagn*.04))*(1+idle);t+=0 if belt else tr;combo=combo if belt else int(combo*max(0,1-max(0,tr-6-S['ComboSeconds'])/4))
                while bagn>0:
                    k=min(bagn,max(0,int(S['GrinderCapacity'])-gn))
                    if k<=0:
                        t=max(t,gfree);pay()
                        if gn>=S['GrinderCapacity']: t=gfree+.01
                        continue
                    gv+=bagv*k/bagn;bagv-=bagv*k/bagn;bagn-=k;gn+=k;pay()
                t=t if belt else max(t,min(t+1.5,gfree));elves(t-ts)
            if t-lastlook>look or left<=0 or lasttrip>lastlook:
                lastlook=t
                while 1:
                    av=[i for i in IDS if L[i]<len(D[i]['vals'])-1 and D[i]['floors'][L[i]]<=fi and (D[i]['parent'] is None or L[D[i]['parent']]>=D[i]['pl']) and cost(i)<=joy]
                    if not av: break
                    i=min(av,key=cost);joy-=cost(i);L[i]+=1;calc();t+=2.5;gaps.append((t-lastbuy,fi));lastbuy=t
            if stop and (fi,)==stop[:1] and left<=stop[1]: return t/60,sum(L.values()),joy,{i:v for i,v in L.items()}
        if extras:
            # The giant gift: 60 toys worth 5 each.
            t+=max(90/max(clicks,1/.13)/1.5/S['GiantPower'],24*.13)+12;joy+=300*avg*tv()*S['GrinderPower']
        rows.append((round((t-t0)/60,1),sum(L.values())-b0,f"{joy:.1e}",round(100*(hand-h0)/f['n'])))
    return t/60,sum(L.values()),round(max(g for g,_ in gaps)/60,1),rows

if __name__=='__main__':
    # The measured player was fitted to a real save (2026-12-04, docs/tasks/019-ekonomi.md).
    for name,player in (('measured',(.2,0,.05,.1)),('perfect',(0,0,0,0)),('slow',(.5,.2,.1,0))):
        for seed in (1,2,3):
            total,levels,gap,floors=run(seed,*player)
            print(f"{name}: {total:.0f} min, {levels} levels, longest wait {gap} min, floors",[x[0] for x in floors])

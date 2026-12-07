import simulate as s,sys
base=s.read_table()
new=['lucky','twin','giant_power','auto_feed','conveyor','sweeper']
for drop in [new]+[[x] for x in new]+[[]]:
    up=[dict(n) for n in base]
    for n in up:
        if n['id'] in drop: n['costs']=[1e40]*len(n['costs'])
    r=s.run(1,.2,0,.05,.1,up=up)
    print(drop if len(drop)<6 else 'none-new', round(r[0]), r[2], [x[0] for x in r[3]])

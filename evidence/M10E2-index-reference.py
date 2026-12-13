"""Independent Python reference for E2 range decomposition, not C# execution."""
import random
from functools import reduce
B=256
rng=random.Random(4129)
EMPTY=(0,-1,-1,-1,-1,0,False)
checks=0
for n in (0,1,255,256,257,511,512,513,1025,4099):
    timestamps=[i*3+(500 if i>=n//2 else 0) for i in range(n)]
    values=[rng.randrange(-50,51) for _ in range(n)]
    qualities=[rng.randrange(4) for _ in range(n)]
    breaks=[i==0 or qualities[i]>=2 or qualities[i-1]>=2 or timestamps[i]-timestamps[i-1]>10 for i in range(n)]
    def scan(a,b):
        indices=[i for i in range(a,b) if qualities[i]<2]
        return (b-a,indices[0] if indices else -1,indices[-1] if indices else -1,
                min(indices,key=lambda i:values[i],default=-1),max(indices,key=lambda i:values[i],default=-1),
                reduce(int.__or__,(1<<qualities[i] for i in range(a,b)),0),any(breaks[a:b]))
    def merge(a,b):
        if not a[0]: return b
        if not b[0]: return a
        mi=[i for i in (a[3],b[3]) if i>=0]; ma=[i for i in (a[4],b[4]) if i>=0]
        return (a[0]+b[0],a[1] if a[1]>=0 else b[1],b[2] if b[2]>=0 else a[2],
                min(mi,key=lambda i:values[i],default=-1),max(ma,key=lambda i:values[i],default=-1),a[5]|b[5],a[6] or b[6])
    levels=[]
    if n:
        levels.append([scan(i,min(i+B,n)) for i in range(0,n,B)])
        while len(levels[-1])>1:
            prev=levels[-1]
            levels.append([merge(prev[i],prev[i+1]) if i+1<len(prev) else prev[i] for i in range(0,len(prev),2)])
    def query(a,b):
        if a==b:return EMPTY
        cursor=a; result=EMPTY
        left_end=min(b,((cursor+B-1)//B)*B)
        if left_end>cursor: result=scan(cursor,left_end);cursor=left_end
        full_end=b//B;block=cursor//B
        while cursor+B<=b:
            level=0
            while level+1<len(levels):
                size=1<<(level+1)
                if block%size or block+size>full_end:break
                level+=1
            result=merge(result,levels[level][block>>level]);block+=1<<level;cursor=block*B
        if cursor<b:result=merge(result,scan(cursor,b))
        return result
    cases=[(0,n),(0,0),(n,n),(max(0,n-1),n)]
    for _ in range(996):
        a=rng.randrange(n+1);b=rng.randrange(a,n+1);cases.append((a,b))
    for a,b in cases:
        assert query(a,b)==scan(a,b),(n,a,b,query(a,b),scan(a,b))
        checks+=1
print(f'PASS {checks}/{checks} range queries against direct scan; 10 dataset lengths, seed 4129.')
print('Python reference only; C# build, xUnit, memory and latency benchmarks not executed.')

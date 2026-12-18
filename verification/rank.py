import numpy as np
def filter_relations(curves,centers,links,dims):
 n=4*len(curves)
 rows=[]
 def row(*terms):
  a=np.zeros(n)
  for i,s in terms:
   if i>=0:a[i]+=s
  return a
 def accept(a):
  for _ in range(2):
   for r in rows:a-=r*np.dot(r,a)
  norm=np.linalg.norm(a)
  if norm<1e-7:return False
  rows.append(a/norm)
  return True
 def pt(i,k):
  if i==-1:return row()
  j=i//4*4
  if i%4==3:return row((j+k,1))
  assert len(curves[j//4])==4,(i,curves[j//4])
  return row((j+2*(i%4-1)+k,1))
 # Each arc adds two endpoint variables, two centre variables and a radius with two incidence equations.
 n+=4*len(centers)
 arc={}
 for a,i in enumerate(centers):
  arc[i]=4*(len(curves)+a)
 def p(i,k):
  j=i//4*4
  if j in arc and i%4!=3:return row((arc[j]+(i%4-1)*2+k,1))
  return pt(i,k)
 for i,(cx,cy) in centers.items():
  c=curves[i//4]
  for j,(x,y) in enumerate((c[:2],c[-2:])):
   v=np.array([x-cx,y-cy]);v=v/np.linalg.norm(v)
   accept(sum((p(i+j+1,k)-p(i+3,k))*v[k] for k in (0,1))-row((i+2,1)))
 out=[]
 for e in sorted(links,key=lambda v:v[0]!='c'):
  t,i,*args=e;i=int(i)
  if t=='c':
   for k in (0,1):assert accept(p(i,k)-p(args[0],k)),e
  elif t in 'hv':
   k=int(t=='h')
   if not accept(p(i+1,k)-p(i+2,k)):continue
  elif t=='l':
   c=curves[i//4];k=int(c[1]==c[3]);j=args[0]
   if not accept(p(i+1,k)-p(i+2,k)):continue
   if not accept(p(i+1,k)-p(j+1,k)):out.append(('vh'[k],i));continue
  elif t in 'ab':
   k=int(t=='b')
   if not accept(p(i+1,k)+p(i+2,k) if args else p(i,k)):continue
  elif t=='r':
   if not accept(row((i+2,1),(args[0]+2,-1))):continue
  out.append(e)
 ds=[]
 for e in dims:
  t,i,j,*_=e
  if t in 'dr':a=row((i+2,1))
  else:
   k=int(t=='y');a=p(i,k)-p(j,k)
  if accept(a):ds.append(e)
 need=n-sum(len(c)!=4 for c in curves)
 if need!=len(rows):print('Dof',need-len(rows),curves[:3])
 return out,ds

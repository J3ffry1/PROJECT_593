import bpy as b,os,math,random
from math import sin,cos,pi
from mathutils import Vector,Quaternion
from collections import defaultdict
root=os.path.dirname(os.path.abspath(__file__))
dest=root+'/../Assets/P593Avatars/Resources/Elenco/'
b.ops.wm.read_factory_settings(use_empty=True)
sc=b.context.scene
random.seed(593)
names='Jeffry Chepo Enano Dereck Jaden Geraldine'.split()
carbon='151826';black='11111a';white='fff9e9';gold='ffc334';blue='164baf';pink='ed5267';lime='bcf134';jean='426187';navy='17294a';mint='51cee7';red='d92535';silver='b4c5d8'
mats={}
images={}
for key in ['Retratos','Algodon']:
 im=b.data.images.load(os.path.join(dest,key+'.png'));im.pack();images[key]=im
def mat(c):
 if c in mats:return mats[c]
 kind=c[0] if c.startswith(('T','R')) else 'M'
 rgb=c[-6:]
 m=b.data.materials.new(kind+rgb);mats[c]=m
 m.diffuse_color=[(int(rgb[j:j+2],16)/255)**2.2 for j in (0,2,4)]+[1]
 m.use_nodes=True;tree=m.node_tree
 def node(k):return tree.nodes.new('ShaderNode'+k)
 def connect(a,label,z,key):tree.links.new(a.outputs[label],z.inputs[key])
 bs=tree.nodes.get('Principled BSDF')
 bs.inputs['Base Color'].default_value=m.diffuse_color
 bs.inputs['Roughness'].default_value=.64;bs.inputs['Specular IOR Level'].default_value=.27
 if kind in ['T','R']:
  tex=node('TexImage');tex.image=images['Algodon' if kind=='T' else 'Retratos'];tex.location=(-670,260)
  if kind=='R':
   connect(tex,0,bs,'Base Color');bs.inputs['Roughness'].default_value=.67;bs.inputs['Specular IOR Level'].default_value=.12
  else:
   mul=node('MixRGB');mul.location=(-345,285);mul.blend_type='MULTIPLY';mul.inputs[0].default_value=.84
   mul.inputs[1].default_value=m.diffuse_color;connect(tex,0,mul,2);connect(mul,0,bs,'Base Color')
   bs.inputs['Sheen Weight'].default_value=.12
  n=node('TexNoise');n.location=(-670,-115);n.inputs['Scale'].default_value=390 if kind=='R' else 510;n.inputs['Detail'].default_value=2
  bump=node('Bump');bump.location=(-295,-124);bump.inputs['Strength'].default_value=.18 if kind=='T' else .075;bump.inputs['Distance'].default_value=.00055
  connect(n,'Fac',bump,'Height');connect(bump,'Normal',bs,'Normal')
 elif c in [gold,silver,'447292','315778']:
  bs.inputs['Metallic'].default_value=.78;bs.inputs['Roughness'].default_value=.29
 elif c=='111c2b':bs.inputs['Metallic'].default_value=.5;bs.inputs['Roughness'].default_value=.115
 return m
def portrait(i,x,z):
 # control points in pixel space of the two-row diffuse atlas
 xm,ye,yn,ym,yc=[(260,231,326,387,475),(770,224,305,360,464),(1284,229,313,364,475),(264,714,791,850,972),(776,738,817,868,978),(1293,739,821,880,990)][i]
 sy=1.42
 def lerp(y,a,b,x1,x2):return x1+(x2-x1)*(y-a)/(b-a)
 if z>0:y=ye-z*1.35
 elif z>-56:y=lerp(z,-56,0,yn,ye)
 elif z>-92:y=lerp(z,-92,-56,ym,yn)
 else:y=lerp(z,-155,-92,yc,ym)
 y=max(ye-[116,99,87,133,150,151][i],y)
 fac=[1.48,1.46,1.42,1.40,1.39,1.42][i]
 d=abs(x)
 if d>73:d=73+(d-73)*.47
 ux=math.copysign(d,x)*fac
 lim=min(138,141-max(0,-z-70)*.81)
 ux=max(-lim,min(lim,ux))
 return ((xm+ux)/1536,1-y/1024)
steelgray="757f89"
def add(v,f,c,bone=None):
 V,F,C,B=data[slot];n=len(V);V+=v;F.extend([tuple(n+k for k in face) for face in f]);C.extend([c]*len(f));B.extend([bone or joint]*len(v))
def tube(rows,c,n=12,axis=(0,0,1),p=1,bone=None):
 q=Vector((0,0,1)).rotation_difference(Vector(axis).normalized())
 V=[];F=[]
 for k,(x,y,z,w,d) in enumerate(rows):
  for j in range(n):
   a=(j+.5)*2*pi/n
   u=lambda r: math.copysign(abs(r)**p,r)
   V.append(Vector((x,y,z))+q@Vector((w*u(cos(a)),d*u(sin(a)),0)))
   if k:
    i=(k-1)*n+j;l=(k-1)*n+(j+1)%n
    F.append((i,l,l+n,i+n))
 F.extend([tuple(reversed(range(n))),tuple(range(len(V)-n,len(V)))])
 add(V,F,c,bone)
def oval(x,y,z,w,d,h,c,n=10,bone=None):
 tube([(x,y,z+h*sin(t),w*cos(t),d*cos(t)) for t in [-1.43,-.85,-.34,.34,.85,1.43]],c,n,bone=bone)
def rod(a,b1,r,c,end=None,n=8):
 tube([(*a,r,r),(*b1,end or r,end or r)],c,n,Vector(b1)-Vector(a))
def path(points,r,c):
 for a,b1 in zip(points,points[1:]):rod(a,b1,r,c,n=6)
def band(z,w,d,h,c):tube([(0,0,z,w,d),(0,0,z+h,w,d)],c,16,p=.76)
def newrig():
 arm=b.data.armatures.new('Esqueleto');obj=b.data.objects.new('Rig',arm);sc.collection.objects.link(obj);b.context.view_layer.objects.active=obj;obj.select_set(True);b.ops.object.mode_set(mode='EDIT')
 def bone(name,start,end,parent=None):
  a=arm.edit_bones.new(name);a.head=start;a.tail=end
  if parent:a.parent=arm.edit_bones[parent]
 bone('Hips',(0,0,.84),(0,0,.99))
 bone('Spine',(0,0,.99),(0,0,1.2),'Hips')
 bone('Chest',(0,0,1.2),(0,0,1.41),'Spine')
 bone('Neck',(0,0,1.41),(0,0,1.49),'Chest')
 bone('Head',(0,0,1.49),(0,0,1.84),'Neck')
 for s,label in [(-1,'L'),(1,'R')]:
  for title,pts,parent in [('Arm',[(.207*s,0,1.34),(.295*s,0,1.08),(.35*s,-.04,.87),(.35*s,-.06,.76)],'Chest'),('Leg',[(.11*s,0,.91),(.127*s,-.016,.52),(.142*s,0,.115),(.142*s,-.18,.086)],'Hips')]:
   for j,key in enumerate(['Upper'+title,'Lower'+title,'Hand' if title=='Arm' else 'Foot']):
    name=key+label;bone(name,pts[j],pts[j+1],parent);parent=name
 b.ops.object.mode_set(mode='OBJECT');return obj
def build(i,name):
 global slot,joint,data
 data=defaultdict(lambda:([],[],[],[]))
 skin=['bf805f','c78b67','b47653','bc805e','c38b69','c28563'][i]
 hair=['201a20','19171c','211d20','38231f','251c1c','322126'][i]
 tee=['262730',white,navy,blue,navy,pink][i]
 pant=['202330','252633',navy,jean,'527294','e49cbd'][i]
 shoe=[white,white,'c9d1d9',red,white,white][i]
 slot='Face';joint='Head'
 tube([(0,.007,1.37,.124,.087),(0,.007,1.426,.081,.074),(0,.005,1.474,.062,.066),(0,.006,1.53,.066,.073)],skin,28)
 # Head coordinates use a common socket for interchangeable hair.
 H=.000785
 def pt(x,y,z):return (x*H,y*H,1.587+z*H)
 def ball(x,y,z,w,d,h,c,n=12):oval(*pt(x,y,z),w*H,d*H,h*H,c,n)
 def stroke(ps,r,c):path([pt(*a) for a in ps],r*H,c)
 jaw=[1.012,1.035,.98,1.065,.96,.889][i]
 profile=[(-155,16,-112,-78),(-151,38,-129,-41),(-142,57,-136,-4),(-128,75,-133,32),(-102,94,-131,67),(-74,104,-127,90),(-48,113,-123,109),(-22,119,-120,123),(4,120,-118,132),(25,119,-121,138),(48,118,-122,139),(85,117,-113,134),(111,108,-96,123),(136,86,-74,105),(157,57,-47,76),(167,20,-14,33)]
 def dims(z):
  for a,f in zip(profile,profile[1:]):
   if z<=f[0]:
    r=(z-a[0])/(f[0]-a[0]);w,front,back=[u+(v-u)*r for u,v in zip(a[1:],f[1:])]
    return w*(1+(jaw-1)*min(1,max(0,(-z)/90))),front,back
  return 18,-14,33
 def bump(x,z):
  x=abs(x)
  def g(u,v,w,h):return math.exp(-((x-u)/w)**2-((z-v)/h)**2)
  return (4*g(48,-1,32,19)-5*g(47,24,40,12)-11*g(67,-32,34,26)-14*g(0,2,18,48)-20*g(0,-28,15,33)-[24,18,20,21,17,16][i]*g(0,-51,17,13)-15*g(19,-55,11,9)-6*g(0,-82,40,19)-4*g(0,-99,37,6)+3*g(0,-118,42,9)-5*g(0,-139,39,12))
 def fy(x,z):
  w,f,e=dims(z)
  return (e+f)/2-(e-f)/2*max(0,1-abs(x/w)**2.45)**.5+bump(x,z)
 def grid(nx,ny,fn,col):
  vs=[fn(j/nx,k/ny) for k in range(ny+1) for j in range(nx+1)]
  fs=[]
  for k in range(ny):
   for j in range(nx):
    a1=k*(nx+1)+j;fs.append((a1,a1+1,a1+nx+2,a1+nx+1))
  add(vs,fs,col)
 V=[];F=[];N=72
 zs=sorted(set([a[0] for a in profile]+list(range(-148,150,7))))
 for k,z in enumerate(zs):
  w,f,e=dims(z)
  for j in range(N):
   ang=2*pi*j/N;x=w*sin(ang)
   y=fy(x,z) if cos(ang)>0 else (f+e)/2-cos(ang)*(e-f)/2
   V.append(pt(x,y,z))
   if k:
    q=(k-1)*N+j;r=(k-1)*N+(j+1)%N
    F.append((q,r,r+N,q+N))
 F.extend([tuple(reversed(range(N))),tuple(range(len(V)-N,len(V)))])
 add(V,F,'Rffffff')
 shadow=['8e4833','a15d43','80412d','995137','a95f44','9c4f3d'][i]
 for s in [-1,1]:
  ball(s*118,0,-26,18,18,35,skin)
  ball(s*122,-14,-25,10,5,20,shadow)
  ball(s*119,-18,-31,7,4,12,skin)
  if i in (0,5):ball(s*122,-16,-52,6,6,6,gold)
 slot='Hair'
 # Soft hairline and tapered flowing locks
 def cap(u,v):
  t=u*2*pi;edge=4+76*cos(t)+9*cos(2*t)
  z=edge+(168-edge)*v
  w,f,e=dims(z);x=(w+5)*sin(t)
  y=(f+e)/2-(e-f+14)/2*cos(t)
  if cos(t)>0:y=min(y,fy(w*sin(t),z)-4)
  return pt(x,y,z+5)
 grid(40,10,cap,hair)
 shade=['302626','241f21','292123','432a22','312420','402822'][i]
 def lock(a,m,end,r,c):
  A,M,E=Vector(a),Vector(m),Vector(end)
  verts=[];faces=[];normal=Vector((0,-1,0))
  for j in range(9):
   t=j/8;v=A*(1-t)**2+M*2*t*(1-t)+E*t*t
   tangent=((M-A)*(1-t)+(E-M)*t).normalized()
   cross=tangent.cross(normal).normalized()
   normal=cross.cross(tangent).normalized()
   size=r*(.05+.95*(1-t)**.75)*(.8+.4*sin(pi*t))
   for k in range(6):
    theta=k*pi/3
    pos=v+size*(cross*cos(theta)+normal*sin(theta)*.66)
    verts.append(pt(*pos))
    if j:
     a1=(j-1)*6+k;b1=(j-1)*6+(k+1)%6
     faces.append((b1,a1,a1+6,b1+6))
  add(verts,faces,c)
 if i in (0,3):
  for k in range(94):
   t=k*2.4;r=117*(k/94)**.5
   x=r*cos(t);y=r*sin(t)-10;z=174-r*r*.0052+random.uniform(-9,7)
   ball(x,y,z,15,16,16,hair if k%5 else shade,7)
   if k%3==0:lock((x,y,z),(x+31,y-15,z+24),(x-3,y-21,z-9),9,hair)
  for k in range(32):
   x=random.uniform(-105,105);z=random.uniform(60,106)+abs(x)*.12
   lock((x*.83,-75,152),(x+27,-153+.004*x*x,105),(x-7,-127+.004*x*x,z),random.uniform(7,16),hair if k%5 else shade)
 elif i in (1,2):
  for k in range(69):
   x=random.uniform(-110,110);d=abs(x/110)
   lock((x*.77,35,151-34*d*d),(x+random.uniform(-17,17),-119,random.uniform(188,246)-92*d*d if i==2 else 195-67*d*d),(x+random.uniform(-16,16),-128+.004*x*x,random.uniform(43,102) if i==2 else 61+random.random()*11+.0008*x*x),random.uniform(9,17),hair if k%9 else shade)
  if i==2:
   for k in range(36):
    x=random.uniform(-107,107)
    lock((x,5,142),(x+15,-46,184),(x+random.uniform(-66,50),-99,random.uniform(148,208)-.004*x*x),11,hair)
 elif i==5:
  ball(0,108,155,69,76,62,hair,22)
  ball(0,105,118,64,72,28,'814465')
  for sgn in [-1,1]:
   for k in range(33):
    t=k/33
    lock((sgn*3,-96+t*53,104+t*57),(sgn*(198-100*t),-105,80+t*100+random.uniform(-7,7)),(sgn*60,79,112+t*59),10,hair if k%6 else shade)
   for k in range(6):lock((sgn*89,-73,105),(sgn*(120+k),-86,7),(sgn*(104+k*4),-63,-85+k*7),3+k*.6,hair)
 else:
  for k in range(68):
   t=k/55
   lock((96-t*65,-67,67+t*86),(7-t*88,-155+t*121,212+t*19+random.uniform(-9,9)),(-117+t*62,-24+t*139,49+105*t),11,hair if k%7 else shade)
  for k in range(14):
   lock((56+k*2,-96,100),(128,-63,135-k*4),(112,-40,40+k),9,hair)
 slot='Extra'
 if i==0:
  for s in [-1,1]:
   for y,w,h,c in [(-157,56,26,'447292'),(-162,51,21,'111c2b')]:
    tube([(*pt(60*s,y,1),H*w,H*h),(*pt(60*s,y-6,1),H*w,H*h)],c,18,(0,-1,0),.65)
   stroke([(115*s,-157,4),(124*s,-54,7),(123*s,0,7)],6,'315778')
  stroke([(-13,-161,7),(0,-164,10),(13,-161,7)],5,silver)
 joint='Chest'
 if i==0:
  for s in [-1,1]:path([(s*.099,-.065,1.423),(s*.092,-.133,1.37),(s*.072,-.153,1.32),(0,-.163,1.288)],.005,silver)
 if i==5:
  path([(.17,-.14,1.398),(.10,-.164,1.31),(0,-.17,1.18),(-.12,-.16,1.03),(-.159,-.16,.97)],.018,'744683')
  tube([(-.15,-.15,.83,.094,.053),(-.15,-.15,1.025,.094,.053)],'a16cb5',12,p=.32)
  oval(-.15,-.206,.968,.015,.01,.015,gold)
 if i==3:
  oval(.102,-.151,1.297,.034,.014,.032,gold)
  oval(.12,-.155,1.335,.018,.012,.02,gold)
  oval(.124,-.16,1.354,.014,.011,.009,red)
  rod((.13,-.16,1.33),(.151,-.16,1.331),.01,gold,.002)
 if i==1:
  oval(.098,-.15,1.304,.032,.009,.033,gold)
  oval(.098,-.157,1.304,.025,.008,.026,blue)
  rod((.076,-.16,1.345),(.119,-.16,1.345),.006,gold)
 # Garments use shaped cross sections, tension creases and tailored hems.
 def cloth(rows,color,freq,amp,amount=28):
  n=amount;V=[];F=[];B=[]
  for k,(x,y,z,w,d,bn) in enumerate(rows):
   for j in range(n):
    a=2*pi*j/n;u=sin(a);v=-cos(a)
    wav=amp*(.32*sin(a*9+z*15)+.21*sin(a*6-z*19)+.54*sin(z*freq+u*3.8+sin(a*3))+.22*cos(z*freq*1.7-u*4))
    V.append((x+u*(w+wav),y+v*(d+wav),z+.002*sin(a*5+z*3)));B.append(bn)
    if k:
     q=(k-1)*n+j;r=(k-1)*n+(j+1)%n;F.append((q,r,r+n,q+n))
  F.extend([tuple(reversed(range(n))),tuple(range(len(V)-n,len(V)))])
  add(V,F,'T'+color)
  data[slot][3][-len(B):]=B
 slot='Top';joint='Chest'
 jacket=i in [2,3,5]
 X=[(.821,.242,.155),(.832,.243,.156),(.858,.238,.154),(.884,.234,.151),(.897,.227,.142),(.913,.214,.143),(.938,.224,.145),(.961,.231,.154),(.981,.222,.143),(.998,.226,.149),(1.02,.21,.14),(1.044,.216,.14),(1.069,.21,.134),(1.10,.20,.136),(1.13,.194,.131),(1.16,.199,.133),(1.2,.212,.139),(1.25,.224,.144),(1.30,.233,.144),(1.34,.23,.135),(1.37,.218,.114),(1.391,.185,.096),(1.415,.105,.087)]
 size=[1.018,.978,1,.992,1.0,.935][i]
 cloth([(0,0,z,w*(size if z>1.01 else 1),d,'Chest') for z,w,d in X if not jacket or z>=.897],tee,76,.0078,44)
 # neckline, ribbed cuff and hems
 for z in [1.409,1.415,1.42]:
  band(z,.092,.086,.007,'T'+(gold if i==1 and z==1.415 else tee))
 if i==4:cloth([(0,0,z,w+.003,d+.003,"Chest") for z,w,d in X if 1.20<=z<=1.34],red,76,.0078,44)
 if jacket:
  band(.855,.224,.149,.053,'T'+tee)
  for dx in [-.005,.005]:
   path([(dx,-d-.009,z) for z,w,d in X if z>=.897],.003,steelgray)
  rod((0,-.154,1.31),(0,-.154,1.36),.006,silver)
  oval(0,.113,1.351,.172,.080,.088,'T'+tee,18)
  for side in [-1,1]:
   path([(side*.08,-.062,1.415),(side*.076,-.127,1.356),(side*.064,-.155,1.314),(side*.069,-.154,1.18+(side*.016))],.0032,white)
   rod((side*.069,-.154,1.18+(side*.016)),(side*.069,-.154,1.157+(side*.016)),.004,carbon)
   path([(side*.16,-.098,1.108),(side*.126,-.123,1.01),(side*.124,-.127,.975)],.005,'T'+tee)
   if i==2:
    for j in range(3):rod((side*.075,-.153,1.198+j*.018),(side*.182,-.097,1.25+j*.018),.005,lime)
 if i==0:
  for col,digit in enumerate(['acdfg','abcdfg','abcdg']):
   x=.065+.020*col
   for code,(a1,b1,a2,b2) in zip('abcdefg',[(0,2,1,2),(1,2,1,1),(1,1,1,0),(0,0,1,0),(0,1,0,0),(0,2,0,1),(0,1,1,1)]):
    if code in digit:rod((x+.014*a1,-.147,1.248+.016*b1),(x+.014*a2,-.147,1.248+.016*b2),.0019,white)
 for s,L in [(-1,'L'),(1,'R')]:
  slot='Top';joint='UpperArm'+L
  long=jacket
  sleeve=[(1.058,.294,.076),(1.071,.296,.079),(1.10,.291,.078),(1.14,.284,.083),(1.205,.264,.078),(1.249,.25,.08),(1.309,.222,.082),(1.347,.211,.071),(1.367,.184,.062),(1.387,.155,.031)]
  if long:
   sleeve=[(.859,.35,.044),(.889,.346,.047),(.908,.346,.048),(.925,.344,.068),(.943,.341,.069),(.96,.334,.061),(.983,.33,.071),(1.002,.324,.067),(1.022,.312,.078),(1.04,.306,.071)]+sleeve
  cloth([(x*s,min(0,(z-1.08)*.18),z,r,r*1.13,('LowerArm' if z<1.081 else 'UpperArm')+L) for z,x,r in sleeve],tee,140,.0045,22)
  if i in (1,2,3):
   for o in [-.016,0,.016]:
    path([(s*(x+r*.8),o-r*.64,z) for z,x,r in sleeve if z>1.07],.004,navy if i==1 else gold if i==3 else lime)
  slot='Hands';joint='LowerArm'+L
  tube([(s*x,y,z,r,r*1.14) for x,y,z,r in [(.35,-.04,.848,.031),(.349,-.037,.89,.033),(.337,-.03,.94,.037),(.315,-.015,1.01,.048),(.303,0,1.055,.048),(.292,0,1.11,.044)]],skin,16)
  if i==1:
   for j in range(12):oval(s*.35+.036*sin(j*pi/6),-.038+.041*cos(j*pi/6),.879,.009,.009,.009,black,7)
  joint='Hand'+L;flesh=white if i==3 else skin
  tube([(s*.353,-.05,.78,.023,.038),(s*.357,-.05,.802,.028,.046),(s*.356,-.045,.832,.029,.042),(s*.35,-.04,.864,.028,.033)],flesh,14)
  for j in range(4):
   y=-.082+j*.021;h=[.067,.077,.069,.051][j]
   tube([(s*.333,y-.001,.785-h,.006,.006),(s*.339,y,.792-h,.009,.009),(s*.355,y,.788-h*.50,.0105,.010),(s*.359,y,.791,.012,.012)],flesh,8)
  rod((s*.356,-.068,.834),(s*.333,-.099,.798),.017,flesh,.013)
  rod((s*.333,-.099,.798),(s*.321,-.105,.772),.013,flesh,.009)
  oval(s*.321,-.105,.772,.009,.009,.009,flesh,8)
  slot='Pants';joint='UpperLeg'+L
  loose=1.04 if i in [3,4] else .98
  leg=[(.112,.079),(.141,.081),(.155,.095),(.18,.093),(.194,.084),(.215,.089),(.25,.081),(.31,.085),(.38,.09),(.449,.086),(.472,.095),(.497,.086),(.52,.094),(.541,.091),(.57,.093),(.63,.098),(.72,.106),(.78,.103),(.802,.098),(.825,.085),(.846,.079),(.895,.071),(.94,.064)]
  def lx(z):return s*(.142-.044*max(0,z-.154))
  def ly(z):return -.016*math.exp(-((z-.52)/.16)**2)
  cloth([(lx(z),ly(z),z,r*loose,r*1.19,('UpperLeg' if z>=.515 else 'LowerLeg')+L) for z,r in leg],pant,105,.008,28)
  for top in [True,False]:
   joint=('UpperLeg' if top else 'LowerLeg')+L
   path([(lx(z)+s*r*loose,ly(z)-.025,z) for z,r in leg if (z>=.515)==top],.0028,lime if i==2 else 'T'+pant)
  joint='UpperLeg'+L
  if i in [0,1,5]:
   tube([(.215*s,-.016,.593,.018,.074),(.222*s,-.016,.744,.019,.074)],'T'+pant,12,p=.32)
   tube([(.227*s,-.016,.701,.018,.078),(.226*s,-.016,.745,.02,.078)],'T'+pant,12,p=.32)
   for k in [-1,1]:oval(.245*s,-.016+k*.05,.717,.004,.007,.007,steelgray,6)
  slot='Shoes';joint='Foot'+L;x=.142*s
  tube([(x,-.054,.006,.073,.151),(x,-.054,.017,.08,.157),(x,-.054,.041,.081,.158),(x,-.054,.052,.079,.155)],white,20,p=.69)
  tube([(x,-.054,.019,.081,.158),(x,-.054,.024,.082,.158)],'939499',20,p=.7)
  tube([(x,-.054,.049,.077,.152),(x,-.054,.077,.076,.149),(x,-.036,.093,.071,.125),(x,-.003,.128,.067,.084),(x,.004,.144,.067,.076)],shoe,20,p=.74)
  for k in range(5):
   path([(x-.04,-.149+k*.018,.096+k*.009),(x,-.155+k*.018,.099+k*.009),(x+.04,-.149+k*.018,.096+k*.009)],.0036,white if i==3 else silver)
  for sign in [-1,1]:
   path([(x+sign*.068,-.106,.067),(x+sign*.074,-.037,.101),(x+sign*.069,.037,.107)],.0055,white if i==3 else steelgray)
 slot='Pants';joint='Hips';tube([(0,0,.786,.069,.064),(0,0,.812,.172,.104),(0,0,.862,.198,.13),(0,0,.93,.192,.126)],'T'+pant,22,p=.74)
 b.ops.object.select_all(action='DESELECT');rig=newrig()
 for key,(v,f,c,bones) in data.items():
  mesh=b.data.meshes.new(key);mesh.from_pydata(v,[],f);mesh.update();assert not mesh.validate()
  o=b.data.objects.new(key,mesh);sc.collection.objects.link(o);o.parent=rig
  palette=list(dict.fromkeys(c))
  for color in palette:mesh.materials.append(mat(color))
  for poly,color in zip(mesh.polygons,c):poly.material_index=palette.index(color);poly.use_smooth=key not in ["Extra","Shoes"]
  uv=mesh.uv_layers.new(name="UVMap")
  for poly,clr in zip(mesh.polygons,c):
   for li in poly.loop_indices:
    x,y,z=mesh.vertices[mesh.loops[li].vertex_index].co
    if clr[0]=="R":
     a,b1=portrait(i,x/H,(z-1.587)/H)
     if y>0.001:
      a,b1=portrait(i,(1 if x>0 else -1)*90,-38)
     uv.data[li].uv=(a,b1)
    else:uv.data[li].uv=(.49+x*1.31+y*.36,(z-.075)*1.38+x*.41)
  for bn in set(bones):o.vertex_groups.new(name=bn).add([j for j,q in enumerate(bones) if q==bn],1,'REPLACE')
  o.modifiers.new('Deform','ARMATURE').object=rig;o.select_set(True)
 b.ops.export_scene.fbx(filepath=dest+name+'.fbx',use_selection=True,object_types={'MESH','ARMATURE'},add_leaf_bones=False,bake_anim=False,apply_scale_options='FBX_SCALE_UNITS')
 rig.name=name;rig.location.x=(i-2.5)*.952;rig.rotation_euler.z=(2.5-i)*.085
for i,name in enumerate(names):build(i,name)
sc.world=b.data.worlds.new('Estudio');sc.world.color=(.16,.19,.24)
b.ops.mesh.primitive_plane_add(size=300);b.context.object.data.materials.append(mat('253248'))
for loc,col,power in [((-3,-4,5),(1,.90,.80),380),((4,-3,3),(.66,.8,1),178),((0,2,3),(.56,.77,1),345)]:
 b.ops.object.light_add(type='AREA',location=loc);o=b.context.object;o.data.energy=power;o.data.color=col;o.data.shape='DISK';o.data.size=4;o.rotation_euler=(Vector((0,0,1))-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add(location=(0,-8,2.16));cam=b.context.object;cam.rotation_euler=(Vector((0,0,.99))-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=5.89;sc.camera=cam
sc.render.engine='CYCLES';sc.cycles.samples=26;sc.cycles.use_denoising=False
sc.render.resolution_x=2220;sc.render.resolution_y=876;sc.render.resolution_percentage=100
sc.render.filepath=root+'/Elenco.png'
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=root+'/Elenco.blend')
b.ops.render.render(write_still=True)
cam.location=(0,-9,1.62);cam.rotation_euler=(Vector((0,0,1.53))-cam.location).to_track_quat('-Z','Y').to_euler()
for idx,name in enumerate(names):b.data.objects[name].location.x=(idx-2.5)*.56
cam.data.ortho_scale=3.5;sc.render.resolution_x=2320;sc.render.resolution_y=510;sc.cycles.samples=32
sc.render.filepath=root+'/Rostros.png'
b.ops.render.render(write_still=True)

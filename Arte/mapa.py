import bpy as b, math, random, os
from mathutils import Vector
from collections import defaultdict
random.seed(593)
b.ops.wm.read_factory_settings(use_empty=True)
base=os.path.dirname(os.path.abspath(__file__))
scene=b.context.scene
parts=defaultdict(lambda:([],[]))
group='Calle'
def box(x,y,z,w,d,h,c='d3c6ad',solid=True,a=0):
 v,f=parts[(group,solid,c)]
 n=len(v)
 for i,j,k in [(-1,-1,0),(1,-1,0),(1,1,0),(-1,1,0),(-1,-1,1),(1,-1,1),(1,1,1),(-1,1,1)]:
  u=i*w/2;t=j*d/2
  v.append((x+u*math.cos(a)-t*math.sin(a),y+t*math.cos(a)+u*math.sin(a),z+k*h))
 for face in [(3,2,1,0),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]:
  f.append([n+i for i in face])
def trim(*args):box(*args,solid=False)
def cyl(x,y,z,r,h,c,axis='Z',solid=False):
 v,f=parts[(group,solid,c)];n=len(v)
 for k in range(2):
  for i in range(12):
   a=i*math.pi/6;u=r*math.cos(a);t=r*math.sin(a)
   v.append((x+u,y+t,z+k*h) if axis=='Z' else (x+u,y-k*h,z+t))
 f.extend([list(range(n+11,n-1,-1)),list(range(n+12,n+24))])
 for i in range(12):
  j=(i+1)%12;f.append([n+i,n+j,n+12+j,n+12+i])
ink='202e39';steel='425463';gold='ffb928';teal='17787c';blue='306084';red='b65338';white='f3e4c9';wood='9e623e';slate='78858b';lit='ffb65a'
def pot(x,y,z):
 cyl(x,y,z,.24,.42,red)
 cyl(x,y,z+.35,.28,.09,'d47a52')
 for i in range(7):
  a=i*2.4
  trim(x+.17*math.cos(a),y+.17*math.sin(a),z+.42,.18,.18,random.uniform(.18,.65),random.choice(['457355','748949','34906b']))
def crate(x,y,z=0):
 box(x,y,z,1.15,1.1,1.1,wood)
 for h in [.07,.91]:
  trim(x,y,z+h,1.2,1.16,.13,'d49c63')
 for i in range(5):trim(x-.48+i*.24,y-.56,z,.028,.02,1,'6c4534')
box(0,0,-.34,38,32,.34,'9d9a91')
trim(0,-11.95,.005,38,8,.012,'485461')
for x in range(-18,19,4): trim(x,-12,.019,1.95,.11,.012,'e6d7ad')
for y in [-8,-15.7]:
 for i in range(38):trim(i-18.5,y,.02,.99,.24,.04,gold if i%2 else ink)
for i in range(38):trim(i-18.5,-7,.01,.975,1.7,.025,'bcbab2')
for i in range(7):trim(3+i*.68,-12,.032,.4,6,.01,white)
for y in [-16,16]:box(0,y,0,38,.28,1.6,slate)
for x in [-19,19]:box(x,0,0,.28,32,2.4,slate)
for x in range(-18,19,3):
 box(x,15.85,0,.34,.4,2.6,steel)
 trim(x,15.85,2.6,.48,.5,.12,white)
box(0,15.95,1.6,38,.27,.82,'ba8064')
def stairs(x,y,base,dy,w=2):
 for i in range(18):box(x,y+dy*(i+.5)*.32,base,w,.32,(i+1)/6,'b6b4ac')
def bars(x,y,z,w,col):
 box(x,y,z+.96,w,.09,.09,col)
 for i in range(int(w/.36)+1):trim(x-w/2+i*w/int(w/.36),y,z,.047,.05,1,col)
def house(x,A):
 global group
 group='CasaA' if A else 'CasaB'
 c=red if A else 'e1d0af';accent=teal if A else blue
 for k in range(2):
  z=k*3
  box(x,1,z-.16,11,10,.16,'b38e71')
  for dx in [-5.4,5.4]:
   for yy,d in [(-2,4),(4,4)]:box(x+dx,yy,z,.2,d,3,c)
   box(x+dx,1,z+2.25,.2,2,.75,c)
   if k:box(x+dx,1,z,.2,2,1,c)
  for y in [-3.9,5.9]:
   for dx,w in [(-4.9,1.2),(-1.55,1.3),(1.55,1.3),(4.9,1.2)]:box(x+dx,y,z,w,.2,3,c)
   box(x,y,z+2.32,11,.2,.68,c)
   for dx in [-3.25,3.25]:
    xx=x+dx
    box(xx,y,z,2.1,.2,.88,c)
    trim(xx,y,z+.85,2.34,.39,.09,white)
    for i in [-1,0,1]:trim(xx+i*1.04,y,z+.9,.06,.19,1.43,accent)
    trim(xx,y,z+1.89,2.2,.18,.06,accent)
    trim(xx,y,z+2.3,2.4,.46,.11,accent)
   for sign in [-1,1]: trim(x+sign*.91,y,z,.09,.27,2.32,accent)
   trim(x,y,z+2.31,2,.29,.12,accent)
   trim(x,y,z+2.64,.48,.32,.15,lit)
   if k and y<0 and A:bars(x,-4,z,1.82,ink)
  for dx in [-2.45,2.45]:
   for yy,d in [(-2.55,2.9),(3.55,4.9)]:box(x+dx,yy,z,.16,d,2.86,'dec6a4')
   box(x+dx,0,z+2.32,.16,2.2,.6,'dec6a4')
  for dx in [-4,4]:
   box(x+dx,4.8,z,2.35,1.25,.7,accent)
   trim(x+dx,4.8,z+.7,2.4,1.3,.09,white)
   trim(x+dx,5.2,z+.78,2.1,.3,.27,'d7a161')
   box(x+dx,-1.65,z,1.7,.72,.8,wood)
   trim(x+dx,-1.65,z+.8,1.76,.8,.08,'e6bb85')
  trim(x,1,z+2.78,1.2,.48,.055,lit)
  trim(x,1,z+2.81,11.33,10.3,.18,'c0b5a3')
  if A:
   for j in range(13):
    for i in range(18):
     dx=-5.12+i*.59+(j%2)*.21
     if abs(dx)>5.2 or abs(dx)<1 or (2.04<abs(dx)<4.5 and j>3):continue
     trim(x+dx,-4.01,z+j*.216+.02,.55,.035,.188,random.choice(['b8573b','ca6a49','ad5138','c46044']))
 box(x,1,5.84,11.4,10.4,.18,slate)
 stairs(x,13.46,0,-1)
 box(x,6.85,0,2,1.7,3,slate)
 if A:
  stairs(x-6.55,-4,0,1)
  box(x-6.55,2.56,0,2,1.6,3,slate)
  stairs(x-6.55,3.36,3,1)
  box(x-6.55,9.93,0,2,1.62,6,slate)
  box(x-4.8,8.39,0,1.54,4.82,6,slate)
  for y in [-4,6]:
   box(x+(0 if y<0 else .86),y,6,11 if y<0 else 9.28,.18,.74,red)
  for dx in [-5.4,5.4]:box(x+dx,1,6,.18,10,.74,red)
  cyl(x+2.7,3,6,.95,1.92,ink,solid=True)
  for h in [.2,1.55,1.86]:cyl(x+2.7,3,6+h,1,.08,steel)
  cyl(x+2.7,3,7.92,.55,.17,ink)
  for dx in [-4,-3,4]:pot(x+dx,-3,6.02)
  crate(x-.5,1,6.02)
 else:
  box(x,-4.87,2.83,11,1.85,.17,'cabba5')
  bars(x,-5.74,3,11,blue)
  for dx in [-5.45,5.45]:box(x+dx,-4.85,3,.12,1.8,1,blue)
  for dx in [-4.5,-2.7,3,4]:pot(x+dx,-5.25,3)
  for i in range(55):trim(x-5.4+i*.2,1,6.01,.073,10.42,.056,'a0a8a6')
  for dx in [-4.9,4.9]:box(x+dx,-5.35,0,.28,.28,2.9,blue)
 for dx in [-1.45,1.45]:pot(x+dx,-4.5,0)
house(-8.6,True);house(8.6,False)
group='Tienda'
box(0,-2,0,3.35,3,1,teal)
box(0,-.6,1,3.35,.2,1.9,wood)
for x in [-1.56,1.56]:
 box(x,-2,1,.19,3,1.9,teal)
for i in range(4):
 trim(0,-1,1.1+i*.39,3,.68,.05,wood)
 for j in range(10):trim(-1.27+j*.28,-1.15,1.15+i*.39,.19,.21,.27,random.choice([gold,red,white,teal]))
box(0,-2,2.86,3.95,3.8,.16,steel)
trim(0,-3.52,.97,3.54,.5,.1,'d69344')
for i in range(11):trim(-1.7+i*.34,-3.87,2.54,.34,.18,.4,gold if i%2 else white)
for x,y in [(-2,6),(2,10),(12,-7),(-16,-6),(-14,13),(15,11),(0,12),(-7,-14)]:crate(x,y)
group='Taxi'
box(-9,-10,.35,4.8,2,.87,gold)
box(-9,-10,1.21,2.9,1.84,.76,ink)
trim(-9,-10,1.97,3,1.9,.1,gold)
trim(-9,-10,2.07,.8,.4,.25,white)
for dx in [-1.27,0,1.27]:trim(-9+dx,-10,1.22,.13,1.88,.76,gold)
for dx in [-1.55,1.55]:
 for y in [-9.24,-10.76]:
  cyl(-9+dx,y+.31,.46,.46,.62,'141c28','Y')
  cyl(-9+dx,y+.33,.46,.24,.66,slate,'Y')
for dx in [-2,2]:trim(-9+dx,-11,.92,.57,.08,.2,white)
group='Patios'
for x in [-5,5]:cyl(x,14,0,.07,3,steel,solid=True)
trim(0,14,2.92,10,.04,.035,ink)
for i,c in enumerate([white,teal,red,gold,white,blue]):trim(-3.6+i*1.4,14,1.92,.94,.05,1,c)
for x,y in [(-2,4),(2,7),(7,12),(-8,14),(14,12),(-16,6)]:
 box(x,y,0,1.7,1,.65,slate)
 for dx in [-.5,0,.5]:pot(x+dx,y,.65)
for x in [-16,16]:
 cyl(x,-7,0,.11,6.6,ink,solid=True)
 trim(x,-7.7,6.45,.12,1.5,.12,ink)
 trim(x,-8.45,6.35,.44,.65,.18,lit)
mats={}
for (g,s,c),(v,f) in parts.items():
 name=('COL_' if s else 'ART_')+g+'_'+c
 mesh=b.data.meshes.new(name);mesh.from_pydata(v,[],f);mesh.update()
 assert not mesh.validate()
 o=b.data.objects.new(name,mesh);scene.collection.objects.link(o)
 if c not in mats:
  m=b.data.materials.new('P_'+c);m.diffuse_color=[(int(c[i:i+2],16)/255)**2.2 for i in [0,2,4]]+[1];mats[c]=m
 mesh.materials.append(mats[c])
b.ops.export_scene.fbx(filepath=base+'/../Assets/Project593/Resources/Cuadra.fbx',object_types={'MESH'},bake_anim=False,add_leaf_bones=False,apply_unit_scale=True,apply_scale_options='FBX_SCALE_UNITS')
scene.world=b.data.worlds.new('Nubes');scene.world.color=(.54,.65,.84)
b.ops.object.light_add(type='SUN',location=(3,-9,16));sun=b.context.object;sun.rotation_euler=(.55,-.48,-.45);sun.data.energy=3.2;sun.data.angle=.14
b.ops.object.camera_add(location=(7,-46,32));cam=b.context.object
cam.rotation_euler=(Vector((0,0,1.6))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.type='ORTHO';cam.data.ortho_scale=44;scene.camera=cam
scene.render.engine='CYCLES';scene.cycles.samples=24;scene.cycles.use_denoising=False
scene.render.resolution_x=1440;scene.render.resolution_y=960;scene.render.resolution_percentage=100
scene.render.filepath=base+"/LaCuadra.png"
b.ops.wm.save_as_mainfile(filepath=base+'/LaCuadra.blend')
b.ops.render.render(write_still=True)

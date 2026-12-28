import bpy as b
b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.fbx(filepath=__import__('os').path.dirname(__file__)+'/../Assets/Project593/Resources/Cuadra.fbx')
objs=list(b.context.scene.objects)
p=[o.matrix_world@v.co for o in objs for v in o.data.vertices]
print(len(objs),sum(o.name.startswith('COL_') for o in objs),len(p),sum(len(f.vertices)-2 for o in objs for f in o.data.polygons))
print([(min(v[i] for v in p),max(v[i] for v in p)) for i in range(3)])
from mathutils import Vector
from mathutils.bvhtree import BVHTree
v=[];f=[]
for o in objs:
 if o.name.startswith('COL_'):
  n=len(v);v.extend([o.matrix_world@a.co for a in o.data.vertices]);f.extend([[n+i for i in a.vertices] for a in o.data.polygons])
tree=BVHTree.FromPolygons(v,f)
for x,y,z in [(-14,-12,0),(12,12,0),(12,-12,0),(-11,12,0),(0,4,0),(-8.6,1,3),(8.6,1,3),(1,-10,0)]:
 for a in [-.31,0,.31]:
  for d in [-.31,0,.31]:
   p=Vector((x+a,y+d,z+1.92))
   hit=tree.ray_cast(p,Vector((0,0,-1)))[0]
   assert hit and abs(hit.z-z)<.05,(p,hit)
 print("OK",x,y,z)

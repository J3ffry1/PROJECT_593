import bpy as b, os,math
from mathutils import Vector
root=os.path.dirname(os.path.abspath(__file__))
ref={};bases=[];clothes=[]
for name in 'Jeffry Chepo Enano Dereck Jaden Geraldine'.split():
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.fbx(filepath=root+'/../Assets/P593Avatars/Resources/Elenco/'+name+'.fbx')
 objects=list(b.context.scene.objects)
 rig,=[o for o in objects if o.type=='ARMATURE']
 bones={a.name:a.matrix_local.copy() for a in rig.data.bones}
 assert len(bones)==17
 if not ref:ref=bones
 assert set(ref)==set(bones)
 assert all(max(abs(v) for row in bones[n]-ref[n] for v in row)<.0001 for n in ref)
 meshes=[o for o in objects if o.type=='MESH']
 parts={o.name.split('.')[0] for o in meshes}
 assert {'Face','Hands','Top','Pants','Shoes','Hair'}<=parts,parts
 V=0
 for o in meshes:
  assert o.find_armature()==rig
  assert o.data.uv_layers.active
  if o.name.startswith("Face"):
   ix=next(m for m,material in enumerate(o.data.materials) if material.name.startswith("Rffffff"))
   coords=[o.data.uv_layers.active.data[l].uv for poly in o.data.polygons if poly.material_index==ix for l in poly.loop_indices]
   assert len(coords)>1000 and all(0<x<1 and 0<y<1 for x,y in coords)
   print(name, 'UV OK',len(coords))
  if o.name.startswith(("Pants","Top")):assert any(m.name.startswith('T') for m in o.data.materials)
  assert all(abs(sum(g.weight for g in v.groups)-1)<.001 for v in o.data.vertices)
  assert all(g.name in bones for g in o.vertex_groups if any(any(w.group==g.index for w in v.groups) for v in o.data.vertices))
  V+=len(o.data.vertices)
 rig.pose.bones['UpperLegL'].rotation_mode='XYZ'
 rig.pose.bones['UpperLegL'].rotation_euler.x=.35
 b.context.view_layer.update()
 deps=b.context.evaluated_depsgraph_get()
 pants=next(o for o in meshes if o.name.startswith('Pants'))
 assert any((p.co-q.co).length>.015 for p,q in zip(pants.data.vertices,pants.evaluated_get(deps).data.vertices))
 print(name,V,sorted(parts),'OK')
# Prueba de intercambio de piezas en reposo entre las seis estructuras.
b.ops.wm.read_factory_settings(use_empty=True)
for name in 'Jeffry Chepo Enano Dereck Jaden Geraldine'.split():
 b.ops.import_scene.fbx(filepath=root+'/../Assets/P593Avatars/Resources/Elenco/'+name+'.fbx')
rigs=[o for o in b.context.scene.objects if o.type=='ARMATURE']
parts=[o for o in b.context.scene.objects if o.type=='MESH' and o.name.split('.')[0] in ['Top','Hair','Pants','Shoes','Extra']]
count=0
for rig in rigs:
 for o in parts:o.modifiers[0].object=rig
 b.context.view_layer.update()
 deps=b.context.evaluated_depsgraph_get()
 for o in parts:
  evaluated=o.evaluated_get(deps)
  assert max((a.co-d.co).length for a,d in zip(evaluated.data.vertices,o.data.vertices))<.001
  count+=1
print(count,'combinaciones pieza/esqueleto en reposo OK')

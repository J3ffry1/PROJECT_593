# Usar con Elenco.blend abierto en Blender
import bpy as b, os
root=os.path.dirname(os.path.abspath(__file__))
for o in b.context.scene.objects:
 o.select_set(o.type=='ARMATURE' or o.find_armature()!=None)
for m in b.data.materials:
 if not m.use_nodes:continue
 tree=m.node_tree;bs=tree.nodes.get('Principled BSDF')
 if not bs: continue
 for link in list(bs.inputs['Normal'].links):tree.links.remove(link)
 if m.name.startswith('T'):
  for node in tree.nodes:
   if node.type=='MIX_RGB':node.inputs[0].default_value=1.0
b.ops.export_scene.gltf(filepath=root+'/Elenco593.glb',use_selection=True,export_format='GLB',export_animations=False,export_cameras=False,export_lights=False)
# Conservar los tintes de los materiales cuando glTF omite el multiplicador del nodo Mix.
import struct,json
path=root+'/Elenco593.glb'
raw=open(path,'rb').read()
offset=20+struct.unpack_from('<I',raw,12)[0]
doc=json.loads(raw[20:offset])
for m in doc['materials']:
 if m['name'].startswith('T'):
  rgb=m['name'][1:7]
  m['pbrMetallicRoughness']['baseColorFactor']=[min(1,(int(rgb[i:i+2],16)/255)**2.2*1.12) for i in (0,2,4)]+[1]
data=json.dumps(doc,separators=(',',':')).encode()
data+=b' '*((-len(data))%4)
rest=raw[offset:]
with open(path,'wb') as out:out.write(raw[:8]+struct.pack('<II',20+len(data)+len(rest),len(data))+b'JSON'+data+rest)

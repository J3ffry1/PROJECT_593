import bpy as b, os
root=os.path.dirname(os.path.abspath(__file__))
sc=b.context.scene
for idx,name in enumerate("Jeffry Chepo Enano Dereck Jaden Geraldine".split()):
 obj=b.data.objects[name];obj.location.x=(idx-2.5)*.66
 obj.rotation_euler.z=[.2,.07,.02,-.035,-.11,-.18][idx]
for obj in sc.objects:
 if obj.type=='MESH' and obj.parent is None:obj.scale*=8
cam=sc.camera
cam.location=(0,-9,1.91)
from mathutils import Vector
cam.rotation_euler=(Vector((0,0,1.529))-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=4.0
sc.cycles.samples=36
sc.render.resolution_x=2880;sc.render.resolution_y=610
sc.render.filepath=root+'/RetratoFinal.png'
b.ops.render.render(write_still=True)

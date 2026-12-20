import bpy,sys,math
from pathlib import Path
sys.dont_write_bytecode=True
sys.path.insert(0,str(Path(__file__).parent))
from surface import *
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene
s.render.engine='CYCLES'
s.cycles.samples=20
s.cycles.use_denoising=True
s.render.resolution_x=1080
s.render.resolution_y=600
s.render.resolution_percentage=100
s.view_settings.view_transform='Standard'
s.world=bpy.data.worlds.new('Slate')
s.world.color=(.059,.067,.088)
out=root.parents[2]/'Temp/InkFaceQA/Assets/ActorArt/InkFace'
def material(name,rgb,rough):
    m=bpy.data.materials.new(name);m.use_nodes=True
    b=m.node_tree.nodes.get('Principled BSDF')
    m.diffuse_color=(*rgb,1)
    b.inputs['Base Color'].default_value=m.diffuse_color
    b.inputs['Roughness'].default_value=rough
    return m
skin=material('Porcelain',(.5,.46,.55),.64)
eye=material('Obsidian',(.002,.001,.004),.13)
hair=material('Raven',(.006,.005,.009),.49)
ear=material('Helix',(.27,.224,.242),.56)
et=ear.node_tree
en=et.nodes.new('ShaderNodeTexImage');en.location=(-480,10)
en.image=bpy.data.images.load(str(out/'Helix.png'))
et.links.new(en.outputs[0],et.nodes.get('Principled BSDF').inputs['Base Color'])
tree=skin.node_tree
b=tree.nodes.get('Principled BSDF')
def tex(name,y):
    n=tree.nodes.new('ShaderNodeTexImage');n.location=(-780,y)
    n.image=bpy.data.images.load(str(out/(name+'.png')))
    if y:n.image.colorspace_settings.name='Non-Color'
    return n.outputs[0]
link=tree.links.new
link(tex('Epidermis',0),b.inputs['Base Color'])
n=tree.nodes.new('ShaderNodeNormalMap'); n.location=(-340,-410)
link(tex('MicroNormal',-360),n.inputs[1]);link(n.outputs[0],b.inputs['Normal'])
r=tree.nodes.new('ShaderNodeInvert');r.location=(-320,310)
link(tex('Smoothness',355).node.outputs['Alpha'],r.inputs[1]);link(r.outputs[0],b.inputs['Roughness'])
def pt(x,d,y):return Vector((float(x)*scale,(1780-float(d))*scale,(550-float(y))*scale))
def grid(name,A,B,coords,mat):
    verts=[coords(i/A,j/B) for j in range(B+1) for i in range(A)]
    faces=[];uv=[]
    for j in range(B):
        for i in range(A):
            k=j*A+i;l=j*A+(i+1)%A
            faces.append((k,k+A,l+A,l))
            uv.extend([(i/A,1-j/B),(i/A,1-(j+1)/B),((i+1)/A,1-(j+1)/B),((i+1)/A,1-j/B)])
    me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces)
    u=me.uv_layers.new()
    for l,p in zip(u.data,uv): l.uv=p
    for p in me.polygons:p.use_smooth=True
    obj=bpy.data.objects.new(name,me);s.collection.objects.link(obj);me.materials.append(mat)
    return obj
A,B=208,174
v=np.arange(A)/A*2-1
t=1.78*v+(np.pi-1.78)*v**5
y=np.linspace(-124,671,B+1)[:,None]
x,d,_=surface(t,y)
head=grid('InkFace',A,B,lambda a,h:pt(x[round(h*B),round(a*A)],d[round(h*B),round(a*A)],795*h-124),skin)
import bmesh
bm=bmesh.new();bm.from_mesh(head.data)
bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000001)
bm.to_mesh(head.data);bm.free()
def ball(name,p,r,mat):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=48,ring_count=28,location=pt(*p))
    o=bpy.context.object;o.name=name
    for v in o.data.vertices:
        for i in range(3):v.co[i]*=r[i]*scale
    for f in o.data.polygons:f.use_smooth=True
    o.data.materials.append(mat)
    return o
for side in (-1,1):
    o=ball('Obsidian eye',(side*102,2030,301),(53,52,42),eye)
    o.rotation_euler[2]=side*.24
    def pinna(a,h):
        w=a*2*np.pi
        u=np.sin(np.pi*h)
        D=np.sin(w)*u;H=-np.cos(h*np.pi)
        X=np.cos(w)*u
        if X>0:X-=.68*np.exp(-((D-.14)**2+(H+.06)**2)*6)+.29*np.exp(-((u-.71)/.095)**2)
        return pt(side*(244+31*X-D*10-H*7),1728+53*D+H*13,365+85*H)
    o=grid('Pinna',52,38,pinna,ear)
    bm=bmesh.new();bm.from_mesh(o.data);bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.000001)
    bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(o.data);bm.free()
bpy.ops.object.select_all(action='SELECT')
bpy.context.view_layer.objects.active=head
print('Triangles',sum(len(p.vertices)-2 for o in s.objects for p in o.data.polygons))
bpy.ops.export_scene.fbx(filepath=str(out/'InkFace.fbx'),object_types={'MESH'},use_selection=True,axis_forward='-Z',axis_up='Y',apply_scale_options='FBX_SCALE_UNITS',bake_anim=False,path_mode='STRIP')
def aim(o,pos):
    o.location=pos
    o.rotation_euler=(Vector((0,-.02,.075))-o.location).to_track_quat('-Z','Y').to_euler()
for pos,power,size,color in [((-.32,-.48,.47),6,.135,(.86,.91,1)),((.35,-.25,.15),2,.13,(1,.85,.83)),((.23,.28,.32),3,.3,(.63,.78,1))]:
    bpy.ops.object.light_add(type='AREA');o=bpy.context.object;aim(o,pos);o.data.energy=power;o.data.size=size;o.data.color=color
bpy.ops.object.camera_add();cam=s.camera=bpy.context.object;cam.data.type='ORTHO';cam.data.ortho_scale=.28
aim(cam,(0,-1,.075))
s.render.resolution_x=600
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        space=area.spaces.active;space.region_3d.view_perspective='CAMERA';space.clip_start=.001
        space.shading.type='SOLID';space.shading.color_type='TEXTURE';space.overlay.show_overlays=False
bpy.ops.object.select_all(action='DESELECT')
bpy.ops.file.pack_all()
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(root/'InkFace.blend'))
for name,pos in [('Front',(0,-1,.075)),('Turn',(-.79,-.65,.075)),('Profile',(-1,-.02,.075))]:
    aim(cam,pos);s.render.filepath=str(root/(name+'.png'));bpy.ops.render.render(write_still=True)



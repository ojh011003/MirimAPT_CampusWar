"""Session-only first person viewport for Mirim_V4, Blender 5.3."""
import bpy
import math
import time
from mathutils import Vector, Euler
from pathlib import Path

HERE = Path(__file__).resolve().parent
if Path(bpy.data.filepath).resolve() != HERE / 'Mirim_V4.blend':
    raise RuntimeError('Open Mirim_V4.blend with Walk.cmd')
# X, north, ground, clockwise degrees from north
SPOTS = {
    'R': (-6.5, -19.5, 0, 10),
    'ONE': (-17.96, -14, .80, 0),
    'TWO': (0, 19.82, .80, 90),
    'THREE': (19.82, 12, .80, 180),
    'FOUR': (11.96, -13.7, 0, 180),
    'FIVE': (13.64, -15.35, -3.8, -18),
    'SIX': (-10.75, 21.18, .8, 28),
    'EIGHT': (-9.72, 24.55, .8, 0),
    'NINE': (-8, -1.02, 0, -122),
    'ZERO': (-8.41, 28.25, 0, 182),
    'SEVEN': (6, 21, 18.8, 180),
}
UP = Vector((0,0,1))
EYE = 1.62
RADIUS = .225
def move(scene, dg, feet, step):
    if step.length < 1e-6:
        return feet
    direction = step.normalized()
    side = UP.cross(direction) * (RADIUS*.82)
    goal = feet + step
    # Cast just above a riser and below eye level. Check both shoulders.
    for h in (.32, 1.01, 1.63):
        for lateral in (0, -1, 1):
            if scene.ray_cast(dg, feet + h*UP + lateral*side, direction,
                              distance=step.length + RADIUS)[0]:
                return feet
    hit, point, normal, *_ = scene.ray_cast(dg, goal + .265*UP, -UP, distance=.59)
    if not hit or normal.z < .66:
        return feet
    if scene.ray_cast(dg, point+.04*UP, UP, distance=1.76)[0]:
        return feet
    return point

def pose(space, p, yaw, pitch):
    v = space.region_3d
    rot = Euler((math.pi/2 + pitch, 0, -yaw)).to_quaternion()
    v.view_perspective = 'PERSP'
    v.view_rotation = rot
    v.view_distance = .15
    v.view_location = p + EYE*UP + rot @ Vector((0,0,-.15))

def open_leaf(scene, dg, pos, yaw, opened):
    d=Vector((math.sin(yaw),math.cos(yaw),0))
    hit,_,_,_,obj,_=scene.ray_cast(dg,pos+1.38*UP,d,distance=2.0)
    if not hit or obj in opened or obj.name[:3] not in ('101','102','103'):
        return False
    part=obj.name.split('_')[1]
    if part.startswith('Leaf') and part[4:].isdigit():
        opened[obj]=obj.matrix_world.copy()
        obj.rotation_euler.z+=math.pi/2
    elif part.startswith('Slide'):
        opened[obj]=obj.matrix_world.copy()
        a={'101':math.pi/2,'102':0,'103':-math.pi/2}[obj.name[:3]]
        if part.startswith('SlideBath'):
            obj.location+=Vector((-math.sin(a),math.cos(a),0))*.80
        else:
            obj.location+=Vector((math.cos(a),math.sin(a),0))*(1.06 if part.endswith('L') else -1.06)
    else:
        return False
    bpy.context.view_layer.update()
    return True

def test():
    dg=bpy.context.evaluated_depsgraph_get()
    scene=bpy.context.scene
    for key,spot in SPOTS.items():
        p=Vector(spot[:3])
        hit,pt,*_=scene.ray_cast(dg,p+.275*UP,-UP,distance=.55)
        assert hit and abs(p.z-pt.z)<.04, (key,pt)
        assert not scene.ray_cast(dg,p+.08*UP,UP,distance=1.72)[0], key
    def follow(first,targets):
        p=Vector(first)
        for x,y,z in targets:
            d=Vector((x-p.x,y-p.y,0))
            n=math.ceil(d.length/.048)
            for _ in range(n):
                p=move(scene,dg,p,d/n)
            assert (p-Vector((x,y,z))).length < .09,(p,x,y,z)
        print('Walk passed',p[:])
    follow(SPOTS['R'][:3],[(-6.5,-16,0),(-6.5,-19.5,0)])
    follow((-14,-1,0),[(-17.95,-1,.8),(-14,-1,0)])
    follow(SPOTS['FOUR'][:3],[(11.96,-21.1,-1.9),(13.64,-21.1,-1.9),(13.64,-15.35,-3.8),
                              (13.64,-21.1,-1.9),(11.96,-21.1,-1.9),(11.96,-13.7,0)])
    follow((.72,20,.8),[(.72,25.4,2.3),(-.72,25.4,2.3),(-.72,22.33,3.8)])

    opened={}
    p=Vector((-10.802,19.84,.8))
    assert open_leaf(scene,dg,p,0,opened)
    follow(p,[(-10.802,22.08,.8)])
    assert open_leaf(scene,dg,Vector((-9.78,23.1,.8)),0,opened)
    follow((-9.78,23.1,.8),[(-9.78,24.7,.8),(-10.85,24.7,.8),(-10.85,26.47,.8)])
    for p,d in [((-11,-2.55,0),(0,-.05,0)),((-13.8,-7,0),(.05,0,0)),((-8.5,-7,0),(-.05,0,0))]:
        assert move(scene,dg,Vector(p),Vector(d)*4)==Vector(p),p
    print('Fences, entry and bedroom passed')

class VIEW3D_OT_mirim_walk(bpy.types.Operator):
    bl_idname = 'view3d.mirim_walk'
    bl_label = 'Mirim Walk'
    bl_options = {'BLOCKING','GRAB_CURSOR'}

    def go(self,key):
        x,y,z,angle=SPOTS[key]
        self.p=Vector((x,y,z))
        self.yaw=math.radians(angle)
        self.pitch=-.052
        self.keys.clear()
        self.update_view()

    def update_view(self):
        pose(self.space,self.p,self.yaw,self.pitch)
        self.area.tag_redraw()

    def invoke(self,ctx,event):
        if ctx.area.type!='VIEW_3D' or getattr(bpy,'_mirim_active',False):
            return {'CANCELLED'}
        self.area=ctx.area
        self.space=ctx.space_data
        self.keys=set()
        self.opened={}
        self.space.lens=24
        self.space.clip_start=.035
        self.space.clip_end=200
        self.space.overlay.show_overlays=False
        self.space.shading.type='SOLID'
        self.space.shading.color_type='MATERIAL'
        self.space.shading.show_cavity=True
        self.space.shading.show_object_outline=False
        self.go('R')
        self.area.header_text_set('MIRIM V4   |   WASD   Move    E   Open door    R   Guard    6   Home    8   Window    9   Fence    0   Rear    Esc   Exit')
        ctx.window.cursor_modal_set('NONE')
        self.clock=time.monotonic()
        self.timer=ctx.window_manager.event_timer_add(1/60,window=ctx.window)
        ctx.window_manager.modal_handler_add(self)
        bpy._mirim_active=True
        return {'RUNNING_MODAL'}

    def cancel(self,ctx):
        if self.timer:
            ctx.window_manager.event_timer_remove(self.timer)
            self.timer=None
        for obj,matrix in self.opened.items():
            obj.matrix_world=matrix
        self.opened.clear()
        ctx.window.cursor_modal_restore()
        self.area.header_text_set(None)
        bpy._mirim_active=False

    def modal(self,ctx,e):
        k=e.type
        if k in {'ESC','RIGHTMOUSE','RET'} and e.value=='PRESS':
            self.cancel(ctx)
            return {'FINISHED'}
        if k=='WINDOW_DEACTIVATE':
            self.keys.clear()
            return {'PASS_THROUGH'}
        if k=='E' and e.value=='PRESS' and not e.is_repeat:
            open_leaf(ctx.scene,ctx.evaluated_depsgraph_get(),self.p,self.yaw,self.opened)
            self.update_view()
        elif k in SPOTS and e.value=='PRESS':
            self.go(k)
        elif k in {'W','A','S','D','LEFT_SHIFT','RIGHT_SHIFT'}:
            if e.value=='PRESS': self.keys.add(k)
            if e.value=='RELEASE': self.keys.discard(k)
        elif k=='MOUSEMOVE':
            dx=e.mouse_x-e.mouse_prev_x;dy=e.mouse_y-e.mouse_prev_y
            if abs(dx)<350 and abs(dy)<350:
                self.yaw+=dx*.0023
                self.pitch=max(-1.48,min(1.48,self.pitch+dy*.0023))
                self.update_view()
        elif k=='TIMER':
            t=time.monotonic()
            dt=min(.064,t-self.clock)
            self.clock=t
            a=self.keys
            u=('D'in a)-('A'in a);v=('W'in a)-('S'in a)
            if u or v:
                sn,cs=math.sin(self.yaw),math.cos(self.yaw)
                step=Vector((cs*u+sn*v,-sn*u+cs*v,0)).normalized()
                length=dt*(4.5 if a.intersection({'LEFT_SHIFT','RIGHT_SHIFT'}) else 2.65)
                n=max(1,math.ceil(length/.06))
                dg=ctx.evaluated_depsgraph_get()
                for _ in range(n):
                    prev=self.p
                    self.p=move(ctx.scene,dg,prev,step*length/n)
                    if self.p==prev:break
                self.update_view()
        else:
            return {'PASS_THROUGH'} if k in {'F4','OSKEY'} else {'RUNNING_MODAL'}
        return {'RUNNING_MODAL'}

def start():
    window=bpy.context.window_manager.windows[0]
    area=max((a for a in window.screen.areas if a.type=='VIEW_3D'),key=lambda a:a.width*a.height)
    region=next(r for r in area.regions if r.type=='WINDOW')
    with bpy.context.temp_override(window=window,area=area,region=region):
        result=bpy.ops.view3d.mirim_walk('INVOKE_DEFAULT')
        print('MIRIM START',result,area.spaces.active.region_3d.view_location,flush=True)
if bpy.app.background:
    test()
else:
    bpy.utils.register_class(VIEW3D_OT_mirim_walk)
    km=bpy.context.window_manager.keyconfigs.addon.keymaps.new(name='3D View',space_type='VIEW_3D')
    km.keymap_items.new('view3d.mirim_walk','W','PRESS',ctrl=True,alt=True)
    bpy.app.timers.register(start,first_interval=1.25)


"""Executed by studio.py in a clean background instance of the fabric master."""
maps=tmp/'Maps'
for name in ['Skin','Hair','Eyes','Brows']:
 if not (maps/(name+'_Base.png')).exists(): continue
 mat=b.data.materials[name]
 tree=mat.node_tree;nodes=tree.nodes;nodes.clear()
 link=tree.links.new
 def node(kind,x,y,label):
  obj=nodes.new('ShaderNode'+kind);obj.location=(x,y);obj.label=label;return obj
 def tex(key,y):
  path=maps/(name+'_'+key+'.png')
  old=b.data.images.get(path.name)
  if old:b.data.images.remove(old)
  img=b.data.images.load(str(path))
  if key!='Base':img.colorspace_settings.name='Non-Color'
  img.pack();img.filepath='//'+path.name
  obj=node('TexImage',-760,y,key);obj.image=img
  return obj
 bs=node('BsdfPrincipled',100,450,name)
 link(bs.outputs[0],node('OutputMaterial',470,440,'Surface').inputs[0])
 col=tex('Base',510)
 link(col.outputs[0],bs.inputs['Base Color'])
 if name in ('Hair','Brows'):link(col.outputs[1],bs.inputs['Alpha'])
 if name in ('Skin','Hair'):
  nm=node('NormalMap',-280,-252,'Surface relief')
  link(tex('Normal',-225).outputs[0],nm.inputs['Color']);link(nm.outputs[0],bs.inputs['Normal'])
  mask=tex('Mask',140)
  rough=node('Math',-300,165,'1 - smoothness');rough.operation='SUBTRACT';rough.inputs[0].default_value=1
  link(mask.outputs[1],rough.inputs[1]);link(rough.outputs[0],bs.inputs['Roughness'])
 if name=='Skin':
  bs.inputs['IOR'].default_value=1.41;bs.inputs['Specular IOR Level'].default_value=.4
  bs.inputs['Subsurface Weight'].default_value=.085
  bs.inputs['Subsurface Radius'].default_value=(1,.46,.24)
  bs.inputs['Subsurface Scale'].default_value=.00135
 elif name=='Hair':
  bs.inputs['Specular IOR Level'].default_value=.155;bs.inputs['Anisotropic'].default_value=.37
  bs.inputs['IOR'].default_value=1.45
 elif name=='Brows':
  bs.inputs['Roughness'].default_value=.7;bs.inputs['Specular IOR Level'].default_value=.12
 elif name=='Eyes':
  bs.inputs['IOR'].default_value=1.377;bs.inputs['Roughness'].default_value=.23
  bs.inputs['Specular IOR Level'].default_value=.32
 nodes.active=col
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(home/'CH_Resident_Man_Portrait.blend'))


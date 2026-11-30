from pathlib import Path
import sys,struct,json,time
root=Path(__file__).resolve().parents[2];sys.path.insert(0,str(root/'Logs/ColoniaHud/PythonTools'))
import numpy as np,pymeshlab as ml
work=root/'Logs/ColoniaHud/Meshes';results=[]
for kind,target in [('Ventilador',14000),('Botanas',32000),('Vocho',42000),('Lavadero',16000),('Block',2000),('CajaRefrescos',None)]:
 path=work/(kind+'.bin');data=path.read_bytes();nv,ni=struct.unpack_from('<ii',data);a=np.frombuffer(data,dtype='<f4',count=nv*8,offset=8).reshape(nv,8).astype(np.float64);faces=np.frombuffer(data,dtype='<i4',count=ni,offset=8+nv*32).reshape(-1,3).copy();original=len(faces)
 if target is not None:
  start=time.monotonic();ms=ml.MeshSet();texture=next((root/'Assets/_Project/Art/Models/Colonia'/kind).glob('*texture.png'));obj=work/(kind+'.obj');mtl=work/(kind+'.mtl')
  mtl.write_text('newmtl Source\nKd 1 1 1\nmap_Kd '+texture.as_posix()+'\n',encoding='utf-8')
  with obj.open('w',encoding='utf-8') as out:
   out.write('mtllib '+mtl.name+'\n');np.savetxt(out,a[:,:3],fmt='v %.9g %.9g %.9g');np.savetxt(out,a[:,3:5],fmt='vt %.9g %.9g');out.write('usemtl Source\n');np.savetxt(out,np.repeat(faces+1,2,axis=1),fmt='f %d/%d %d/%d %d/%d')
  ms.load_new_mesh(str(obj))
  ms.meshing_remove_duplicate_vertices();ms.meshing_decimation_quadric_edge_collapse_with_texture(targetfacenum=target,qualitythr=.3,extratcoordw=.5,preserveboundary=True,preservenormal=True,optimalplacement=True)
  ms.compute_normal_per_vertex();m=ms.current_mesh();f=m.face_matrix();v=m.vertex_matrix();n=m.vertex_normal_matrix();uv=m.wedge_tex_coord_matrix()
  corner=np.concatenate((v[f.reshape(-1)],uv,n[f.reshape(-1)]),axis=1).astype('<f4');a,inverse=np.unique(corner,axis=0,return_inverse=True);faces=inverse.astype('<i4').reshape(-1,3)
  print(kind,original,'->',len(faces),round(time.monotonic()-start,2),flush=True)
 else:print(kind,'retained',original,flush=True)
 assert np.isfinite(a).all();assert len(faces)<=max(target or original,int((target or original)*1.04))
 with (work/(kind+'_Ready.bin')).open('wb') as out:out.write(struct.pack('<ii',len(a),faces.size));out.write(a.astype('<f4').tobytes());out.write(faces.astype('<i4').tobytes())
 results.append({'kind':kind,'sourceTriangles':original,'triangles':len(faces),'vertices':len(a),'preservedSource':True,'uvAwareDecimation':target is not None})
(root/'Documentation/Verification/ColoniaHud/Optimization.json').write_text(json.dumps(results,indent=2),encoding='utf-8')

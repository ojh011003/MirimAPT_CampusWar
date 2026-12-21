using UnityEngine;

namespace Mirim
{
    public partial class NightVFX
    {
        void Trail()
        {
            trails.RemoveAll(t=>!t);
            var ghost=new GameObject("Ink echo");
            trails.Add(ghost);
            Destroy(ghost,.19f);
            foreach(var r in body)
            {
                if(!r || !r.enabled) continue;
                Mesh mesh=null;
                if(r is SkinnedMeshRenderer skin)
                {
                    mesh=new Mesh();
                    skin.BakeMesh(mesh);
                    Destroy(mesh,.2f);
                }
                else if(r.TryGetComponent<MeshFilter>(out var filter)) mesh=filter.sharedMesh;
                if(!mesh) continue;
                var part=new GameObject("Echo");
                part.transform.SetParent(ghost.transform);
                part.transform.SetPositionAndRotation(r.transform.position+eye.transform.right*.065f,r.transform.rotation);
                part.transform.localScale=r.transform.lossyScale;
                part.AddComponent<MeshFilter>().sharedMesh=mesh;
                part.AddComponent<MeshRenderer>().sharedMaterials=System.Array.ConvertAll(r.sharedMaterials,_=>ink);
            }
        }
    }
}

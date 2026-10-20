using UnityEngine;
using Outpost.Core;
namespace Outpost.Enemies
{
    // A reusable sector mesh supplies explicit windup and a visible safe pulse gap.
    public sealed class AttackIndicator : MonoBehaviour
    {
        private Mesh mesh;
        private MeshRenderer view;
        public void Initialize(GameSession session)
        {
            mesh=new Mesh{name="Reusable attack sector"};gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            view=gameObject.AddComponent<MeshRenderer>();view.sharedMaterial=session.Visuals.Material(new Color(1,0.28f,0.1f));gameObject.layer=2;Hide();
        }
        public void Draw(Vector3 origin,float angle,float width,float inner,float outer)
        {
            gameObject.SetActive(true);transform.position=origin+Vector3.up*0.03f;transform.rotation=Quaternion.Euler(0,angle,0);
            const int segments=40;var vertices=new Vector3[(segments+1)*2];var triangles=new int[segments*6];
            for(var i=0;i<=segments;i++)
            {
                var a=(-width/2+width*i/segments)*Mathf.Deg2Rad;var dir=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                vertices[i*2]=dir*inner;vertices[i*2+1]=dir*outer;
                if(i==segments)continue;var t=i*6;var v=i*2;
                triangles[t]=v;triangles[t+1]=v+1;triangles[t+2]=v+3;triangles[t+3]=v;triangles[t+4]=v+3;triangles[t+5]=v+2;
            }
            mesh.Clear();mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();
        }
        public void Hide()=>gameObject.SetActive(false);
        private void OnDestroy(){if(mesh!=null)Destroy(mesh);}
    }
}

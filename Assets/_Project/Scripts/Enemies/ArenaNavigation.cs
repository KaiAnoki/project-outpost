using System.Collections.Generic;
using UnityEngine;
namespace Outpost.Enemies
{
    public sealed class ArenaNavigation
    {
        private const int Size=33;
        private readonly bool[] blocked=new bool[Size*Size];
        private readonly int[] previous=new int[Size*Size];
        private readonly Queue<int> frontier=new Queue<int>(Size*Size);
        private static int Index(int x,int z)=>z*Size+x;
        private static Vector3 Point(int index)=>new Vector3(index%Size-16,0,index/Size-16);
        private static int Cell(Vector3 point)=>Index(Mathf.Clamp(Mathf.RoundToInt(point.x)+16,0,Size-1),Mathf.Clamp(Mathf.RoundToInt(point.z)+16,0,Size-1));
        public ArenaNavigation()
        {
            Physics.SyncTransforms();
            for(var i=0;i<blocked.Length;i++)blocked[i]=Physics.CheckSphere(Point(i)+Vector3.up*0.9f,0.7f,1,QueryTriggerInteraction.Ignore);
        }
        public bool IsWalkable(Vector3 point)=>!blocked[Cell(point)];
        public List<Vector3> FindPath(Vector3 from,Vector3 to)
        {
            var result=new List<Vector3>();var start=NearestWalkable(Cell(from));var goal=NearestWalkable(Cell(to));
            if(start<0||goal<0)return result;
            System.Array.Fill(previous,-1);frontier.Clear();frontier.Enqueue(start);previous[start]=start;
            while(frontier.Count>0)
            {
                var node=frontier.Dequeue();if(node==goal)break;
                var x=node%Size;var z=node/Size;
                Visit(x+1,z,node);Visit(x-1,z,node);Visit(x,z+1,node);Visit(x,z-1,node);
            }
            if(previous[goal]<0)return result;
            for(var cell=goal;cell!=start;cell=previous[cell])result.Add(Point(cell));
            result.Reverse();return result;
        }
        private int NearestWalkable(int cell)
        {
            if(!blocked[cell])return cell;
            var nearest=-1;var best=float.PositiveInfinity;var target=Point(cell);
            for(var i=0;i<blocked.Length;i++)
            {
                if(blocked[i])continue;
                var distance=(Point(i)-target).sqrMagnitude;
                if(distance<best){best=distance;nearest=i;}
            }
            return nearest;
        }
        private void Visit(int x,int z,int parent)
        {
            if(x<0||z<0||x>=Size||z>=Size)return;
            var i=Index(x,z);if(blocked[i]||previous[i]>=0)return;
            previous[i]=parent;frontier.Enqueue(i);
        }
    }
}

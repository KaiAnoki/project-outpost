using Outpost.Core;
using UnityEngine;
namespace Outpost.Combat
{
    public sealed class HealthPickup
    {
        private readonly GameSession session;
        private readonly Transform visual;
        private double expires;
        public bool Active=>visual.gameObject.activeSelf;
        public int Collected{get;private set;}
        public HealthPickup(GameSession owner)
        {
            session=owner;visual=owner.Visuals.Shape(PrimitiveType.Cube,owner.transform,"Health pack +25",Vector3.zero,new Vector3(0.7f,0.4f,0.7f),Color.green).transform;
            owner.Visuals.Shape(PrimitiveType.Cube,visual,"Recovery cross",new Vector3(0,0.65f,0),new Vector3(0.65f,0.15f,0.2f),Color.white);
            owner.Visuals.Shape(PrimitiveType.Cube,visual,"Recovery cross",new Vector3(0,0.65f,0),new Vector3(0.2f,0.15f,0.65f),Color.white);visual.gameObject.SetActive(false);
        }
        public void Place(Vector3 position,double now)
        {position.y=0.5f;visual.position=position;expires=now+session.Config.PickupLifetime;visual.gameObject.SetActive(true);}
        public void Simulate(double now,float delta)
        {
            if(!Active)return;
            visual.Rotate(0,60*delta,0);
            if(now>=expires){visual.gameObject.SetActive(false);return;}
            if(Vector3.Distance(visual.position,session.Player.transform.position+Vector3.up*0.5f)<1.4f&&session.Health.Heal(session.Config.PickupHeal)>0)
            {Collected++;visual.gameObject.SetActive(false);}
        }
    }
}

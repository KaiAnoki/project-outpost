using UnityEngine;
namespace Outpost.Input
{
    public readonly struct PlayerCommand
    {
        public readonly Vector2 Move;
        public readonly Vector3 AimPoint;
        public readonly bool Dodge,Pause,Fire,SwitchWeapon,Overdrive,Reload;
        public PlayerCommand(Vector2 move,Vector3 aimPoint,bool dodge,bool pause,bool fire=false,bool switchWeapon=false,bool overdrive=false,bool reload=false)
        {
            Move=Vector2.ClampMagnitude(move,1); AimPoint=aimPoint; Dodge=dodge; Pause=pause;
            Fire=fire; SwitchWeapon=switchWeapon; Overdrive=overdrive; Reload=reload;
        }
    }
    public interface IInputSource : System.IDisposable
    {
        PlayerCommand Read(Camera camera,Vector3 playerPosition);
        void Suspend(bool suspended);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
namespace Outpost.Input
{
    public sealed class MovementReleaseGate
    {
        private bool waitingForRelease=true;
        public Vector2 Read(Vector2 movement)
        {
            if(movement.sqrMagnitude<0.0001f)waitingForRelease=false;
            return waitingForRelease?Vector2.zero:movement;
        }
        public void RequireRelease(){waitingForRelease=true;}
    }
    public sealed class DesktopInput : IInputSource
    {
        private readonly InputActionMap map=new InputActionMap("Desktop");
        private readonly InputAction move,pointer,dodge,pause,fire,switchWeapon,overdrive,reload;
        private readonly MovementReleaseGate movementGate=new MovementReleaseGate();
        private bool suspended,waitForDodgeRelease=true,waitForFireRelease=true;
        public DesktopInput()
        {
            move=map.AddAction("Move",InputActionType.Value);
            move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
            pointer=map.AddAction("Aim",InputActionType.Value,"<Pointer>/position");
            dodge=map.AddAction("Dodge",InputActionType.Button,"<Keyboard>/space");
            pause=map.AddAction("Pause",InputActionType.Button,"<Keyboard>/escape");
            fire=map.AddAction("Fire",InputActionType.Button,"<Mouse>/leftButton");
            switchWeapon=map.AddAction("Switch",InputActionType.Button,"<Keyboard>/q");
            overdrive=map.AddAction("Overdrive",InputActionType.Button,"<Keyboard>/e");
            reload=map.AddAction("Reload",InputActionType.Button,"<Keyboard>/r");
            map.Enable();
        }
        public PlayerCommand Read(Camera camera,Vector3 playerPosition)
        {
            if(!Application.isFocused)return default;
            var pausePressed=pause.WasPressedThisFrame();
            if(suspended)return new PlayerCommand(Vector2.zero,playerPosition,false,pausePressed);
            if(!dodge.IsPressed())waitForDodgeRelease=false;
            if(!fire.IsPressed())waitForFireRelease=false;
            var screen=pointer.ReadValue<Vector2>();
            if(screen.x<0||screen.x>Screen.width||screen.y<0||screen.y>Screen.height)return new PlayerCommand(Vector2.zero,playerPosition,false,pausePressed);
            var ray=camera.ScreenPointToRay(screen);
            var floor=new Plane(Vector3.up,playerPosition);
            var aim=floor.Raycast(ray,out var distance)?ray.GetPoint(distance):playerPosition;
            return new PlayerCommand(movementGate.Read(move.ReadValue<Vector2>()),aim,!waitForDodgeRelease&&dodge.WasPressedThisFrame(),pausePressed,
                !waitForFireRelease&&fire.IsPressed(),switchWeapon.WasPressedThisFrame(),overdrive.WasPressedThisFrame(),reload.WasPressedThisFrame());
        }
        public void Suspend(bool value){suspended=value;movementGate.RequireRelease();waitForDodgeRelease=true;waitForFireRelease=true;}
        public void Dispose()=>map.Dispose();
    }
}

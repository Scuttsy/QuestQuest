
using ECS.Core;
using Microsoft.Xna.Framework.Input;

namespace QuestQuest.Input
{
    //only system allowed to poll input devices.
    public class InputDeviceSamplingSystem : ECSystem, IUpdateSystem
    {
        //resource only system. Does not match entities.
        public override ComponentMask ComponentMask => ComponentMask.None;

        public void Update(float deltaTime)
        {
            InputDeviceState devices = Coordinator.Instance.GetResource<InputDeviceState>();

            devices.Keyboard = Keyboard.GetState();
            devices.PreviousMouse = devices.Mouse;
            devices.Mouse = Mouse.GetState();

            for (int i = 0; i < InputDeviceState.MaxGamePads; i++)
            {
                // raw values
                devices.GamePads[i] = GamePad.GetState(i, GamePadDeadZone.None);
            }

        }
    }
}

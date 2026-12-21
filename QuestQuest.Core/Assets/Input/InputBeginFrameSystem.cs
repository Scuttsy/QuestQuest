using ECS.Core;
using Microsoft.Xna.Framework;
using QuestQuest.Core.Control;

namespace QuestQuest.Input
{
    public class InputBeginFrameSystem : ECSystem, IUpdateSystem
    {
        public override ComponentMask ComponentMask => ComponentMask.InputCommand;

        public void Update(float deltaTime)
        {
            foreach (Entity entity in Entities)
            {
                ref InputCommand cmd = ref entity.GetComponentReference<InputCommand>();

                // latch last frame for edge detection, then clear so controllers write fresh values
                cmd.LastButtons = cmd.Buttons;
                cmd.Buttons = ActionButtons.None;
                cmd.Move = Vector2.Zero;
                cmd.Aim = Vector2.Zero;

            }
        }
    }

    public class LocalPlayerInputSystem : ECSystem, IUpdateSystem
    {
        public override ComponentMask ComponentMask => ComponentMask.InputCommand | ComponentMask.LocalPlayerControl;
        public void Update(float deltaTime)
        {
            InputDeviceState devices = Coordinator.Instance.GetResource<InputDeviceState>();
            LocalPlayers localPlayers = Coordinator.Instance.GetResource<LocalPlayers>();

            foreach (Entity entity in Entities)
            {
                ref LocalPlayerControl control = ref entity.GetComponentReference<LocalPlayerControl>();
                ref InputCommand cmd = ref entity.GetComponentReference<InputCommand>();
                ref LocalPlayerSlot slot = ref localPlayers.Slots[control.PlayerSlot];

                if (!slot.Active)
                    continue;
                
                BindingEvaluator.Evaluate(in slot, devices, ref cmd);
            }
        }
    }
}

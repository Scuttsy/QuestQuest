using ECS.Core;

namespace QuestQuest.Input
{
    public class RemoteInputSystem : ECSystem, IUpdateSystem
    {
        public override ComponentMask ComponentMask => ComponentMask.InputCommand | ComponentMask.RemoteControl;

        public void Update(float deltaTime)
        {
            RemoteInputBuffer buffer = Coordinator.Instance.GetResource<RemoteInputBuffer>();

            foreach (var entity in Entities)
            {
                ref InputCommand inputCommand = ref entity.GetComponentReference<InputCommand>();
                ref RemoteControl remote = ref entity.GetComponentReference<RemoteControl>();

                // Check if there are any commands for this entity
                if (buffer.TryDequeue(remote.ConnectionID, out InputCommand command))
                {
                    remote.LastReceived = command;
                }

                command.Move = remote.LastReceived.Move;
                command.Aim = remote.LastReceived.Aim;
                command.Buttons = inputCommand.Buttons;
                //Prev buttons not copied. Edges derived locally
            }
        }
    }
}

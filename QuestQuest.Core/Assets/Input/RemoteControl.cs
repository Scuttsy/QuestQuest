using ECS.Core;

namespace QuestQuest.Input
{
    public struct RemoteControl : IComponentData
    {
        public byte ConnectionID { get; internal set; }

        public InputCommand LastReceived { get; internal set; }
    }
}
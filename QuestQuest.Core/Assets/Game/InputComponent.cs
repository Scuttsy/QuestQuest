using ECS.Core;
using QuestQuest.Input;

namespace QuestQuest.Core.Assets.Game
{
    /// <summary>
    /// An abstraction level from the data that allows for an entity system to access references to data directly rather than referencing an owning object directly each time it wants to affect some data.
    /// </summary>
    internal class InputComponent : Component<InputData>
    {
        public int PlayerIndex
        {
            get => ComponentReference.PlayerIndex;
            set => ComponentReference.PlayerIndex = value;
        }
        public ActionMap PlayerActions
        {
            get => ComponentReference.PlayerActions;
            set => ComponentReference.PlayerActions = value;
        }

        public float Speed
        {
            get => ComponentReference.Speed;
            set => ComponentReference.Speed = value;
        }

    }
}

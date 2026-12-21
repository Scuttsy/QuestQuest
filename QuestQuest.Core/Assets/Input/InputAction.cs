
namespace QuestQuest.Input
{
    public enum ActionType { Button, Axis1D, Axis2D}
    public class  InputAction
    {
        public string Name;         //"Move", "Jump"
        public int ActionId;        // game-defined
        public ActionType Type;
        public Binding[] Bindings;
    }

    public sealed class ActionMap
    {
        public string Name;
        public int Id;
        public InputAction[] Actions;
    }

    public sealed class BindingProfile
    {
        public string Name;
        public ActionMap[] Maps;
    }

    
}

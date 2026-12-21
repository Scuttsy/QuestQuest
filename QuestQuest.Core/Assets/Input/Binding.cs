using Microsoft.Xna.Framework.Input;

namespace QuestQuest.Input
{
    public enum BindingKind : byte { Key, MouseButton, GamePadButton, GamePadStick, GamePadTrigger, KeyComposite2D}
    public enum StickSide : byte { Left, Right}
    public enum MouseButton : byte { Left, Right, Middle}

    public struct Binding
    {
        public BindingKind Kind;
        public Keys Key;
        public MouseButton Mouse;
        public Buttons Button;
        public StickSide Side;
        public Keys Up, Down, Left, Right;
        public float Deadzone;

        public static Binding FromKey(Keys key) => new() { Kind = BindingKind.Key, Key = key };
        public static Binding FromButton(Buttons button) => new() { Kind = BindingKind.GamePadButton, Button = button };
        public static Binding FromStick(StickSide side, float deadzone = .2f) => new() { Kind = BindingKind.GamePadStick, Side = side, Deadzone = deadzone };
        public static Binding FromComposite(Keys up, Keys down, Keys left, Keys right) => new() { Kind = BindingKind.KeyComposite2D, Up = up, Down = down, Left = left, Right = right };
    }
}

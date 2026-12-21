using Microsoft.Xna.Framework.Input;
using System;

namespace QuestQuest.Input
{
    public sealed class InputDeviceState
    {
        public const int MaxGamePads = 4;

        public KeyboardState Keyboard;
        public MouseState Mouse;
        public MouseState PreviousMouse;
        public readonly GamePadState[] GamePads = new GamePadState[MaxGamePads];
    }

    [Flags]
    public enum InputDevices : byte
    {
        None = 0,
        Keyboard = 1 << 0,
        Mouse = 1 << 1,
        GamePad = 1 << 2,
    }

    // one per human on machine. Device pairing + which bindings are active.
    public struct LocalPlayerSlot
    {
        public bool Active;             
        public InputDevices DeviceType; //e.g. Keyboard, Mouse, GamePad
        public int GamePadIndex;        // 0-3
        public BindingProfile Profile;  //shared
        public uint EnabledMaps;        //bitmask of enabled action maps
    }
}

using ECS.Core;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuestQuest.Input
{
    /// <summary>
    /// Contract invariants:
    /// 1. At most one controller writes an entity's InputCommand per frame.
    /// 2. Controllers write only [ActionButtons] belongs to begin-frame system.
    /// 3. Move.Length() <= 1 and Aim.Length() <= 1. Deadzones/normalization happen before writing.
    /// 4. Axis convention matches TransformData: screen space. Y+ down. Therefore Y stick is flipped because Monogame sticks report Y+ as up.
    /// 5. Gameplay systems never read devices and never branch on which controller component is present on an entity.
    /// </summary>
    [Flags]
    public enum ActionButtons : uint
    {
        None = 0,
        Jump = 1 << 0,
        Attack = 1 << 1,
        Interact = 1 << 2,
        Dash = 1 << 3,
        // .. 32 max
    }
    public struct InputCommand : IComponentData
    {
        //Analogue intents
        public Vector2 Move;
        public Vector2 Aim;

        // Level state 
        public ActionButtons Buttons;

        // Last frame buttons
        public ActionButtons LastButtons;

        public readonly bool IsHeld(ActionButtons button) => (Buttons & button) != 0;
        public readonly bool WasPressed(ActionButtons button) => (Buttons & button) != 0 && (LastButtons & button) == 0;
        public readonly bool WasReleased(ActionButtons button) => (Buttons & button) == 0 && (LastButtons & button) != 0;
    }
}

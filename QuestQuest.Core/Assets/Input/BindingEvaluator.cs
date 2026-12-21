using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

namespace QuestQuest.Input
{
    public static class BindingEvaluator
    {
        public const float ButtonPressPoint = 0.5f;

        public static void Evaluate(in LocalPlayerSlot slot, InputDeviceState devices, ref InputCommand cmd)
        {
            foreach (var map in slot.Profile.Maps)
            {
                if ((slot.EnabledMaps & (1u << map.Id)) == 0)
                {
                    continue; // did not match
                }

                foreach (var action in map.Actions)
                {
                    Vector2 value = EvaluateAction(action, in slot, devices);
                    InputCommandWriter.Write(ref cmd, (GameAction)action.ActionId, value);
                }

            }
        }

        private static Vector2 EvaluateAction(InputAction action, in LocalPlayerSlot slot, InputDeviceState devices)
        {
            Vector2 best = Vector2.Zero;

            foreach (Binding binding in action.Bindings)
            {
                Vector2 value = EvaluateBinding(in binding, in slot, devices);
                if (value.LengthSquared() > best.LengthSquared())
                {
                    best = value;
                }
            }

            return best;
        }

        private static Vector2 EvaluateBinding(in Binding binding, in LocalPlayerSlot slot, InputDeviceState devices)
        {
            bool hasKeyboard = (slot.DeviceType & InputDevices.Keyboard) != 0;
            bool hasGamePad = (slot.DeviceType & InputDevices.GamePad) != 0;
            GamePadState pad = devices.GamePads[slot.GamePadIndex];

            switch (binding.Kind)
            {
                case BindingKind.Key:
                    return hasKeyboard && devices.Keyboard.IsKeyDown(binding.Key) ? Vector2.UnitX : Vector2.Zero;

                case BindingKind.GamePadButton:
                    return hasGamePad && pad.IsButtonDown(binding.Button) ? Vector2.UnitX : Vector2.Zero;
                    
                case BindingKind.GamePadStick:
                    if (!hasGamePad) return Vector2.Zero;

                    Vector2 stick = binding.Side == StickSide.Left ? pad.ThumbSticks.Left : pad.ThumbSticks.Right;
                    stick.Y = -stick.Y; //flip monogames y up.
                    return ApplyRadialDeadzone(stick, binding.Deadzone);

                case BindingKind.KeyComposite2D:
                    if (!hasKeyboard) return Vector2.Zero;

                    KeyboardState k = devices.Keyboard;
                    Vector2 v = new Vector2(
                            (k.IsKeyDown(binding.Right) ? 1f: 0f) - (k.IsKeyDown(binding.Left) ? 1f : 0f),
                            (k.IsKeyDown(binding.Down) ? 1f: 0f) - (k.IsKeyDown(binding.Up) ? 1f : 0f)
                        );
                    //normalize
                    return v == Vector2.Zero ? v : Vector2.Normalize(v);

                default:
                    return Vector2.Zero;
            }
        }

        private static Vector2 ApplyRadialDeadzone(Vector2 stick, float deadzone)
        {
            float mag = stick.Length();

            if (mag <= deadzone) return Vector2.Zero;

            //rescale
            float scaled = MathF.Min((mag - deadzone) / (1f - deadzone), 1f);
            return stick / mag * scaled;

        }
    }
}
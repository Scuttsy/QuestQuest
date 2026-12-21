using Microsoft.Xna.Framework;
using System;

namespace QuestQuest.Input
{
    internal class InputCommandWriter
    {
        internal static void Write(ref InputCommand cmd, GameAction action, Vector2 value)
        {
            switch (action)
            {
                case GameAction.Move:
                    if (value.LengthSquared() > cmd.Move.LengthSquared()) cmd.Move = value;
                    break;
                case GameAction.Aim:
                    if (value.LengthSquared() > cmd.Aim.LengthSquared()) cmd.Aim = value;    
                    break;
                case GameAction.Jump:
                    SetButton(ref cmd, ActionButtons.Jump, value);
                    break;
                case GameAction.Attack:
                    SetButton(ref cmd, ActionButtons.Attack, value);

                    break;
                case GameAction.Interact:
                    SetButton(ref cmd, ActionButtons.Interact, value);

                    break;
                case GameAction.Dash:
                    SetButton(ref cmd, ActionButtons.Dash, value);

                    break;
            }

        }

        private static void SetButton(ref InputCommand cmd, ActionButtons button, Vector2 value)
        {
            if (value.X >= BindingEvaluator.ButtonPressPoint)
            {
                cmd.Buttons |= button; //OR: any binding / enabled map can hold it
            }
        }
    }
}
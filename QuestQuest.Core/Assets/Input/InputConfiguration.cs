using ECS.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using QuestQuest.Core.Assets.Game;
using System.Collections.Generic;

namespace QuestQuest.Input
{
    internal class InputConfiguration : ECSystem, IUpdateSystem
    {
        private static InputConfiguration _instance;
        public static InputConfiguration Instance => _instance;

        public override ComponentMask ComponentMask => ComponentMask.InputCommand;

        public List<ActionMap> ActionMaps = new List<ActionMap>();

        public InputConfiguration()
        {
            if (_instance == null || _instance.Equals(null))
                _instance = this;

        }

        public void Update(float GameTime)
        {
            Keys[] pressedKeys = Keyboard.GetState().GetPressedKeys();
            Buttons pressedButtons = GamePad.GetState(PlayerIndex.One).Buttons.Buttons;

            foreach (var entity in Entities)
            {
                // do some polling of the entities input component and update the action maps accordingly
                ref InputData input = ref entity.GetComponentReference<InputData>();
                ref ActionMap actionMap = ref input.PlayerActions;


            }
        }
    }

 
}

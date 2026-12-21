
using Microsoft.Xna.Framework.Input;

namespace QuestQuest.Input
{
    public static class DefaultProfiles
    {
        public static BindingProfile KeyboardMouse = new BindingProfile()
        {
            Name = "Keyboard & Mouse",
            Maps =
            [
                new ActionMap()
                {
                    Name = "Gameplay",
                    Id = 0,
                    Actions =
                    [
                        new InputAction()
                        {
                            Name = "Move",
                            ActionId = 0,
                            Type = ActionType.Axis2D,
                            Bindings =
                            [
                                new()
                                {
                                    Kind = BindingKind.KeyComposite2D,
                                    Up = Keys.W,
                                    Left = Keys.A,
                                    Down = Keys.S,
                                    Right = Keys.D
                                }
                            ]

                        },
                        new InputAction(){
                            Name = "Dash",
                            ActionId = 5,
                            Type = ActionType.Button,
                            Bindings = [
                                new (){
                                    Kind = BindingKind.Key,
                                    Key = Keys.Space
                                }
                            ]
                        }
                    ]
                }
            ]
        };
    }
}

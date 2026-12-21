using ECS.Core;
using QuestQuest.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuestQuest.Core.Assets.Game
{
    internal struct InputData : IComponentData    
    {
        public int PlayerIndex;
        //Input
        public ActionMap PlayerActions;

        //MovementFeel
        public float Speed;

    }
}

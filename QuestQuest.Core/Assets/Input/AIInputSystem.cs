using ECS.Components;
using ECS.Core;
using Microsoft.Xna.Framework;
using QuestQuest.Core.Control;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QuestQuest.Input
{
    internal class AIInputSystem : ECSystem, IUpdateSystem
    {
        public override ComponentMask ComponentMask => ComponentMask.InputCommand | ComponentMask.AIControl | ComponentMask.Transform;

        public float ArrivalRadiusSquared { get; private set; }

        public void Update(float deltaTime)
        {
            foreach (var entity in Entities)
            {
                ref AIControl ai = ref entity.GetComponentReference<AIControl>();
                ref InputCommand cmd = ref entity.GetComponentReference<InputCommand>();
                ref TransformData transform = ref entity.GetComponentReference<TransformData>();

                //Expeensive decisions throttled

                ai.ThinkTimer -= deltaTime;
                if (ai.ThinkTimer <= 0f)
                {
                    ai.ThinkTimer = ai.ThinkInterval;
                    Decide(ref ai, in transform);
                }

                // intent still written every frame
                Vector2 toDestination = ai.Destination - transform.Position;
                if (toDestination.LengthSquared() > ArrivalRadiusSquared) //not sure what the arrival radius should be, but this is a good start
                {
                    cmd.Move = Vector2.Normalize(toDestination);
                }

                if (ai.WantsAttack)
                {
                    cmd.Buttons |= ActionButtons.Attack;
                }

            }
        }

        private void Decide(ref AIControl ai, in TransformData transform)
        {
            ai.MakeAChoice();
        }
    }
}
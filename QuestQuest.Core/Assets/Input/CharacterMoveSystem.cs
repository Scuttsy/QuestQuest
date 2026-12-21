using ECS.Components;
using ECS.Core;
using Microsoft.Xna.Framework;
using QuestQuest.Input;
using QuestQuest.Core.Movement;
using System;
using System.Net.NetworkInformation;

namespace QuestQuest.Core.Player
{
    internal class CharacterMoveSystem : ECSystem, IUpdateSystem
    {
        public override ComponentMask ComponentMask => ComponentMask.InputCommand | ComponentMask.MovementStats | ComponentMask.RigidBody;

        public void Update(float deltaTime)
        {
            foreach (var entity in Entities)
            {
                ref InputCommand command = ref entity.GetComponentReference<InputCommand>();
                ref MovementStats stats = ref entity.GetComponentReference<MovementStats>();
                ref RigidBodyData rigidBody = ref entity.GetComponentReference<RigidBodyData>();

                Vector2 targetVelocity = command.Move * stats.MaxSpeed;
                float rate = command.Move == Vector2.Zero ? stats.Deceleration : stats.Acceleration; // if not holding movement you should slow down, but speed up when holding a movement input. 

                //move toward target velocity at a bounded rate.
                rigidBody.Velocity = MoveTowards(rigidBody.Velocity, targetVelocity, rate * deltaTime);

                //may remove later (not making a 2D platformer)
                //if (command.WasPressed(ActionButtons.Jump))
                //{
                //    rigidBody.Velocity.Y = -stats.JumpSpeed; //negative values go UP the screen
                //}

                if (command.WasPressed(ActionButtons.Dash))
                {
                    rigidBody.Velocity = command.Move.Length() > 0 ? command.Move * stats.DashSpeed : Vector2.UnitY * stats.DashSpeed;
                }

            }
        }

        /// <summary>
        /// Bound the movement vector according to a maximum amount of distance that can be traveled in a single frame, while having acceleration/deceleration forces additionally applied.
        /// </summary>
        /// <param name="current">current velocity</param>
        /// <param name="target">supposed target velocity</param>
        /// <param name="maxDelta">the maximum amount of distance the vector can exist as within the deceleration - acceleration bounds</param>
        /// <returns></returns>
        private Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDelta)
        {
            Vector2 delta = target - current;
            float distance = delta.Length();
            return distance <= maxDelta || distance == 0f ? target : current + delta / distance * maxDelta;
        }
    }
}

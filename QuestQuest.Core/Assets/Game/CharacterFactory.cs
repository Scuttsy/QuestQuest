using ECS.Components;
using ECS.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using QuestQuest.Core.AI;
using QuestQuest.Core.Control;
using QuestQuest.Core.Movement;
using QuestQuest.Input;
using System.Linq.Expressions;

namespace QuestQuest.Core
{
    public static class CharacterFactory
    {
        public static Entity CreateCharacter(Vector2 position, Texture2D texture, MovementStats stats)
        {
            Entity e = Entity.Create();

            e.AddComponent(new TransformData { Position = position, Scale = Vector2.One * 2 });
            e.AddComponent(new RigidBodyData());
            e.AddComponent(new SpriteData { Texture = texture, Color = Color.White });
            e.AddComponent(stats);
            e.AddComponent(new InputCommand());
            
            return e;
        }

        public static Entity CreateLocalPlayer(int playerSlot, Vector2 position, Texture2D texture, MovementStats stats)
        {
            Entity e = CreateCharacter(position, texture, stats);

            e.AddComponent(new LocalPlayerControl { PlayerSlot = playerSlot });

            return e;
        }

        public static Entity CreateEnemy(Vector2 position, Texture2D texture, MovementStats stats, Entity target)
        {
            Entity e = CreateCharacter(position, texture, stats);

            e.AddComponent(new AIControl { Behaviour = AIBehaviour.Chase, Target = target, ThinkInterval = .1f });
            
            return e;
        }
    }
}

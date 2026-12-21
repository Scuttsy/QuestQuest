using ECS.Core;
using Microsoft.Xna.Framework;
using QuestQuest.Input;
using QuestQuest.Core.AI;
using System;


namespace QuestQuest.Core.Control
{
    // A human controlled entity. The slot decides which input device is used to control the player.
    public struct LocalPlayerControl : IComponentData
    {
        public int PlayerSlot;
    }

    // Computer controlled entity. HOlds AI's decision state. AIInputSystem converts to InputCommand every frame.
    public struct  AIControl : IComponentData
    {
        public AIBehaviour Behaviour;
        public Entity Target;
        public Vector2 Destination;
        public float ThinkInterval;
        public float ThinkTimer;
        public bool WantsAttack; // AI wants to attack the target, can be replaced with a more complex decision state if needed

        internal void MakeAChoice()
        {
            throw new NotImplementedException();
        }
    }

    // A human on another machine. Requires implementing a networked input system to send/receive input commands to/from the server/P2P_Network.
    public struct RemotePlayerControl : IComponentData
    {
        public byte ConnectionID;
        public InputCommand LastReceived; // repeated if a tick is late
    }
}

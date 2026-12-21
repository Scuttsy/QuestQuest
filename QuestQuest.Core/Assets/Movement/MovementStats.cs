
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECS.Core;

namespace QuestQuest.Core.Movement
{
    public struct MovementStats : IComponentData    
    {
        public float MaxSpeed;
        public float Acceleration;
        public float Deceleration;  
        public float DashSpeed;
    }
}

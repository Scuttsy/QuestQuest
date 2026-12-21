using System;

namespace ECS.Core
{
    public interface IComponentData
    {
    }

    [Flags]
    public enum ComponentMask :ulong
    {
        None                    = 0,
        Transform               = 1ul << 0,
        RigidBody               = 1ul << 1,
        Sprite                  = 1ul << 2,
        InputCommand            = 1ul << 3,
        LocalPlayerControl      = 1ul << 4,
        AIControl               = 1ul << 5,
        RemoteControl           = 1ul << 6,
        MovementStats           = 1ul << 7,
    }
}
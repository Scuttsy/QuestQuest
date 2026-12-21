using System;

namespace ECS.Core
{
    public readonly struct Entity : IEquatable<Entity>
    {
        public readonly uint Id { get; init; }
        public readonly uint Generation;

        public static Entity Create()
        {
            return Coordinator.Instance.CreateEntity();
        }

        public void AddComponent<T>(T component) where T : struct, IComponentData
        {
            Coordinator.Instance.AddComponent(this, component);
        }

        public ref T GetComponentReference<T>() where T : struct, IComponentData
        {
            return ref Coordinator.Instance.GetComponent<T>(this);
        }

        public T GetComponent<T>() where T : IComponentWrapper, new()
        {
            T t = new()
            {
                Owner = this
            };
            return t;
        }

        public void SetComponent<T>(T component) where T : struct, IComponentData
        {
            Coordinator.Instance.SetComponent<T>(this, component);
        }

        public void RemoveComponent<T>(T component) where T: struct, IComponentData
        {
            Coordinator.Instance.RemoveComponent<T>(this);
        }

        public void DestroySelf()
        {
            Coordinator.Instance.DestroyEntity(this);
        }

        public bool Equals(Entity other)
        {
            return Id == other.Id && Generation == other.Generation;
        }


    }
}
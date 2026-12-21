using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security;

namespace ECS.Core
{
    public enum SystemPhase { Input, Simulation, Late}
    public sealed class Coordinator
    {
        private static readonly Coordinator instance = new();

        private ComponentManager componentManager;
        private EntityManager entityManager;
        private SystemManager systemManager;

        private readonly List<IUpdateSystem>[] updatePhases =
        {
            new(),
            new(),
            new()
        };

        private List<IUpdateSystem> updateSystems;
        private List<IRenderSystem> renderSystems;

        private readonly Dictionary<Type, object> Resources = new();

        // The event queue is necessary to modify component arrays, and the global list of entities, without modifying
        // enumerators during iteration
        private Queue<Action> eventQueue;

        static Coordinator() { }

        private Coordinator()
        {
            // Managers
            componentManager = new();
            entityManager = new();
            systemManager = new();

            // System collections
            updateSystems = new();
            renderSystems = new();

            eventQueue = new();
        }

        public static Coordinator Instance => instance;

        // Entity methods

        public Entity CreateEntity()
        {
            return entityManager.Create();
        }

        public void DestroyEntity(Entity entity)
        {
            entityManager.Destroy(entity);

            eventQueue.Enqueue(() =>
            {
                componentManager.EntityDestroyed(entity);
                systemManager.EntityDestroyed(entity);
            });
        }

        // Component methods

        public void RegisterComponent<T>(ComponentMask componentMask) where T : struct, IComponentData
        {
            componentManager.RegisterComponent<T>(componentMask);
        }

        public void AddComponent<T>(Entity entity, T component) where T : struct,               IComponentData
        {
            eventQueue.Enqueue(() =>
            {
                componentManager.Add(entity, component);

                ComponentMask signature = entityManager.GetComponentMask(entity);
                signature |= componentManager.GetMask<T>();
                entityManager.SetComponentMask(entity, signature);

                systemManager.EntitySignatureChanged(entity, signature);
            });
        }

        public void RemoveComponent<T>(Entity entity) where T : struct, IComponentData
        {
            eventQueue.Enqueue(() =>
            {
                componentManager.Remove<T>(entity);

                ComponentMask signature = entityManager.GetComponentMask(entity);
                signature &= ~componentManager.GetMask<T>();
                entityManager.SetComponentMask(entity, signature);

                systemManager.EntitySignatureChanged(entity, signature);
            });
        }

        public ref T GetComponent<T>(Entity entity) where T : struct, IComponentData
        {
            return ref componentManager.Get<T>(entity);
        }

        public void SetComponent<T>(Entity entity, T component) where T : struct, IComponentData
        {
            eventQueue.Enqueue(() =>
            {
                componentManager.Set(entity, component);
            });
        }

        // System methods

        public void RegisterSystem<T>(SystemPhase phase = SystemPhase.Simulation) where T : ECSystem, new()
        {
            T system = systemManager.RegisterSystem<T>();
            systemManager.SetSignature<T>(system.ComponentMask);

            if (system is IUpdateSystem updateSystem)
            {
                updatePhases[(int)phase].Add(updateSystem);
            }

            if (system is IRenderSystem renderSystem)
            {
                renderSystems.Add(renderSystem);
            }
        }

        // Iteration methods

        public void Update(float deltaTime)
        {
            foreach (List<IUpdateSystem> phase in updatePhases)
            {
                foreach (IUpdateSystem system in phase)
                {
                    system.Update(deltaTime);
                }
            }
            ProcessEventQueue();
        }

        public void Render(SpriteBatch spriteBatch)
        {
            renderSystems.ForEach(rs => rs.Render(spriteBatch));
            ProcessEventQueue();
        }

        private void ProcessEventQueue()
        {
            while (eventQueue.TryDequeue(out Action action))
            {
                action();
            }
        }

        public void SetResource<T>(T resource) where T: class
        {
            Resources[typeof(T)] = resource;
        }
        
        public T GetResource<T>()
        {
            Debug.Assert(Resources.ContainsKey(typeof(T)), "Resource not registered before use, or didn't exist at all.");
            return (T)Resources[typeof(T)];
        }
    }


}
using System;
using Enemy;
using UnityEngine;

namespace EventBus
{
    /// <summary>
    /// This is a simple implementation of the event bus pattern
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class EventBus<T> where T: Event
    {
        public static event Action<T> OnEvent;

        public static void Publish(T pEvent)
        {
            OnEvent?.Invoke(pEvent);
        }
    }

    /// <summary>
    /// Base class for events, for this simple demonstration it is empty, more fields
    /// could be added in real projects, e.g. eventData
    /// </summary>
    public abstract class Event{}

    /// <summary>
    /// An event to notify all subscribers that care about money
    /// </summary>
    public class SpawnedPlayerEvent : Event
    {
        public GameObject player;
        //It's rare to see a constructor!
        public SpawnedPlayerEvent(GameObject player)
        {
            this.player = player;
        }
    }

    public class RequestEnemyTargetEvent : Event
    {
        public EnemyFSMController enemy;

        public RequestEnemyTargetEvent(EnemyFSMController enemy)
        {
            this.enemy = enemy;
        }
    }
    public class SetEnemyTargetEvent : Event
    {
        public Transform target;

        public SetEnemyTargetEvent(Transform target)
        {
            this.target = target;
        }
    }
    
    
}





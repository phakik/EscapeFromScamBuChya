using System;
using System.Collections.Generic;

public static class ObserverEventBus
{
    // Mapping 1 loại event type → list listeners của nó
    private static Dictionary<Type, List<Delegate>> eventTable = new();

    // Subscribe listener
    public static void Subscribe<T>(Action<T> listener)
    {
        Type eventType = typeof(T);

        if (!eventTable.ContainsKey(eventType))
        {
            eventTable[eventType] = new List<Delegate>();
        }

        eventTable[eventType].Add(listener);
    }

    // Unsubscribe listener
    public static void Unsubscribe<T>(Action<T> listener)
    {
        Type eventType = typeof(T);

        if (eventTable.ContainsKey(eventType))
        {
            eventTable[eventType].Remove(listener);
        }
    }

    // Publish event
    public static void Publish<T>(T eventData)
    {
        Type eventType = typeof(T);

        if (!eventTable.ContainsKey(eventType))
            return;

        foreach (Delegate del in eventTable[eventType])
        {
            if (del is Action<T> callback)
            {
                callback(eventData);
            }
        }
    }
}

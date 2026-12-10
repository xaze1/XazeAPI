// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using System;
using System.Collections.Generic;
using System.Reflection;
using LabApi.Events;
using LabApi.Events.CustomHandlers;

namespace XazeAPI.API.Events.Handler;

public static class XazeHandlerManager
{
    public static bool Initialized { get; private set; }
    public static readonly LabEvent RegisterPluginEvents = new();
    public static readonly LabEvent RegisterEventHandlers = new();
    
    private struct PluginEvent(string method, LabEvent @event)
    {
        public readonly string methodDelegate = method;
        public readonly LabEvent Event = @event;
    }

    private static readonly List<PluginEvent> Events = new();
  
    public static void RegisterEventsHandler<T>(T handler) where T : XazeEventHandler
    {
      CustomHandlersManager.RegisterEventsHandler(handler);
      Type type = handler.GetType();
      RegisterEvents(handler, type);
    }

    public static void UnregisterEventsHandler<T>(T handler) where T : XazeEventHandler
    {
        foreach (var internalEvent in handler.InternalEvents) 
            internalEvent.Key.Remove(internalEvent.Value);
        
        handler.InternalEvents.Clear();
    }

    public static void AddEvent(string method, Type type, string name)
    {
        var field = type.GetField(name);
        if (field.GetValue(null) is not LabEvent @event)
            return;
        
        Events.Add(new PluginEvent(method, @event));
    }

    public static void CheckEvent<T>(
      T handler,
      Type handlerType,
      string methodDelegate,
      LabEvent key)
      where T : XazeEventHandler
    {
        MethodInfo method = handlerType.GetMethod(methodDelegate, BindingFlags.Instance | BindingFlags.Public);
        if (method == null || !IsOverride(method))
            return;
        
        var genericArguments = key.GetType().GetGenericArguments();
        var handler1 = Delegate.CreateDelegate(genericArguments.Length == 0 ? typeof(LabEventHandler) : typeof(LabEventHandler<>).MakeGenericType(genericArguments[0]), handler, method);

        var priority = LabEvent.GetPriority(handler1);
        key.Add(handler1, priority);
        handler.InternalEvents.Add(key, handler1);
    }

    public static bool IsOverride(MethodInfo method)
    {
        return method.GetBaseDefinition().DeclaringType != method.DeclaringType;
    }

    public static void RegisterEvents<T>(T handler, Type handlerType) where T : XazeEventHandler
    {
        foreach(var pluginEvent in Events)
        {
            CheckEvent(handler, handlerType, pluginEvent.methodDelegate, pluginEvent.Event);
        }
    }

    internal static void InitializeEvents()
    {
        AddEvent(nameof(XazeEventHandler.OnPlayerHearingFakePlayer), typeof(XazeEvents), nameof(XazeEvents.HearingFake));
        AddEvent(nameof(XazeEventHandler.OnPlayerScaleChanging), typeof(XazeEvents), nameof(XazeEvents.ScaleChanging));
        AddEvent(nameof(XazeEventHandler.OnHurting), typeof(XazeEvents), nameof(XazeEvents.Hurting));
        
        RegisterPluginEvents.Invoke();
        Initialized = true;
    }

    internal static void InternalInvoke()
    {
        RegisterEventHandlers.Invoke();
    }
}
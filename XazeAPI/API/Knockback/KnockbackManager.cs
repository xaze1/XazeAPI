// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using LabApi.Features.Wrappers;
using PlayerRoles.FirstPersonControl;
using RelativePositioning;
using UnityEngine;
using XazeAPI.API.Events;
using XazeAPI.API.Events.Handler;

namespace XazeAPI.API.Knockback;

public static class KnockbackManager
{
    private class KnockbackData
    {
        public WaypointToy Waypoint { get; init; }
        public List<Features.Knockbacks.Knockback> Knockbacks { get; } = new();
    }
    
    private static Dictionary<string, KnockbackData> List { get; } = new();
    
    internal static void Init()
    {
        StaticUnityMethods.OnFixedUpdate += UpdateKnockback;
    }

    public static void Add(Player plr, Features.Knockbacks.Knockback knockback)
    {
        if (!List.TryGetValue(plr.UserId, out var knockbackData))
        {
            knockbackData = new()
            {
                Waypoint = WaypointToy.Create(plr.Position)
            };
            knockbackData.Waypoint.BoundsSize = new Vector3(0.2f, 0.1f, 0.2f);
            List.Add(plr.UserId, knockbackData);
        }
        
        knockbackData.Knockbacks.Add(knockback);
    }

    private static void UpdateKnockback()
    {
        float deltaTime = Time.fixedDeltaTime;

        foreach (var (userId, knockbackData) in List.ToArray())
        {
            var waypointPos = knockbackData.Waypoint.Position;
            for (int i = knockbackData.Knockbacks.Count - 1; i >= 0; i--)
            {
                var knockback = knockbackData.Knockbacks[i];
                waypointPos += knockback.Update(deltaTime);
                
                if (!knockback.IsFinished)
                    continue;
                knockbackData.Knockbacks.RemoveAt(i);
            }

            if (Player.TryGet(userId, out var plr) && plr is { IsNpc: true, RoleBase: IFpcRole fpcRole })
                fpcRole.FpcModule.Motor.ReceivedPosition = new RelativePosition(waypointPos);
            
            knockbackData.Waypoint.Position = waypointPos;
            
            if (knockbackData.Knockbacks.Count != 0)
                continue;
            knockbackData.Waypoint.Destroy();
            List.Remove(userId);
        }
    }
}
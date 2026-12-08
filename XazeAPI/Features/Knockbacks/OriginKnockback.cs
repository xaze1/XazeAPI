// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System.Linq;
using LabApi.Features.Wrappers;
using PlayerRoles.FirstPersonControl;
using UnityEngine;
using XazeAPI.API.Knockback;

namespace XazeAPI.Features.Knockbacks;

public class OriginKnockback(Vector3 origin, float force, float radius, float drag = 2f)
{
    public Vector3 Origin { get; set; } = origin;
    public float Force { get; set; } = force;
    public float Radius { get; set; } = radius;
    public float LinearDrag { get; set; } = drag;

    public void Add() => Add(Player.ReadyList.Where(plr => !plr.IsDestroyed && plr.IsAlive).ToArray());
    public void Add(params Player[] plrs)
    {
        if (Radius <= 0)
            return;
        
        foreach (var player in plrs)
        {
            if (player is not { IsDestroyed: false, RoleBase: IFpcRole })
                continue;
            
            var direction = player.Position - Origin;
            float distance = direction.magnitude;

            if (distance >= Radius || distance <= 0.001f)
                continue;
            
            var strength = 1f - distance / Radius;
            var velocity = direction.NormalizeIgnoreY() * (Force * strength);
            
            KnockbackManager.Add(player, new Knockback(velocity, Mathf.Max(1f, LinearDrag)));
        }
    }
}
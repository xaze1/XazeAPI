// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using LabApi.Features.Wrappers;
using UnityEngine;
using XazeAPI.API.Extensions;
using XazeAPI.API.Knockback;

namespace XazeAPI.Features.Knockbacks;

public class Knockback(Vector3 velocity, float drag = 2f)
{
    public bool IsFinished => 
        LinearVelocity.x * LinearVelocity.x + 
        LinearVelocity.z * LinearVelocity.z < 0.01f;
    
    public Vector3 LinearVelocity { get; set; } = velocity;
    public float LinearDrag { get; set; } = drag;

    public Vector3 Update(float deltaTime)
    {
        var displacement = LinearVelocity * deltaTime;

        var damping = Mathf.Exp(-LinearDrag * deltaTime);
        LinearVelocity = new Vector3(
            LinearVelocity.x * damping,
            LinearVelocity.y,
            LinearVelocity.z * damping
        );
        
        return displacement;
    }

    public void Add(params Player[] plrs)
    {
        plrs.Do(plr => KnockbackManager.Add(plr, this));
    }
}
// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System.Collections.Generic;
using UnityEngine;

namespace XazeAPI.Features.Model.Schematics;

public sealed class AnimationDefinition
{
    public string Name { get; set; }
    public bool IsLooping { get; set; }
    public List<AnimationStateDefinition> States { get; set; } = new();
}

public sealed class AnimationStateDefinition
{
    public int ObjectId { get; set; }
    public List<AnimationKeyframe<Vector3>> Position { get; set; } = new();
    public List<AnimationKeyframe<Quaternion>> Rotation { get; set; } = new();
    public List<AnimationKeyframe<Vector3>> Scale { get; set; } = new();
    
    public List<AnimationKeyframe<Color>> Color { get; set; } = new();
    
    public List<AnimationKeyframe<float>> Intensity { get; set; } = new();
    public List<AnimationKeyframe<float>> Range { get; set; } = new();
    
    public List<AnimationKeyframe<float>> SpotAngle { get; set; } = new();
    public List<AnimationKeyframe<float>> InnerSpotAngle { get; set; } = new();
}

public sealed class AnimationKeyframe<T>
{
    public double Time { get; set; }
    public T Value { get; set; }
}
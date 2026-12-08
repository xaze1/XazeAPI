// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System.Collections.Generic;
using JetBrains.Annotations;
using XazeAPI.Features.Model.Animating;

namespace XazeAPI.Features.Model.Schematics;

public sealed class AnimationTransitionDefinition
{
    public string Name { get; set; }
    [CanBeNull] public string SourceAnimation { get; set; } = null;
    public string TargetAnimation { get; set; }

    public double TransitionDuration { get; set; } = 0.2f;
    
    public bool HasExitTime { get; set; }
    public double ExitTime { get; set; } = 0.9f;
    
    public List<TransitionConditionDefinition> Conditions { get; set; } = new();
}

public sealed class TransitionConditionDefinition
{
    public string ParameterName { get; set; }
    public object TargetValue { get; set; }
    public ConditionMode Mode { get; set; } = ConditionMode.Equals;
}
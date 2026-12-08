// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using UnityEngine;

namespace XazeAPI.Features.Model.Schematics.Properties;

public sealed class LightProperty : BlockProperty
{
    public Color Color { get; set; }
    public LightType LightType { get; set; }
    public LightShadows ShadowType { get; set; }
    
    public float Intensity { get; set; }
    public float Range { get; set; }
    public float ShadowStrength { get; set; }
    
    public float SpotAngle { get; set; }
    public float InnerSpotAngle { get; set; }
}
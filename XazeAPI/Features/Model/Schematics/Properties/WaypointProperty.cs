// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using UnityEngine;

namespace XazeAPI.Features.Model.Schematics.Properties;

public sealed class WaypointProperty : BlockProperty
{
    public Vector3 BoundsSize { get; set; }
    public float PriorityBias { get; set; }
    public bool VisualizeBounds { get; set; }
}
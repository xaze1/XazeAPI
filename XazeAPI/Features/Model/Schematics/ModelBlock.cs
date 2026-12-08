// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using UnityEngine;
using XazeAPI.Features.Model.Schematics.Properties;

namespace XazeAPI.Features.Model.Schematics;

public sealed class ModelBlock
{
    public string Name { get; set; }
    public int ObjectId { get; set; }
    public int? ParentId { get; set; }
    
    public Vector3 Position { get; set; }
    public Quaternion Rotation { get; set; }
    public Vector3 Scale { get; set; } = new(1, 1, 1);
    
    public int BlockType { get; set; }
    public BlockProperty Properties { get; set; }
}
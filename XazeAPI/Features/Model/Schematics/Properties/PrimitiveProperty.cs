// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using AdminToys;
using UnityEngine;

namespace XazeAPI.Features.Model.Schematics.Properties;

public sealed class PrimitiveProperty : BlockProperty
{
    public PrimitiveToyType PrimitiveType { get; set; }
    public Color Color { get; set; }
    public PrimitiveFlags PrimitiveFlags { get; set; }
}
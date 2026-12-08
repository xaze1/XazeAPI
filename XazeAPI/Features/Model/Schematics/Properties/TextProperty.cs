// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using UnityEngine;

namespace XazeAPI.Features.Model.Schematics.Properties;

public sealed class TextProperty : BlockProperty
{
    public Vector2 DisplaySize { get; set; }
    public string TextFormat { get; set; }
    public string[] Arguments { get; set; }
}
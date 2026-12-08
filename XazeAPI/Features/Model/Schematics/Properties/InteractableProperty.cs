// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using AdminToys;

namespace XazeAPI.Features.Model.Schematics.Properties;

public sealed class InteractableProperty : BlockProperty
{
    public float InteractionDuration { get; set; }
    public InvisibleInteractableToy.ColliderShape ColliderShape { get; set; }
}
// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using System;
using UnityEngine;

namespace XazeAPI.API.Extensions
{
    using System.Drawing;

    public static class ColorExtensions
    {
        public static string ToHex(this Color c) => $"{c.R:X2}{c.G:X2}{c.B:X2}{c.A:X2}";
        public static string ToHex(this UnityEngine.Color c)
        {
            byte r = (byte)Math.Round(
                Mathf.Clamp01(c.r) * 255f
            );
            byte g = (byte)Math.Round(
                Mathf.Clamp01(c.g) * 255f
            );
            byte b = (byte)Math.Round(
                Mathf.Clamp01(c.b) * 255f
            );
            byte a = (byte)Math.Round(
                Mathf.Clamp01(c.a) * 255f
            );

            return $"{r:X2}{g:X2}{b:X2}{a:X2}";
        }
    }
}

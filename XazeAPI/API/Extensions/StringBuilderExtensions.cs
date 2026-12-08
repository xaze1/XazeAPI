// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System.Text;

namespace XazeAPI.API.Extensions;

public static class StringBuilderExtensions
{
    extension(StringBuilder sb)
    {
        public StringBuilder SetColor(System.Drawing.Color color)
            => sb.Append("<color=#" + color.ToHex() + ">");

        public StringBuilder CloseColor()
            => sb.Append("</color>");
    }
}
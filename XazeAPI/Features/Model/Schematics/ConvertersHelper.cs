// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace XazeAPI.Features.Model.Schematics;

public static class ConvertersHelper
{
    public static JToken GetToken(this JObject json, string name)
    {
        return json.GetValue(
            name,
            StringComparison.OrdinalIgnoreCase);
    }

    public static T ReadValue<T>(
        this JObject json,
        string name,
        JsonSerializer serializer,
        T defaultValue = default)
    {
        var token = json.GetToken(name);
        if (token == null || token.Type == JTokenType.Null)
            return defaultValue;

        return token.ToObject<T>(serializer);
    }
}
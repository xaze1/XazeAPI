// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;
using XazeAPI.API.Extensions;

namespace XazeAPI.Features.Model.Schematics.Converters;

public sealed class ColorConverter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var color = (Color)value;
        writer.WriteValue(ColorExtensions.ToHex(color));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return Color.white;
        
        var hex = (string)reader.Value;
        if (hex.IsNullOrWhiteSpace())
            throw new JsonSerializationException("Color cannot be empty.");
        
        hex = hex.Trim().TrimStart('#');
        if (hex.Length != 6 && hex.Length != 8)
            throw new JsonSerializationException(
            "Color must be RRGGBB or RRGGBBAA hexadecimal.");

        if (!uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint rgba))
            throw new JsonSerializationException("Invalid hexadecimal color: " + hex);

        byte r, g, b, a;
        if (hex.Length == 6)
        {
            r = (byte)(rgba >> 16);
            g = (byte)(rgba >> 8);
            b = (byte)rgba;
            a = 255;
        }
        else
        {
            r = (byte)(rgba >> 24);
            g = (byte)(rgba >> 16);
            b = (byte)(rgba >> 8);
            a = (byte)rgba;
        }
        
        const float factor = 1f / 255f;
        return new Color(
            r * factor,
            g * factor,
            b * factor,
            a * factor
        );
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(Color);
    }
}
// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using Newtonsoft.Json;
using UnityEngine;

namespace XazeAPI.Features.Model.Schematics.Converters;

public class Vector2Converter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        Vector2 vector2 = (Vector2)value;
        
        writer.WriteStartObject();
        
        writer.WritePropertyName("x");
        writer.WriteValue(vector2.x);
        
        writer.WritePropertyName("y");
        writer.WriteValue(vector2.y);
        
        writer.WriteEndObject();
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return Vector2.zero;

        var values = Newtonsoft.Json.Linq.JObject.Load(reader);

        return new Vector2(
            values.ReadValue<float>("x", serializer),
            values.ReadValue<float>("y", serializer)
        );
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(Vector2);
    }
}
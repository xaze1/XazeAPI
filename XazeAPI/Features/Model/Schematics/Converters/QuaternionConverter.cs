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

public sealed class QuaternionConverter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        Quaternion quaternion = (Quaternion)value;
        
        writer.WriteStartObject();
        
        writer.WritePropertyName("x");
        writer.WriteValue(quaternion.x);
        
        writer.WritePropertyName("y");
        writer.WriteValue(quaternion.y);
        
        writer.WritePropertyName("z");
        writer.WriteValue(quaternion.z);
        
        writer.WritePropertyName("w");
        writer.WriteValue(quaternion.w);
        
        writer.WriteEndObject();
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return Quaternion.identity;

        var values = Newtonsoft.Json.Linq.JObject.Load(reader);

        return new Quaternion(
            values.ReadValue<float>("x", serializer),
            values.ReadValue<float>("y", serializer),
            values.ReadValue<float>("z", serializer),
            values.ReadValue<float>("w", serializer, 1f)
        );
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(Quaternion);
    }
}
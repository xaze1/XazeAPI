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

public sealed class Vector3Converter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        Vector3 vector3 = (Vector3)value;
        
        writer.WriteStartObject();
        
        writer.WritePropertyName("x");
        writer.WriteValue(vector3.x);
        
        writer.WritePropertyName("y");
        writer.WriteValue(vector3.y);
        
        writer.WritePropertyName("z");
        writer.WriteValue(vector3.z);
        
        writer.WriteEndObject();
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return Vector3.zero;

        var values = Newtonsoft.Json.Linq.JObject.Load(reader);

        return new Vector3(
            values.ReadValue<float>("x", serializer),
            values.ReadValue<float>("y", serializer),
            values.ReadValue<float>("z", serializer)
            );
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(Vector3);
    }
}
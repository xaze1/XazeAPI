// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using XazeAPI.Features.Model.Schematics.Properties;

namespace XazeAPI.Features.Model.Schematics.Converters;

public sealed class ModelBlockConverter : JsonConverter
{
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        if (value == null)
        {
            writer.WriteNull();
            return;
        }
        
        var block = (ModelBlock)value;
        var json = new JObject
        {
            ["Name"] = block.Name == null
                ? JValue.CreateNull()
                : new JValue(block.Name),

            ["ObjectId"] = block.ObjectId,

            ["ParentId"] = block.ParentId.HasValue
                ? new JValue(block.ParentId.Value)
                : JValue.CreateNull(),

            ["Position"] = JToken.FromObject(
                block.Position, serializer),

            ["Rotation"] = JToken.FromObject(
                block.Rotation, serializer),

            ["Scale"] = JToken.FromObject(
                block.Scale, serializer),

            ["BlockType"] = block.BlockType,

            ["Properties"] = block.Properties == null
                ? JValue.CreateNull()
                : JToken.FromObject(block.Properties, serializer)
        };
        json.WriteTo(writer);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return null;

        var json = JObject.Load(reader);
        var block = new ModelBlock
        {
            Name = json.ReadValue<string>("Name", serializer),
            
            ObjectId = json.ReadValue<int>("ObjectId", serializer),
            ParentId = json.ReadValue<int?>("ParentId", serializer),
            
            Position = json.ReadValue<Vector3>("Position", serializer),
            Rotation = json.ReadValue<Quaternion>("Rotation", serializer),
            Scale = json.ReadValue<Vector3>("Scale", serializer, Vector3.one),
            
            BlockType = json.ReadValue<int>("BlockType", serializer)
        };

        var properties = json.GetToken("Properties");
        if (properties == null || properties.Type == JTokenType.Null)
        {
            block.Properties = null;
            return block;
        }

        Type propertyType = block.BlockType switch
        {
            0 => typeof(PrimitiveProperty),
            1 => typeof(LightProperty),
            2 => typeof(TextProperty),
            3 => typeof(InteractableProperty),
            4 => typeof(WaypointProperty),
            _ => throw new JsonSerializationException($"Invalid BlockType '{block.BlockType}' " +
                                                      $"on block '{block.Name}'.")
        };

        block.Properties = (BlockProperty)properties.ToObject(propertyType, serializer);
        return block;
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ModelBlock);
    }
}
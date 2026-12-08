// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using System.Collections.Generic;
using System.IO;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Paths;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using XazeAPI.Features.Model.Animating;
using XazeAPI.Features.Model.Animating.States;
using XazeAPI.Features.Model.ModelParts;
using XazeAPI.Features.Model.Schematics.Converters;
using XazeAPI.Features.Model.Schematics.Properties;

namespace XazeAPI.Features.Model.Schematics;

public sealed class ModelSchematic : ModelBase
{
    private static DirectoryInfo SchematicsPath { get; } = PathManager.LabApi.CreateSubdirectory("XazeAPI").CreateSubdirectory("Schematics");

    public AnimationController AnimationController { get; } = new();
    
    public int RootObjectId { get; set; } = int.MinValue;
    public List<ModelBlock> Blocks { get; set; } = new();
    private Dictionary<int, ModelPart> PartByObjectId { get; } = new();

    public List<AnimationDefinition> Animations { get; set; } = new();
    public List<AnimationTransitionDefinition> AnimationTransitions { get; set; } = new();
    
    protected override void OnSpawn(Vector3 position, Quaternion rotation)
    {
        foreach (var block in Blocks)
            ParseBlock(block);

        foreach (var block in Blocks)
        {
            if (block.ObjectId == RootObjectId)
                continue;
            
            if (!block.ParentId.HasValue || !PartByObjectId.TryGetValue(block.ObjectId, out var part) || !PartByObjectId.TryGetValue(block.ParentId.Value, out var parent))
                continue;
            
            part.WithParent(parent);
        }

        BuildAnimations();
    }

    protected override void OnDestroy()
    {
        PartByObjectId.Clear();
    }

    public static ModelSchematic Create(string schematicName)
    {
        if (!schematicName.EndsWith(".json"))
            schematicName += ".json";
        
        var path = Path.Combine(SchematicsPath.FullName, schematicName);
        if (!File.Exists(path))
            throw new FileNotFoundException("Schematic does not exist", schematicName);

        var schematic = JsonConvert.DeserializeObject<ModelSchematic>(File.ReadAllText(path), JsonSettings);
        if (schematic == null)
            throw new JsonSerializationException(
                "Failed to deserialize schematic's json"
            );

        schematic.Validate();
        return schematic;
    }

    private void Validate()
    {
        if (RootObjectId == int.MinValue)
            throw new FormatException("Schematic has no Root Object!");
        
        if (Blocks == null || Blocks.Count == 0)
            throw new FormatException("Schematic contains no blocks.");
        
        var objectIds = new HashSet<int>();
        foreach (var block in Blocks)
        {
            if (block == null)
                throw new FormatException("Schematic contains a null block.");
            
            if (!objectIds.Add(block.ObjectId))
                throw new FormatException("Duplicate ObjectId found on: " + block.Name);
                
            if (block.Properties == null)
                throw new FormatException("Schematic block has invalid properties: " + block.Name);
            
            if (!block.ParentId.HasValue || block.ObjectId != block.ParentId.Value)
                continue;
            throw new FormatException("Schematic block can't be parented to itself: " + block.Name);
        }
    }

    private void ParseBlock(ModelBlock block)
    {
        switch (block.BlockType)
        {
            case 4:
                WithWaypoint(w =>
                {
                    if (!PartByObjectId.TryAdd(block.ObjectId, w))
                        throw new  FormatException("Block with duplicate ObjectId: " + block.Name);
                    
                    w.WithPosition(block.Position);
                    w.WithRotation(block.Rotation);
                    w.WithScale(block.Scale);

                    if (block.Properties is not WaypointProperty waypointProp)
                        throw new FormatException("Waypoint Block has invalid properties");

                    w.BoundsSize = waypointProp.BoundsSize;
                    w.PriorityBias = waypointProp.PriorityBias;
                    w.VisualizeBounds = waypointProp.VisualizeBounds;
                });
                break;
            
            case 3:
                WithInteractable(i =>
                {
                    if (!PartByObjectId.TryAdd(block.ObjectId, i))
                        throw new  FormatException("Block with duplicate ObjectId: " + block.Name);
                    
                    i.WithPosition(block.Position);
                    i.WithRotation(block.Rotation);
                    i.WithScale(block.Scale);
                    
                    if (block.Properties is not InteractableProperty interactableProp)
                        throw new FormatException("Interactable Block has invalid properties");

                    i.InteractionDuration = interactableProp.InteractionDuration;
                    i.Shape = interactableProp.ColliderShape;
                });
                break;
            
            case 2:
                WithText(t =>
                {
                    if (!PartByObjectId.TryAdd(block.ObjectId, t))
                        throw new  FormatException("Block with duplicate ObjectId: " + block.Name);
                    
                    t.WithPosition(block.Position);
                    t.WithRotation(block.Rotation);
                    t.WithScale(block.Scale);
                    
                    if (block.Properties is not TextProperty textProp)
                        throw new FormatException("Text Block has invalid properties");

                    t.DisplaySize = textProp.DisplaySize;
                    t.TextFormat = textProp.TextFormat;
                    t.WithArguments(textProp.Arguments);
                });
                break;
            
            case 1:
                WithLight(l =>
                {
                    if (!PartByObjectId.TryAdd(block.ObjectId, l))
                        throw new  FormatException("Block with duplicate ObjectId: " + block.Name);
                    
                    l.WithPosition(block.Position);
                    l.WithRotation(block.Rotation);
                    l.WithScale(block.Scale);
                    
                    if (block.Properties is not LightProperty lightProp)
                        throw new FormatException("Light Block has invalid properties");
                    
                    l.WithColor(lightProp.Color);
                    l.WithType(lightProp.LightType);
                    l.ShadowType = lightProp.ShadowType;
                    
                    l.WithIntensity(lightProp.Intensity);
                    l.WithRange(lightProp.Range);
                    
                    l.ShadowStrength = lightProp.ShadowStrength;
                });
                break;
            
            case 0:
                WithPrimitive(p =>
                {
                    if (!PartByObjectId.TryAdd(block.ObjectId, p))
                        throw new  FormatException("Block with duplicate ObjectId: " + block.Name);
                    
                    p.WithPosition(block.Position);
                    p.WithRotation(block.Rotation);
                    p.WithScale(block.Scale);
                    
                    if (block.Properties is not PrimitiveProperty primProp)
                        throw new FormatException("Primitive Block has invalid properties");
                    
                    p.WithColor(primProp.Color);
                    p.WithFlags(primProp.PrimitiveFlags);
                    p.WithType(primProp.PrimitiveType);
                });
                break;
            
            default:
                throw new FormatException("Schematic Block has a invalid block type: " + block.Name);
        }
    }

    private void BuildAnimations()
    {
        foreach (var definition in Animations)
        {
            var states = new List<ObjectState>();
            foreach (var stateDefinition in definition.States)
            {
                if (!PartByObjectId.TryGetValue(stateDefinition.ObjectId, out var part))
                    throw new FormatException($"Animation `{definition.Name}` references unknown ObjectId: " + stateDefinition.ObjectId);
                
                var hasTransform = stateDefinition.Position.Count > 0 || 
                                   stateDefinition.Rotation.Count > 0 || 
                                   stateDefinition.Scale.Count > 0;
                
                var hasColor = stateDefinition.Color.Count > 0;
                var hasLightProperties = stateDefinition.Intensity.Count > 0 || 
                                         stateDefinition.Range.Count > 0 ||
                                         stateDefinition.SpotAngle.Count > 0 ||
                                         stateDefinition.InnerSpotAngle.Count > 0;
                
                if (!hasTransform && !hasColor && !hasLightProperties)
                    continue;

                ObjectState state = part switch
                {
                    PrimitivePart primitivePart => new PrimitiveState(primitivePart.Part),
                    LightPart lightPart => new LightState(lightPart.Part),
                    _ => new ObjectState(part.Part.GameObject)
                };

                if (stateDefinition.Position.Count > 0)
                    state.WithPosition(BuildCurve(
                        AnimationCurves.Position(),
                        stateDefinition.Position
                    ));

                if (stateDefinition.Rotation.Count > 0)
                    state.WithRotation(BuildCurve(
                        AnimationCurves.Rotation(),
                        stateDefinition.Rotation
                    ));

                if (stateDefinition.Scale.Count > 0)
                    state.WithScale(BuildCurve(
                        AnimationCurves.Scale(),
                        stateDefinition.Scale
                    ));

                if (stateDefinition.Color.Count > 0)
                    state.Curves["Color"] = BuildCurve(
                        AnimationCurves.Color(),
                        stateDefinition.Color
                    );

                
                if (stateDefinition.Intensity.Count > 0)
                    state.Curves[nameof(LightSourceToy.Intensity)] = BuildCurve(
                        AnimationCurves.Float(),
                        stateDefinition.Intensity
                    );

                if (stateDefinition.Range.Count > 0)
                    state.Curves[nameof(LightSourceToy.Range)] = BuildCurve(
                        AnimationCurves.Float(),
                        stateDefinition.Range
                    );

                if (stateDefinition.SpotAngle.Count > 0)
                    state.Curves[nameof(LightSourceToy.SpotAngle)] = BuildCurve(
                        AnimationCurves.Float(),
                        stateDefinition.SpotAngle
                    );

                if (stateDefinition.InnerSpotAngle.Count > 0)
                    state.Curves[nameof(LightSourceToy.InnerSpotAngle)] = BuildCurve(
                        AnimationCurves.Float(),
                        stateDefinition.InnerSpotAngle
                    );

                if (state.Curves.Count > 0)
                    states.Add(state);
            }
            
            if (states.Count == 0)
                continue;
            
            var animation = Animation.Create(states.ToArray());
            animation.IsLooping = definition.IsLooping;
            AnimationController.AddAnimation(definition.Name, animation);
        }

        foreach (var definition in AnimationTransitions)
        {
            var transition = new AnimationTransition(
                definition.TargetAnimation,
                definition.TransitionDuration,
                definition.SourceAnimation)
            {
                HasExitTime = definition.HasExitTime,
                ExitTime = definition.ExitTime,
            };

            foreach (var condition in definition.Conditions)
            {
                transition.AddCondition(
                    condition.ParameterName,
                    condition.TargetValue,
                    condition.Mode);
            }
            
            AnimationController.AddTransition(definition.Name, transition);
        }
    }
    
    private static AnimationCurve<T> BuildCurve<T>(
        AnimationCurve<T> curve,
        IEnumerable<AnimationKeyframe<T>> keyframes)
    {
        foreach (var keyframe in keyframes)
            curve.AddKey(keyframe.Time, keyframe.Value);

        return curve;
    }

    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Converters =
        {
            new ModelBlockConverter(),
            new StringEnumConverter(),
            new Vector3Converter(),
            new Vector2Converter(),
            new QuaternionConverter(),
            new ColorConverter(),
        }
    };
}
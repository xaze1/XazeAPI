// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using LabApi.Events;
using LabApi.Events.Handlers;

namespace XazeAPI.API.Events.Handler;

public static class XazeEvents 
{
    public static readonly LabEvent<PlayerHearingFakePlayer> HearingFake = new();
    public static void OnPlayerHearingFake(PlayerHearingFakePlayer args)
    {
        HearingFake?.Invoke(args);
    }
    
    public static readonly LabEvent<PreventHitmarkerEvent> PreventHitmarker = new();
    public static void OnServerPreventHitmarker(PreventHitmarkerEvent args)
    {
        PreventHitmarker?.Invoke(args);
    }
    
    public static readonly LabEvent<PlayerScaleChanging> ScaleChanging = new();
    public static void OnPlayerScaleChanging(PlayerScaleChanging args)
    {
        ScaleChanging?.Invoke(args);
    }
    
    public static readonly LabEvent<PlayerHurting> Hurting = new();
    public static void OnHurting(PlayerHurting args)
    {
        Hurting?.Invoke(args);
    }
}
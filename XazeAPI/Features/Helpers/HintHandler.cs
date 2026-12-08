// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using System.Collections.Generic;
using System.Linq;
using System.Text;
using Hints;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using RueI.API;
using RueI.API.Elements;
using RueI.API.Elements.Parameters;

namespace XazeAPI.Features.Helpers
{
    public static class HintHelper
    {
        // References
        public static readonly Tag BroadcastRef = new("Xaze-BroadcastRef");
        
        // Dictionaries
        private static readonly Dictionary<ReferenceHub, Tag> elementReferences = new();
        private static readonly Dictionary<ReferenceHub, Dictionary<Tag, CoroutineHandle>> delays = new();

        // Methods
        public static void updateDisplay(this ReferenceHub hub)
        {
            var display = RueDisplay.Get(hub);
            display.Update();
        }
        
        public static void updateDisplay(this Player plr)
        {
            var display = RueDisplay.Get(plr.ReferenceHub);
            display.Update();
        }

        public static Tag DisplayHint(this ReferenceHub hub, string Text, float duration, float position, Tag givenReference = null, params ContentParameter[] hintParameters)
        {
            var display = RueDisplay.Get(hub);

            Tag elementReference = givenReference;
            
            if ((givenReference?.Equals(null)?? true) && !elementReferences.TryGetValue(hub, out elementReference))
                elementReference = new();

            elementReferences[hub] = elementReference;

            BasicElement displayElement = new BasicElement(position, Text) { Parameters = hintParameters };
            display.Show(elementReference, displayElement);
            display.Update();

            if (duration <= 0) return elementReference;

            if (delays.TryGetValue(hub, out var handles))
            {
                if (handles.TryGetValue(elementReference, out var handle))
                    Timing.KillCoroutines(handle);
            }
            else
                delays[hub] = [];
            
            delays[hub][elementReference] = Timing.CallDelayed(duration, () =>
            {
                display.Remove(elementReference);
                elementReferences.Remove(hub);
                delays[hub]?.Remove(elementReference);
                display.Update();
            });

            return elementReference;
        }

        public static Tag DisplayHint(this ReferenceHub hub, string Text, float duration, Tag givenReference = null, params ContentParameter[] hintParameters) =>
            DisplayHint(hub, Text, duration, 275f, givenReference, hintParameters);

        public static Tag DisplayHint(this ReferenceHub hub, string Text, Tag givenReference = null, float position = 275f, params ContentParameter[] hintParameters) =>
            DisplayHint(hub, Text, 5f, position, givenReference, hintParameters);

        public static Tag DisplayHint(this ReferenceHub hub, string Text, float duration, params ContentParameter[] hintParameters) =>
            DisplayHint(hub, Text, duration, 275f, null, hintParameters);

        public static Tag DisplayHint(this ReferenceHub hub, string Text, Tag givenReference = null, params ContentParameter[] hintParameters) =>
            DisplayHint(hub, Text, 5f, 275f, givenReference, hintParameters);

        public static Tag DisplayHint(this ReferenceHub hub, string Text, params ContentParameter[] hintParameters) =>
            DisplayHint(hub, Text, 5f, 275f, null, hintParameters);

        public static Tag DisplayHint(this Player player, string Text, float duration = 5f, float position = 275f, Tag givenReference = null, params ContentParameter[] hintParameters)
        {
            return player.ReferenceHub.DisplayHint(Text, duration, position, givenReference, hintParameters);
        }

        public static Tag DisplayHint(this Player player, string Text, float duration = 5f, Tag givenReference = null, params ContentParameter[] hintParameters) =>
            DisplayHint(player.ReferenceHub, Text, duration, 275f, givenReference, hintParameters);

        public static Tag DisplayHint(this Player player, string Text, float duration = 5f, params ContentParameter[] hintParameters) =>
            DisplayHint(player.ReferenceHub, Text, duration, 275f, null, hintParameters);

        public static Tag DisplayHint(this Player player, string Text, Tag givenReference = null, float position = 275f, params ContentParameter[] hintParameters) =>
            DisplayHint(player.ReferenceHub, Text, 5f, position, givenReference, hintParameters);

        public static Tag DisplayHint(this Player player, string Text, Tag givenReference = null, params ContentParameter[] hintParameters) =>
            DisplayHint(player.ReferenceHub, Text, 5f, 275f, givenReference, hintParameters);

        public static Tag DisplayHint(this Player player, string Text, params ContentParameter[] hintParameters) =>
            DisplayHint(player.ReferenceHub, Text, 5f, 275f, null, hintParameters);

        public static Tag DisplayBroadcast(this ReferenceHub hub, string Text, float duration = 5, params ContentParameter[] hintParameters)
        {
            hub.SendBroadcast(" ", (ushort)duration, Broadcast.BroadcastFlags.Normal, true);
            return hub.DisplayHint(Text, duration, 950, BroadcastRef, hintParameters);
        }

        public static Tag DisplayBroadcast(this ReferenceHub hub, StringBuilder sb, float duration = 5, params ContentParameter[] hintParameters) =>
            hub.DisplayBroadcast(sb.ToString(), duration, hintParameters);

        public static Tag DisplayBroadcast(this Player plr, string Text, float duration = 5, params ContentParameter[] hintParameters) =>
            plr.ReferenceHub.DisplayBroadcast(Text, duration, hintParameters);
            

        public static Tag DisplayBroadcast(this Player plr, StringBuilder sb, float duration = 5, params ContentParameter[] hintParameters) =>
            plr.ReferenceHub.DisplayBroadcast(sb.ToString(), duration, hintParameters);

        public static void DisplayBroadcast(string Text, float duration = 5, params ContentParameter[] hintParameters)
        {
            foreach (var plr in Player.ReadyList)
                plr.DisplayBroadcast("<align=center><line-height=25>" + Text + "</align></line-height>", duration, hintParameters);
        }

        public static void DisplayBroadcast(StringBuilder sb, float duration = 5, params ContentParameter[] hintParameters) => 
            DisplayBroadcast(sb.ToString(), duration, hintParameters);

        internal static void RemoveHub(PlayerLeftEventArgs args)
        {
            delays.Remove(args.Player.ReferenceHub);
            elementReferences.Remove(args.Player.ReferenceHub);
        }
    }
}
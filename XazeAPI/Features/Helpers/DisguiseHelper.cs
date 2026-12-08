// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DisplayKit;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using Mirror;
using NorthwoodLib.Pools;
using PlayerRoles;
using UnityEngine;
using XazeAPI.API.Structures;

namespace XazeAPI.Features.Helpers
{
    extern alias SystemNonSL;

    public static class DisguiseHelper
    {
        public static readonly Dictionary<ReferenceHub, DisguisedPlayer> DisguisedPlayers = new();
        private static readonly Dictionary<Player, (DisplayCanvas Canvas, DisplayText Text)> _playerCanvases = new();

        public static RoleTypeId OnRoleSyncEvent(ReferenceHub user, ReferenceHub receiver, RoleTypeId role, NetworkWriter writer)
        {
            Player User = Player.Get(user);
            Player Receiver = Player.Get(receiver);

            if (User is null || Receiver is null || !role.IsAlive() || !DisguisedPlayers.TryGetValue(user, out DisguisedPlayer disguise) || disguise.NeedsDisguise != null && !disguise.NeedsDisguise(Receiver.ReferenceHub))
                return role;

            var roleBase = disguise.Disguise.GetRoleBase();
            if (roleBase is HumanRole { UsesUnitNames: true })
                writer.WriteByte(disguise.UnitId);
            
            return disguise.Disguise;
        }


        /// <summary>
        /// Sets a Players Appearance back to their Role
        /// </summary>
        /// <param name="player">Player which has their Appearance reset</param>
        public static void ResetAppearance(this Player player)
        {
            ResetAppearance(player?.ReferenceHub);
        }

        /// <summary>
        /// Sets a Players Appearance back to their Role
        /// </summary>
        /// <param name="player">Player which has their Appearance reset</param>
        public static void ResetAppearance(this ReferenceHub player)
        {
            if (Player.Get(player) is not {IsDestroyed: false} plr)
                return;
            
            if (!_playerCanvases.TryGetValue(plr, out var value))
                return;
            
            value.Canvas.Destroy();
            _playerCanvases.Remove(plr);
            DisguisedPlayers.Remove(player);
        }
        
        /// <summary>
        /// Change <see cref="Player"/> character model for appearance.
        /// It will continue until <see cref="Player"/>'s Disguise is reset.
        /// </summary>
        /// <param name="player">Player to change.</param>
        /// <param name="disguise">Role type.</param>
        /// <param name="NeedsDisguise">Predicate for who sees the disguise</param>
        public static void ChangeAppearance(this Player player, RoleTypeId disguise, byte unitId = 0, Func<ReferenceHub, bool> NeedsDisguise = null) => ChangeAppearance(player?.ReferenceHub, new DisguisedPlayer(player?.ReferenceHub, disguise, unitId, NeedsDisguise));
        
        /// <summary>
        /// Change <see cref="Player"/> character model for appearance.
        /// It will continue until <see cref="Player"/>'s Disguise is reset.
        /// </summary>
        /// <param name="player">Player to change.</param>
        /// <param name="disguise">Disguise Variables</param>
        public static void ChangeAppearance(this Player player, DisguisedPlayer disguise) => ChangeAppearance(player?.ReferenceHub, disguise);
        
        /// <summary>
        /// Change <see cref="Player"/> character model for appearance.
        /// It will continue until <see cref="Player"/>'s Disguise is reset.
        /// </summary>
        /// <param name="player">Player to change.</param>
        /// <param name="disguise">Role type.</param>
        /// <param name="NeedsDisguise">Predicate for who sees the disguise</param>
        public static void ChangeAppearance(this ReferenceHub player, RoleTypeId disguise, byte unitId = 0, Func<ReferenceHub, bool> NeedsDisguise = null) => ChangeAppearance(player, new DisguisedPlayer(player, disguise, unitId, NeedsDisguise));

        /// <summary>
        /// Change <see cref="Player"/> character model for appearance.
        /// It will continue until <see cref="Player"/>'s Disguise is reset.
        /// </summary>
        /// <param name="player">Player to change.</param>
        /// <param name="disguise">Disguise Variables</param>
        public static void ChangeAppearance(this ReferenceHub player, DisguisedPlayer disguise)
        {
            if (Player.Get(player) is not {IsDestroyed: false} plr)
                return;
            
            if (player.Mode != CentralAuth.ClientInstanceMode.ReadyClient)
                return;
            
            if (disguise.Disguise == RoleTypeId.None || !disguise.Disguise.IsAlive())
                throw new SystemNonSL::System.ComponentModel.InvalidEnumArgumentException("Disguise can't be dead/None");
            
            var roleBase = disguise.Disguise.GetRoleBase();

            var content = "Current Disguise: " + roleBase.RoleName;
            if (_playerCanvases.TryGetValue(plr, out var value))
            {
                value.Text.Content = content;
                value.Canvas.Update();
            }
            else
            {
                var canvas = DisplayCanvas.Create();
                canvas.DefaultVisibility = CanvasVisibility.Visible;
                canvas.SortOrder = 10;

                canvas.Background.Color = new Color(0, 0, 0, 0f);
                canvas.Text.Color = Color.white;
                canvas.Position.Bottom = 150;
                canvas.Position.Right = 100;

                var disguiseText = canvas.AddText();
                disguiseText.Content = content;
                canvas.Spawn(player);
                _playerCanvases[plr] = (canvas, disguiseText);
            }
            
            DisguisedPlayers[player] = disguise;
        }

        public static bool TryGetDisguise(Player target, out DisguisedPlayer disguise)
        {
            disguise = default;
            if (target is null)
                return false;
            
            foreach (var plr in DisguisedPlayers.Values.Where(plr => plr.Player.UserId == target.UserId))
            {
                disguise = plr;
                return true;
            }
            
            return false;
        }
    }
}

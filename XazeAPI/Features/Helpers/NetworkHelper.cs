// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

using System;
using LabApi.Features.Wrappers;
using Mirror;
using XazeAPI.API.Extensions;

namespace XazeAPI.Features.Helpers;

public static class NetworkHelper
{
    public static void SendFakeSyncObject<T>(Player target, NetworkIdentity behaviorOwner,
        Action<NetworkWriter> customAction)
    {
        if (target is not { IsDestroyed: false, IsPlayer: true, IsReady: true })
            return;
        
        using var writer = NetworkWriterPool.Get();
        using var writer2 = NetworkWriterPool.Get();
        MakeCustomSyncWriter(behaviorOwner, typeof(T), customAction, null, writer, writer2);
        target.ConnectionToClient.Send(new EntityStateMessage {netId = behaviorOwner.netId, payload = writer.ToArraySegment() });
    }

    private static void MakeCustomSyncWriter(NetworkIdentity behaviourOwner, Type targetType, 
        Action<NetworkWriter> customSyncObject, Action<NetworkWriter> customSyncVar, 
        NetworkWriter owner, NetworkWriter observer)
    {
        ulong value = 0;
        NetworkBehaviour behaviour = null;

        for (int i = 0; i < behaviourOwner.NetworkBehaviours.Length; i++)
        {
            var ownerBehaviour = behaviourOwner.NetworkBehaviours[i];
            if (ownerBehaviour.GetType() != targetType)
                continue;
            behaviour = ownerBehaviour;
            value = 1UL << (i & 31);
            break;
        }

        if (!behaviour)
            throw new InvalidOperationException("No valid NetworkBehaviour found for " + behaviourOwner.name);
        
        Compression.CompressVarUInt(owner, value);
        int position = owner.Position;
        owner.WriteByte(0);
        int position2 = owner.Position;
        
        if (customSyncObject is not null)
            customSyncObject(owner);
        else
            behaviour.SerializeObjectsDelta(owner);
        
        customSyncVar?.InvokeSafely(owner);
        
        int position3 = owner.Position;
        owner.Position = position;
        owner.WriteByte((byte)(position3 - position2 & 255));
        owner.Position = position3;
        
        if (behaviour.syncMode != SyncMode.Observers)
            observer.WriteBytes(owner.ToArraySegment().Array, position, owner.Position - position);
    }
}
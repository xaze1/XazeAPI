// // Copyright (c) 2025 xaze_
// //
// // This source code is licensed under the MIT license found in the
// // LICENSE file in the root directory of this source tree.
// //
// // I <3 🦈s :3c

namespace XazeAPI.Features.Helpers;

using LabApi.Features.Wrappers;
using Mirror;
using UnityEngine;

public static class ToyHelper
{
    extension<T>(T toy) where T : AdminToy
    {
        public void Spawn(params Player[] targets) => toy.Update(targets);
        
        public void Update(params Player[] targets)
        {
            if (toy.IsDestroyed || targets.Length == 0)
                return;
        
            foreach (var target in targets)
                NetworkServer.SendSpawnMessage(toy.Base.netIdentity, target.ConnectionToClient);
        }
        
        public void Update(Vector3 position, params Player[] targets)
        {
            if (toy.IsDestroyed || targets.Length == 0)
                return;
        
            toy.Position = position;
            foreach (var target in targets)
                NetworkServer.SendSpawnMessage(toy.Base.netIdentity, target.ConnectionToClient);
        }

        public void Update(Quaternion rotation, params Player[] targets)
        {
            if (toy.IsDestroyed || targets.Length == 0)
                return;
        
            toy.Rotation = rotation;
            foreach (var target in targets)
                NetworkServer.SendSpawnMessage(toy.Base.netIdentity, target.ConnectionToClient);
        }

        public void Update(Vector3? scale, params Player[] targets)
        {
            if (toy.IsDestroyed || targets.Length == 0 || !scale.HasValue)
                return;
        
            toy.Scale = scale.Value;
            foreach (var target in targets)
                NetworkServer.SendSpawnMessage(toy.Base.netIdentity, target.ConnectionToClient);
        }
        
        public void Destroy(params Player[] targets)
        {
            if (toy.IsDestroyed || targets.Length == 0)
                return;
        
            foreach (var target in targets)
                target.ConnectionToClient.Send(new ObjectDestroyMessage { netId = toy.Base.netId});
        }
    }
}
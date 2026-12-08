// Copyright (c) 2025 xaze_
//
// This source code is licensed under the MIT license found in the
// LICENSE file in the root directory of this source tree.
// 
// I <3 🦈s :3c

using System.Collections.Generic;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;

namespace XazeAPI.Features.Helpers
{
    public static class TextToyHelper
    {
        public static IEnumerator<float> MoveTextUp(TextToy text, Vector3 deltaPos, float duration, params Player[] targets)
        {
            var startPos = text.Position;
            var endPos = startPos + deltaPos;
            float elapsed = 0;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                float t = Mathf.Clamp01(elapsed / duration);
                text.Position = Vector3.Lerp(startPos, endPos, t);

                if (targets.Length > 0)
                    text.Update(targets);
                
                yield return Timing.WaitForOneFrame;
            }
            text.Position = endPos;
            
            if (targets.Length <= 0)
                yield break;
            text.Update(targets);
        }

        public static IEnumerator<float> MoveAnimation(TextToy text, Vector3 deltaPos, float duration, params Player[] targets)
        {
            yield return Timing.WaitUntilDone(MoveTextUp(text, deltaPos, duration, targets));
            text?.Destroy();
            
            if (targets.Length <= 0)
                yield break;
            
            text.Destroy(targets);
        }
    }
}

using System;
using System.Collections;
using UnityEngine;

namespace WarungMadura.Core
{
    /// <summary>
    /// Pengganti library tween. Pakai: StartCoroutine(SimpleTween.Run(0.3f, curve, t => ...)).
    /// onUpdate menerima nilai kurva (atau t linear jika curve null), t berjalan 0..1.
    /// </summary>
    public static class SimpleTween
    {
        public static IEnumerator Run(float duration, AnimationCurve curve, Action<float> onUpdate)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float t = time / duration;
                onUpdate(curve != null ? curve.Evaluate(t) : t);
                yield return null;
            }
            // Selalu tutup di nilai akhir, supaya frame drop tidak meninggalkan posisi setengah jalan.
            onUpdate(curve != null ? curve.Evaluate(1f) : 1f);
        }
    }
}

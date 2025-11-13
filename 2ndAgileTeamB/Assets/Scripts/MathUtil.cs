//===================================================================
// Mathf補助ユーティリティクラス
//===================================================================

using UnityEngine;

public static class MathUtil
{
    /// <summary>
    /// 値をラップする(範囲内でループさせる)
    /// 例: 0～360度の角度処理など
    /// float angle = MathUtils.Wrap(370f, 0f, 360f); → 10
    /// float progress = MathUtils.Wrap(-0.2f, 0f, 1f); → 0.8
    /// </summary>
    public static float Wrap(float value, float min, float max)
    {
        float range = max - min;

        return (value - min - range * Mathf.Floor((value - min) / range)) + min;
    }

    /// <summary>
    /// 線形マッピング(例: 0～1 -> 100～200)
    /// float volume = 0.5f; // 0〜1
    /// float db = MathUtils.Map(volume, 0f, 1f, -80f, 0f); → -40（dB換算）
    /// float hp = 75f; // 0〜100
    /// float barLength = MathUtils.Map(hp, 0f, 100f, 0f, 1f); → 0.75
    /// </summary>
    public static float Map(float value, float inMin, float inMax, float outMin, float outMax)
    {
        return outMin + (value - inMin) * (outMax - outMin) / (inMax - inMin);
    }

    /// <summary>
    /// 指定範囲内に収まっているか
    /// </summary>
    public static bool InRange(float value, float min, float max)
    {
        return value >= min && value <= max;
    }
}

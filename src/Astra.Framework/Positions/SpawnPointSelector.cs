using System.Collections.Generic;

using UnityEngine;

namespace Astra.Positions;

/// <summary>
/// 刷新点选择工具：按声明概率筛选可用点，再从中随机取一个。
/// </summary>
internal static class SpawnPointSelector
{
    /// <summary>
    /// 按概率筛选并随机选择一个刷新点。
    /// </summary>
    /// <param name="spawnPoints">刷新点 → 概率。</param>
    /// <param name="point">选中的刷新点。</param>
    /// <returns>至少有一个点通过概率判定时返回 <see langword="true"/>。</returns>
    /// <remarks>
    /// 概率 <see cref="float.NaN"/>、<c>0</c> 或负数会被忽略；<c>≥1</c> 必定通过，
    /// 其余按 <see cref="Random.value"/> 独立判定。与角色/波次生成使用同一语义。
    /// </remarks>
    public static bool TryPick(
        IReadOnlyDictionary<SpawnPointEntry, float> spawnPoints,
        out SpawnPointEntry point)
    {
        if (spawnPoints is not { Count: > 0 })
        {
            point = default;
            return false;
        }

        List<SpawnPointEntry> candidates = [];
        foreach (var pair in spawnPoints)
        {
            var probability = pair.Value;
            if (float.IsNaN(probability) || probability <= 0f)
                continue;

            if (probability >= 1f || Random.value <= probability)
                candidates.Add(pair.Key);
        }

        if (candidates.Count == 0)
        {
            point = default;
            return false;
        }

        point = candidates[Random.Range(0, candidates.Count)];
        return true;
    }
}

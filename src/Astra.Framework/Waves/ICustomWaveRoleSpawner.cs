using System.Collections.Generic;

using Astra.Roles;

using LabApi.Features.Wrappers;

using PlayerRoles;

namespace Astra.Waves;

/// <summary>
/// 波次刷新角色的唯一出口：把角色条目（原版 / 自定义）与玩家交给宿主实现。
/// </summary>
/// <remarks>
/// 框架本身不直接依赖角色注册表；宿主（插件或内容包）通过
/// <see cref="CustomWaveApi.AddRoleSpawner"/> 注册实现。生成器按注册顺序尝试，
/// 首个返回 <see langword="true"/> 的实现生效。
/// </remarks>
public interface ICustomWaveRoleSpawner
{
    /// <summary>把玩家套用为指定角色条目。</summary>
    /// <param name="role">角色条目（原版或自定义）。</param>
    /// <param name="player">目标玩家。</param>
    /// <returns>成功套用返回 <see langword="true"/>。</returns>
    bool TrySpawn(RoleEntry role, Player player);
}

/// <summary>波次角色生成器的静态注册点。</summary>
internal static class CustomWaveRoleSpawner
{
    private static readonly List<ICustomWaveRoleSpawner> Spawners = [];

    /// <summary>是否至少注册了一个生成器。</summary>
    public static bool HasAny => Spawners.Count > 0;

    /// <summary>追加生成器；按注册顺序依次尝试。</summary>
    /// <param name="spawner">生成器。</param>
    public static void Add(ICustomWaveRoleSpawner spawner)
    {
        if (spawner is not null && !Spawners.Contains(spawner))
            Spawners.Add(spawner);
    }

    /// <summary>按注册顺序尝试生成角色，首个成功即结束。</summary>
    /// <param name="role">角色条目。</param>
    /// <param name="player">目标玩家。</param>
    /// <returns>任一生成器成功时返回 <see langword="true"/>。</returns>
    public static bool TrySpawn(RoleEntry role, Player player)
    {
        foreach (var spawner in Spawners)
        {
            if (spawner.TrySpawn(role, player))
                return true;
        }

        // 纯原版角色无需生成器即可由框架直接套用；自定义角色必须由生成器处理。
        if (!role.IsCustom && role.Vanilla is not RoleTypeId.None)
        {
            player.SetRole(role.Vanilla);
            return true;
        }

        return false;
    }
}

/// <summary>波次角色统计：某个波次刷新了哪些角色、各多少。</summary>
/// <remarks>
/// 与 <see cref="CustomWave.Table"/> 同构，用于「角色反向声明自己属于哪个波次」时聚合。
/// </remarks>
public sealed class WaveComposition
{
    private readonly Dictionary<string, int> _counts = new(System.StringComparer.OrdinalIgnoreCase);

    /// <summary>累加一个角色的刷新数量。</summary>
    /// <param name="roleId">角色 Id。</param>
    /// <param name="count">数量；<c>-1</c> 表示填充剩余。</param>
    public void Add(string roleId, int count)
    {
        if (string.IsNullOrWhiteSpace(roleId))
            return;

        _counts[roleId] = _counts.TryGetValue(roleId, out var existing) ? existing + count : count;
    }

    /// <summary>导出为只读字典。</summary>
    /// <returns>角色 Id → 数量。</returns>
    public IReadOnlyDictionary<string, int> ToTable() => _counts;
}

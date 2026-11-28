using System;
using System.Linq;

using PlayerRoles;

namespace Astra.Teams;

/// <summary>
/// 阵营条目：把「自定义阵营」与「原版阵营」收敛到同一种值类型，供角色等组件统一表达阵营归属。
/// </summary>
/// <remarks>
/// <para>
/// 自定义阵营优先：<see cref="Custom"/> 非空时以它为准，<see cref="Vanilla"/> 取其
/// <see cref="Astra.Teams.CustomTeam.VanillaTeam"/> 锚点；否则 <see cref="Vanilla"/> 就是原版阵营本身。
/// </para>
/// <para>
/// <see cref="PlayerRoles.Team"/> 与 <see cref="Astra.Teams.CustomTeam"/> 都可隐式转换为本类型，
/// 因此声明阵营时直接写原版枚举或自定义阵营实例即可。
/// </para>
/// <para>
/// 本类型也可隐式转换为 <see cref="PlayerRoles.Team"/>（返回 <see cref="Vanilla"/>），便于把
/// <c>TeamEntry</c> 当作原版阵营使用；但 <c>switch</c> 的常量模式要求常量本身可隐式转换为被匹配类型，
/// 这个方向不成立，需要按原版阵营分支时请显式写 <c>entry.Vanilla</c>。
/// </para>
/// </remarks>
public readonly struct TeamEntry : IEquatable<TeamEntry>
{
    /// <summary>用自定义阵营（可选）与原版阵营构造阵营条目。</summary>
    /// <param name="custom">自定义阵营；<see langword="null"/> 表示只使用原版阵营。</param>
    /// <param name="vanilla">原版阵营。</param>
    public TeamEntry(CustomTeam? custom, Team vanilla)
    {
        Custom = custom;
        Vanilla = vanilla;
    }

    /// <summary>自定义阵营；为 <see langword="null"/> 表示只使用原版阵营。</summary>
    public CustomTeam? Custom { get; }

    /// <summary>
    /// 原版阵营：自定义阵营存在时为其声明的 <see cref="Astra.Teams.CustomTeam.VanillaTeam"/> 锚点。
    /// </summary>
    public Team Vanilla { get; }

    /// <summary>是否由自定义阵营接管。</summary>
    public bool IsCustom => Custom is not null;

    /// <summary>用原版阵营构造阵营条目。</summary>
    /// <param name="team">原版阵营。</param>
    /// <returns>只含原版阵营的条目。</returns>
    public static TeamEntry FromVanilla(Team team) => new(null, team);

    /// <summary>用自定义阵营构造阵营条目，原版阵营取其锚点。</summary>
    /// <param name="team">自定义阵营。</param>
    /// <returns>含自定义阵营的条目。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="team"/> 为 <see langword="null"/>。</exception>
    public static TeamEntry FromCustom(CustomTeam team)
    {
        if (team is null)
            throw new ArgumentNullException(nameof(team));

        return new TeamEntry(team, team.VanillaTeam);
    }

    /// <summary>用已注册的自定义阵营类型构造阵营条目。</summary>
    /// <typeparam name="T">自定义阵营类型。</typeparam>
    /// <returns>含自定义阵营的条目。</returns>
    /// <exception cref="InvalidOperationException">该类型尚未注册为自定义阵营。</exception>
    public static TeamEntry FromCustom<T>() where T : CustomTeam
    {
        var team = CustomTeamApi.Teams.Values.OfType<T>().FirstOrDefault();
        if (team is null)
            throw new InvalidOperationException($"未注册自定义阵营 {typeof(T).FullName}。");

        return FromCustom(team);
    }

    /// <summary>原版阵营隐式转换为阵营条目。</summary>
    /// <param name="team">原版阵营。</param>
    /// <returns>只含原版阵营的条目。</returns>
    public static implicit operator TeamEntry(Team team) => FromVanilla(team);

    /// <summary>自定义阵营隐式转换为阵营条目。</summary>
    /// <param name="team">自定义阵营。</param>
    /// <returns>含自定义阵营的条目。</returns>
    public static implicit operator TeamEntry(CustomTeam team) => FromCustom(team);

    /// <summary>阵营条目隐式转换为原版阵营（自定义阵营时取其 <see cref="Astra.Teams.CustomTeam.VanillaTeam"/> 锚点）。</summary>
    /// <param name="entry">阵营条目。</param>
    /// <returns>原版阵营。</returns>
    public static implicit operator Team(TeamEntry entry) => entry.Vanilla;

    /// <inheritdoc />
    public bool Equals(TeamEntry other) =>
        Vanilla == other.Vanilla && ReferenceEquals(Custom, other.Custom);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is TeamEntry other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() =>
        ((Custom?.GetHashCode() ?? 0) * 397) ^ (int)Vanilla;

    /// <inheritdoc />
    public override string ToString() => Custom?.ToString() ?? Vanilla.ToString();

    /// <summary>比较两个阵营条目是否相同（自定义阵营按实例、原版阵营按枚举值）。</summary>
    /// <param name="left">左值。</param>
    /// <param name="right">右值。</param>
    /// <returns>相同时返回 <see langword="true"/>。</returns>
    public static bool operator ==(TeamEntry left, TeamEntry right) => left.Equals(right);

    /// <summary>比较两个阵营条目是否不同。</summary>
    /// <param name="left">左值。</param>
    /// <param name="right">右值。</param>
    /// <returns>不同时返回 <see langword="true"/>。</returns>
    public static bool operator !=(TeamEntry left, TeamEntry right) => !left.Equals(right);
}

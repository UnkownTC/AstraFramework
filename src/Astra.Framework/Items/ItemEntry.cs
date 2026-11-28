using System;

namespace Astra.Items;

/// <summary>
/// 物品条目：同时表达「原版物品类型」与「自定义物品定义」，供角色初始物品等场景统一声明。
/// </summary>
/// <remarks>
/// <para>
/// 原版物品用 <see cref="ItemType"/>；自定义物品可传实例或 Id（Id 在应用时解析，允许先声明后注册）。
/// 自定义条目的 <see cref="Vanilla"/> 为其承载类型 <see cref="CustomItem.BaseItem"/>。
/// </para>
/// <para>
/// 相等性：原版按 <see cref="ItemType"/>，自定义按 <see cref="CustomId"/>（忽略大小写）。
/// </para>
/// </remarks>
public readonly struct ItemEntry : IEquatable<ItemEntry>
{
    private ItemEntry(ItemType vanilla, CustomItem? custom, string? customId)
    {
        Vanilla = vanilla;
        Custom = custom;
        CustomId = customId;
    }

    /// <summary>原版物品类型；自定义条目为其承载类型；未解析的 Id-only 条目为 <see cref="ItemType.None"/>。</summary>
    public ItemType Vanilla { get; }

    /// <summary>自定义物品定义；原版条目或尚未注册时为 <see langword="null"/>。</summary>
    public CustomItem? Custom { get; }

    /// <summary>自定义物品 Id；原版条目为 <see langword="null"/>。</summary>
    public string? CustomId { get; }

    /// <summary>是否为自定义物品条目。</summary>
    public bool IsCustom => Custom is not null || !string.IsNullOrWhiteSpace(CustomId);

    /// <summary>声明一个原版物品条目。</summary>
    /// <param name="type">原版物品类型。</param>
    /// <returns>物品条目。</returns>
    public static ItemEntry FromVanilla(ItemType type) => new(type, null, null);

    /// <summary>用自定义物品定义声明条目。</summary>
    /// <param name="item">自定义物品定义。</param>
    /// <returns>物品条目。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="item"/> 为 <see langword="null"/>。</exception>
    public static ItemEntry FromCustom(CustomItem item)
    {
        if (item is null)
            throw new ArgumentNullException(nameof(item));

        return new ItemEntry(item.BaseItem, item, item.Id);
    }

    /// <summary>用自定义物品 Id 声明条目；应用时再解析定义。</summary>
    /// <param name="id">自定义物品 Id。</param>
    /// <returns>物品条目。</returns>
    /// <exception cref="ArgumentException"><paramref name="id"/> 为空白。</exception>
    public static ItemEntry FromCustom(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("自定义物品 Id 不能为空白。", nameof(id));

        var existing = CustomItemManager.Find(id);
        return new ItemEntry(existing?.BaseItem ?? ItemType.None, existing, id);
    }

    /// <summary>用已注册的自定义物品类型声明条目。</summary>
    /// <typeparam name="T">自定义物品类型。</typeparam>
    /// <returns>物品条目。</returns>
    /// <exception cref="InvalidOperationException">该类型尚未注册为自定义物品。</exception>
    public static ItemEntry FromCustom<T>() where T : CustomItem
    {
        var item = CustomItemApi.Find<T>();
        if (item is null)
            throw new InvalidOperationException($"未注册自定义物品 {typeof(T).FullName}。");

        return FromCustom(item);
    }

    /// <summary>原版物品类型隐式转换为条目。</summary>
    /// <param name="type">原版物品类型。</param>
    public static implicit operator ItemEntry(ItemType type) => FromVanilla(type);

    /// <summary>自定义物品定义隐式转换为条目。</summary>
    /// <param name="item">自定义物品定义。</param>
    public static implicit operator ItemEntry(CustomItem item) => FromCustom(item);

    /// <summary>解析出自定义物品定义（Id 条目会查当前注册表）。</summary>
    /// <returns>定义；原版条目或未注册时为 <see langword="null"/>。</returns>
    internal CustomItem? ResolveCustom() =>
        Custom ?? (string.IsNullOrWhiteSpace(CustomId) ? null : CustomItemManager.Find(CustomId));

    /// <summary>解析出原版物品类型（自定义条目取其承载类型）。</summary>
    /// <returns>原版物品类型；无法解析时为 <see cref="ItemType.None"/>。</returns>
    internal ItemType ResolveVanillaType() =>
        IsCustom ? ResolveCustom()?.BaseItem ?? ItemType.None : Vanilla;

    /// <inheritdoc />
    public bool Equals(ItemEntry other)
    {
        if (IsCustom != other.IsCustom)
            return false;

        return IsCustom
            ? string.Equals(Custom?.Id ?? CustomId, other.Custom?.Id ?? other.CustomId,
                StringComparison.OrdinalIgnoreCase)
            : Vanilla == other.Vanilla;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ItemEntry other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() =>
        IsCustom
            ? StringComparer.OrdinalIgnoreCase.GetHashCode(Custom?.Id ?? CustomId ?? string.Empty)
            : (int)Vanilla;

    /// <inheritdoc />
    public override string ToString() =>
        IsCustom ? $"Custom:{Custom?.Id ?? CustomId}" : $"Vanilla:{Vanilla}";
}

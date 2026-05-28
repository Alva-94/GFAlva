using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace GFAlva.Scripts.Patchs;

public class ChillVar : DynamicVar
{
    // 在描述中用作占位符的键，推荐添加前缀避免撞车
    public const string Key = "Alva-Chill";
    // 本地化键，这里设置为大写的Key
    public static readonly string LocKey = Key.ToUpperInvariant();

    public ChillVar(decimal baseValue) : base(Key, baseValue)
    {
        this.WithTooltip(LocKey);
    }
}
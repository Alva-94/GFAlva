using BaseLib.Abstracts;
using BaseLib.Utils;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using GFAlva.Scripts.Powers;

namespace GFAlva.Scripts.Relics;

[Pool(typeof(GFAlvaRelicPool))]
public class An94ModernizationKit : CustomRelicModel
{
    // 稀有度
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<Precise>()
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<Precise>(2m)
    ];

    // 小图标
    public override string PackedIconPath => $"res://GFAlva/images/relics/An94ModernizationKit.png";
    // 轮廓图标
    protected override string PackedIconOutlinePath => $"res://GFAlva/images/relics/An94ModernizationKit.png";
    // 大图标
    protected override string BigIconPath => $"res://GFAlva/images/relics/An94ModernizationKit.png";

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        PowerCmd.Apply<Precise>(
            Owner.Creature,
            DynamicVars.Power<Precise>().BaseValue,
            null,
            null
        );
        return Task.CompletedTask;
    }

    // 初始遗物的升级可以写这里
    // public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<Circlet>().ToMutable();
}

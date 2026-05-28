using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Combat;

namespace GFAlva.Scripts.Powers;

public class SnowWolfEye : CustomPowerModel
{
    // 类型，Buff或Debuff
    public override PowerType Type => PowerType.Buff;
    // 叠加类型，Counter表示可叠加，Single表示不可叠加
    public override PowerStackType StackType => PowerStackType.Single;
    //是否允许负值
    public override bool AllowNegative => false;

    // 自定义图标路径。1:1即可。原版游戏大图256x256，小图64x64。
    public override string? CustomPackedIconPath => "res://GFAlva/images/powers/Beta64.png";
    public override string? CustomBigIconPath =>  "res://GFAlva/images/powers/Beta256.png";
    
    public async Task OnPowerApplied(
        Creature target,
        CustomPowerModel appliedPower,
        decimal baseAmount,
        Creature? applier)
    {
        if (target != Owner) return;
        if (appliedPower is not Precise) return;
        if (this.Amount <= 0) return;

        decimal bonusAmount = Math.Ceiling(baseAmount * 0.5m * this.Amount);

        await PowerCmd.Apply<Precise>(
            Owner,
            bonusAmount,
            applier,
            null
        );
    }
}
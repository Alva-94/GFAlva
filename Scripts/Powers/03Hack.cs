using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.ValueProps;

namespace GFAlva.Scripts.Powers;

public class Hack : CustomPowerModel
{
    // 类型，Buff或Debuff
    public override PowerType Type => PowerType.Debuff;
    // 叠加类型，Counter表示可叠加，Single表示不可叠加
    public override PowerStackType StackType => PowerStackType.Counter;
    //是否允许负值
    public override bool AllowNegative => false;

    // 自定义图标路径。1:1即可。原版游戏大图256x256，小图64x64。
    public override string? CustomPackedIconPath => "res://GFAlva/images/powers/Beta64.png";
    public override string? CustomBigIconPath =>  "res://GFAlva/images/powers/Beta256.png";
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(0, ValueProp.Unpowered)
    ];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource
        )
    {
        if (!target.HasPower(base.Id)) return;
        if (Owner != target) return;
        if (dealer == null) return;

        DynamicVars.Block.BaseValue = Owner.GetPowerAmount<Hack>();

        await CreatureCmd.GainBlock(
            dealer,
            DynamicVars.Block,
            null
        );

        base.SetAmount(base.Amount - 1, silent: false);
        if (base.ShouldRemoveDueToAmount())
        {
            base.RemoveInternal();
        }

        if (dealer.GetPower<SolemnRouge> != null)
        {
            DynamicVars.Block.BaseValue = Owner.GetPowerAmount<Hack>();
            
            await CreatureCmd.GainBlock(
                dealer,
                DynamicVars.Block,
                null
            );

            base.SetAmount(base.Amount - 1, silent: false);
            if (base.ShouldRemoveDueToAmount())
            {
                base.RemoveInternal();
            }
        }
    }
}
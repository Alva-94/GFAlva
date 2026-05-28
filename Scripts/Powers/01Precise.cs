using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using GFAlva.Scripts.Patchs;
using System.Reflection.Metadata.Ecma335;

namespace GFAlva.Scripts.Powers;

public class Precise : CustomPowerModel, AlvaInterfaces
{
    // 类型，Buff或Debuff
    public override PowerType Type => PowerType.Buff;
    // 叠加类型，Counter表示可叠加，Single表示不可叠加
    public override PowerStackType StackType => PowerStackType.Counter;
    //是否允许负值
    public override bool AllowNegative => false;

    // 自定义图标路径。1:1即可。原版游戏大图256x256，小图64x64。
    public override string? CustomPackedIconPath => "res://GFAlva/images/powers/Beta64.png";
    public override string? CustomBigIconPath =>  "res://GFAlva/images/powers/Beta256.png";
    
    public override Task AfterApplied(Creature applier, CardModel cardSource)
    {
        if (base.ShouldRemoveDueToAmount())
        {
            base.RemoveInternal();
        }
        return Task.CompletedTask;
    }

	public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource
    )
	{
		if (base.Owner != dealer) return 0m;
		if (props.HasFlag(ValueProp.Unpowered)) return 0m;
        if (cardSource != null && cardSource.Tags.Contains(GFAlvaCardTags.Bullet)) return base.Amount * 2;
		return base.Amount;
	}

    public decimal ModifyChillAmount(
        Creature? dealer,
        decimal amount,
        CardModel? cardSource
    )
	{
		if (base.Owner != dealer) return 0m;
        if (cardSource != null && cardSource.Tags.Contains(GFAlvaCardTags.Bullet)) return base.Amount * 2;
		return base.Amount;
	}

    //回合结束移除
    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (Owner.GetPower<BlessedOne>() != null) return;
        if (Owner.Side == side) await PowerCmd.Remove(this);
    }
}
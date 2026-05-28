using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using GFAlva.Scripts.Patchs;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace GFAlva.Scripts.Powers;

public class TheDivingBellAndTheDoll : CustomPowerModel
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

    //回合结束移除
    public override async Task BeforeTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        var combatState = Owner.Player.PlayerCombatState;
        if (combatState == null) return;

        var handCards = combatState.Hand.Cards.ToList();
        decimal BlockVar = handCards.Count * base.Amount;

        await CreatureCmd.GainBlock(
            Owner,
            BlockVar,
            ValueProp.Move,
            null
        );
    }
}
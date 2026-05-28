using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using GFAlva.Scripts.Patchs;

namespace GFAlva.Scripts.Powers;

public class LateBloomer : CustomPowerModel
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

    public override Task AfterApplied(Creature applier, CardModel cardSource)
    {
        turnCount = 2;
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        if (side != Owner.Side) return;
        turnCount -= 1;
        if (turnCount <= 0)
        {
            await PowerCmd.Apply<Precise>(
                Owner,
                6,
                null,
                null
            );

            var choiceContext = new BlockingPlayerChoiceContext();

            await CardPileCmd.Draw(
                choiceContext,
                3,
                Owner.Player
            );

            await PlayerCmd.GainEnergy(
                2,
                Owner.Player
            );

            base.RemoveInternal();
        }
    }

    private int turnCount;
}
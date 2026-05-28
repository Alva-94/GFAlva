using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using GFAlva.Scripts.Patchs;


namespace GFAlva.Scripts.Powers;

public class SnowWolfHeart : CustomPowerModel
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
    
     public override async Task AfterCardDiscarded(
        PlayerChoiceContext choiceContext,
        CardModel card
    )
    {
        // 只处理自己的弃牌
        if (card.Owner.Creature != this.Owner) return;

        // 遍历所有可攻击敌人
        foreach (var enemy in this.Owner.CombatState.HittableEnemies)
        {
            if (enemy.IsDead) continue;

            await AlvaEffect.ChillEffect(
                this.Owner,
                choiceContext,
                base.Amount,
                enemy,
                null
            );
        }
    }

    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        if (Owner.Side == side) await PowerCmd.Remove(this);
    }
}
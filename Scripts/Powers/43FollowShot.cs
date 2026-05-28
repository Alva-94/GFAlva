using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Hooks;
using GFAlva.Scripts.Patchs;

namespace GFAlva.Scripts.Powers;

public class FollowShot : CustomPowerModel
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
        if (cardSource != null && cardSource.Keywords.Contains(GFAlvaKeywords.Shot)){
            _triggeredThisAttack = true;
            return 0m;
        }
		return 0m;
	}

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        // 检查是否是本次 Power 触发的攻击
        if (!_triggeredThisAttack) return;
        
        // 重置标记
        _triggeredThisAttack = false;

        // 获取所有可攻击的敌人
        var enemies = Owner.CombatState.HittableEnemies.ToList();
        if (enemies.Count == 0) return;

        // 随机选择一个目标
        var random = new System.Random();
        var target = enemies[random.Next(enemies.Count)];

        await CreatureCmd.Damage(
            context,
            target,
            base.Amount,
            ValueProp.Move,
            Owner
        );

        // 移除1层（或全部移除）
        await PowerCmd.Remove(this);
    }

    private bool _triggeredThisAttack = false;
}
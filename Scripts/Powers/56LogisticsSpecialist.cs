using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace GFAlva.Scripts.Powers;

public class LogisticsSpecialist : CustomPowerModel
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

    //获得是监听事件
    public override Task AfterApplied(Creature applier, CardModel cardSource)
    {
        var player = Owner.Player;
        if (player is not null)
        {
            player.PlayerCombatState.EnergyChanged -= OnEnergyChanged;
            player.PlayerCombatState.EnergyChanged += OnEnergyChanged;
        }
        return Task.CompletedTask;
    }

    //移除后解绑事件
    public override Task AfterRemoved(Creature oldOwner)
    {
        var player = oldOwner.Player;
        if (player is not null)
        {
            player.PlayerCombatState.EnergyChanged -= OnEnergyChanged;
        }
        return Task.CompletedTask;
    }

    // 事件回调必须是 void
    private void OnEnergyChanged(int oldEnergy, int newEnergy)
    {
        // 能量减少或不变时不触发
        if (oldEnergy >= newEnergy) return;

        // 异步执行抽牌
        _ = DrawCardAsync();
    }

    private async Task DrawCardAsync()
    {
        var player = Owner.Player;
        if (player is null) return;

        var combatState = this.CombatState;
        if (combatState == null) return;

        var choiceContext = new BlockingPlayerChoiceContext();
        await CardPileCmd.Draw(choiceContext, 1, player);
    }
}

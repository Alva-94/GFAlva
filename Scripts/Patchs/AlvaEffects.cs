using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using GFAlva.Scripts.Patchs;
using GFAlva.Scripts.Powers;

namespace GFAlva.Scripts.Patchs;

public static class AlvaEffect
{
    //射击
    //从手牌中随机打出一张带有 "Bullet" 标签的牌
    public static async Task ShotEffect(
        Creature owner,
        PlayerChoiceContext choiceContext,
        PlayerCombatState? pcs
        )
    {
        //1.获取手牌中所有带有 "Bullet" 标签的牌
        var bulletCards = pcs.Hand.Cards
            .Where(c => c.Tags.Contains(GFAlvaCardTags.Bullet))
            .ToList();

        //2.如果没有符合条件的牌，直接返回
        if (bulletCards.Count == 0) return;

        //3.随机选择一张
        var rnd = new Random();
        var selected = bulletCards[rnd.Next(bulletCards.Count)];

        //4.打出这张牌（不消耗能量，因为是效果触发）
        await CardCmd.AutoPlay(
            choiceContext,
            selected,
            default
        );
    }

    //寒冷
    //使目标失去2x生命，获得1x格挡。(受精准影响)
    public static async Task ChillEffect(
            Creature dealer,
            PlayerChoiceContext choiceContext,
            decimal chillVar,
            Creature target,
            CardModel? cardSource
        )
    {
        if (dealer.CombatState != null)

        if(dealer.GetPower<ZeroDegreeProtocol>() != null){
            await CreatureCmd.GainBlock(
                dealer,
                dealer.GetPower<ZeroDegreeProtocol>().Amount,
                ValueProp.Unpowered,
                null
            );
        }

        //1. 【钩子】遍历所有能力，调用 IChillModifier
        {
        
            foreach (var power in dealer.Powers)
            {
                if (power is AlvaInterfaces modifier)
                {
                    chillVar += modifier.ModifyChillAmount(
                        dealer,
                        chillVar,
                        cardSource
                    );
                }
            }
        }
        
        decimal damageChillVar = chillVar;
        if(dealer.GetPower<Hypothermia>() != null) damageChillVar += dealer.GetPower<Hypothermia>().Amount;

        //2.造成2倍伤害
        await CreatureCmd.Damage(
            choiceContext,
            target,
            chillVar + damageChillVar,
            ValueProp.Unblockable| ValueProp.Unpowered,
            dealer,
            cardSource
        );

        //3.判断目标是否死亡
        if(target.IsDead) return;

        //4.获得格挡
        decimal blockChillVar = chillVar;
        if(dealer.GetPower<WisteriaTidings>() != null) blockChillVar /= 2;

        await CreatureCmd.GainBlock(
            target,
            blockChillVar,
            ValueProp.Unpowered,
            null
        );
    }
}

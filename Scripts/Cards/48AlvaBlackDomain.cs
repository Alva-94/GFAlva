using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using GFAlva.Scripts.Patchs;
using GFAlva.Scripts.Powers;
using MegaCrit.Sts2.Core.Models;

namespace GFAlva.Scripts.Cards;

[Pool(typeof(GFAlvaCardPool))]
public class AlvaBlackDomain : CustomCardModel
{
    //基础信息
    public AlvaBlackDomain() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    //卡图路径
    public override string PortraitPath => $"res://GFAlva/images/cards/Beta.png";

    //卡牌标签
    protected override HashSet<CardTag> CanonicalTags =>[

    ];

    //卡牌关键词
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        
    ];

    //卡牌提示文本
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(5m,ValueProp.Move),
        new RepeatVar(0)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Card.Owner;
        var combatState = player.PlayerCombatState;
        if (combatState == null) return;

        // 1. 获取所有状态牌（不在消耗堆的）
        var statuses = GetStatuses(player);
        if (statuses.Count == 0) return;
        DynamicVars.Repeat.BaseValue = GetStatuses(Owner).Count;

        // 2. 消耗所有状态牌
        foreach (var card in statuses)
        {
            await CardCmd.Exhaust(
                choiceContext,
                card
            );
        }

        // 3. 每消耗一张获得3格挡
        for(int i = 0; i < DynamicVars.Repeat.BaseValue; i++)
        {
            await CreatureCmd.GainBlock(
                Owner.Creature,
                DynamicVars.Block,
                cardPlay
            );
        }
    }

    private static List<CardModel> GetStatuses(Player player)
    {
        var combatState = player.PlayerCombatState;
        if (combatState == null) return new List<CardModel>();
        
        var drawPiletCard = combatState.DrawPile.Cards
            .Where(c => c.Type.Equals(CardType.Status));
        var handPiletCard = combatState.Hand.Cards
            .Where(c => c.Type.Equals(CardType.Status));
        var discardPilePiletCard = combatState.DiscardPile.Cards
            .Where(c => c.Type.Equals(CardType.Status));

        var allCard = drawPiletCard.Concat(handPiletCard).Concat(discardPilePiletCard).ToList();
        return allCard;
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
    }
}

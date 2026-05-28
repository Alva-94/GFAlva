using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection; 
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using GFAlva.Scripts.Patchs;
using GFAlva.Scripts.Powers;

namespace GFAlva.Scripts.Cards;

[Pool(typeof(GFAlvaCardPool))]
public class AlvaWideAreaDetection : CustomCardModel
{
    //基础信息
    public AlvaWideAreaDetection() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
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
        
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3),
        new EnergyVar(1)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Card.Owner;
        var combatState = player.PlayerCombatState;
        if (combatState == null) return;

        // 1. 抽3张牌
        int drawCount = (int)DynamicVars.Cards.BaseValue;
        var drawnCards = await CardPileCmd.Draw(choiceContext, drawCount, player);
        var drawnCardList = drawnCards?.ToList();

        if (drawnCardList == null || drawnCardList.Count == 0) return;

        // 2. 让玩家选择弃掉哪些（0~全部）
        var prefs = new CardSelectorPrefs(
            CardSelectorPrefs.DiscardSelectionPrompt,
            0,
            drawnCardList.Count
        );

        var selected = await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            drawnCardList,
            player,
            prefs
        );
        var discardCards = selected?.ToList() ?? new List<CardModel>();
        
        // 3. 弃掉选择的牌
        if (discardCards.Count > 0)
        {
            await CardCmd.Discard(choiceContext, discardCards);
        }

        // 4. 每弃1张获得1点能量
        if (discardCards.Count > 0)
        {
            await PlayerCmd.GainEnergy(
                discardCards.Count,
                Owner
            );
        }
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}

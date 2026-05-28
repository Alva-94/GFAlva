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

namespace GFAlva.Scripts.Cards;

[Pool(typeof(GFAlvaCardPool))]
public class AlvaCommandReconstruct : CustomCardModel
{
    //基础信息
    public AlvaCommandReconstruct() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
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
        
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
         var player = cardPlay.Card.Owner;
    var combatState = player.PlayerCombatState;
    if (combatState == null) return;

    // 获取当前手牌（需要 ToList 避免遍历时修改集合）
    var handCards = combatState.Hand.Cards.ToList();
    var count = handCards.Count;

    if (count == 0) return;

    // 丢弃所有手牌
    await CardCmd.Discard(choiceContext, handCards);

    // 抽等量张牌
    await CardPileCmd.Draw(choiceContext, count, player);
    }

    //升级效果
    protected override void OnUpgrade()
    {
        base.AddKeyword(CardKeyword.Innate);
    }
}

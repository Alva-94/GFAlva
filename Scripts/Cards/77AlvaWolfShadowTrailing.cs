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
public class AlvaWolfShadowTrailing : CustomCardModel
{
    //基础信息
    public AlvaWolfShadowTrailing() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    //卡图路径
    public override string PortraitPath => $"res://GFAlva/images/cards/Beta.png";

    //卡牌标签
    protected override HashSet<CardTag> CanonicalTags =>[

    ];

    //卡牌关键词
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    //卡牌提示文本
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<AlvaEyeoftheWhiteMastiff>(),
        HoverTipFactory.FromCard<AlvaTerrifyingRoar>(),
        HoverTipFactory.FromCard<AlvaSnowWolfEye>(),
        HoverTipFactory.FromCard<AlvaHuntingInstinct>()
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

        await CardPileCmd.AddGeneratedCardToCombat(
            ModelDb.Card<AlvaEyeoftheWhiteMastiff>().ToMutable(),
            PileType.Hand,
            true
        );

        await CardPileCmd.AddGeneratedCardToCombat(
            ModelDb.Card<AlvaTerrifyingRoar>().ToMutable(),
            PileType.Hand,
            true
        );

        await CardPileCmd.AddGeneratedCardToCombat(
            ModelDb.Card<AlvaSnowWolfEye>().ToMutable(),
            PileType.Hand,
            true
        );

        await CardPileCmd.AddGeneratedCardToCombat(
            ModelDb.Card<AlvaHuntingInstinct>().ToMutable(),
            PileType.Hand,
            true
        );
    }

    //升级效果
    protected override void OnUpgrade()
    {
        base.AddKeyword(CardKeyword.Innate);
    }
}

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
public class AlvaAbsoluteZero : CustomCardModel
{
    //基础信息
    public AlvaAbsoluteZero() : base(6, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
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
        new ChillVar(22m),
        new EnergyVar(1)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay);
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await AlvaEffect.ChillEffect(
            Owner.Creature,
            choiceContext,
            DynamicVars["Alva-Chill"].BaseValue,
            cardPlay.Target,
            this
        );
        for(int i = 0; i < 3; i++)
        {
            await PlayerCmd.GainEnergy(
                DynamicVars.Energy.BaseValue,
                Owner
            );
        }
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars["Alva-Chill"].UpgradeValueBy(2m);
    }
}

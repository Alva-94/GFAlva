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
public class AlvaRapidAim : CustomCardModel
{
    //基础信息
    public AlvaRapidAim() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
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
        HoverTipFactory.FromPower<Precise>()
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<Precise>(2m)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<Sight>(
            Owner.Creature,
            1,
            null,
            null
        );

        decimal amount = Owner.Creature.GetPowerAmount<Precise>();
        if (amount - DynamicVars.Power<Precise>().BaseValue <= 0)
        {
            await PowerCmd.Remove<Precise>(Owner.Creature);
            return ;
        }

        await PowerCmd.Apply<Precise>(
            Owner.Creature,
            -DynamicVars.Power<Precise>().BaseValue,
            null,
            null
        );
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Power<Precise>().UpgradeValueBy(-1m);
    }
}

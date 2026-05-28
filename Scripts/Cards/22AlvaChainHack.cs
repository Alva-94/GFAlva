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
public class AlvaChainHack : CustomCardModel
{
    //基础信息
    public AlvaChainHack() : base(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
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
        HoverTipFactory.FromPower<Hack>()
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<SelfHack>(4m),
        new PowerVar<Hack>(4m)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SelfHack>(
            Owner.Creature,
            DynamicVars.Power<SelfHack>().BaseValue,
            null,
            null
        );
        
        var enemylist = CombatState.Enemies.ToList();

        foreach (var enemy in enemylist)
        {
            await PowerCmd.Apply<Hack>(
                enemy,
                DynamicVars.Power<Hack>().BaseValue,
                null,
                null
            );
        }
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Power<SelfHack>().UpgradeValueBy(-2m);
        DynamicVars.Power<Hack>().UpgradeValueBy(2m);
    }
}

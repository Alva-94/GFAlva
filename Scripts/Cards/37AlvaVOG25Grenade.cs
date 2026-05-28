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
public class AlvaVOG25Grenade : CustomCardModel
{
    //基础信息
    public AlvaVOG25Grenade() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    //卡图路径
    public override string PortraitPath => $"res://GFAlva/images/cards/Beta.png";

    //卡牌标签
    protected override HashSet<CardTag> CanonicalTags =>[
        GFAlvaCardTags.Bullet
    ];

    //卡牌关键词
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        GFAlvaKeywords.Penetrate,
        GFAlvaKeywords.Bullet
    ];

    //卡牌提示文本
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        
    ];

    //动态变量
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(12m, ValueProp.Unblockable)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay);
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + DynamicVars.ExtraDamage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}

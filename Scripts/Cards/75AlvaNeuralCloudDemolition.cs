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
public class AlvaNeuralCloudDemolition : CustomCardModel
{
    //基础信息
    public AlvaNeuralCloudDemolition() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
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
        new PowerVar<Hack>(8m),
        new DamageVar(0m,ValueProp.Move)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay);
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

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

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitCount((int)DynamicVars.Repeat.BaseValue + cardPlay.Resources.EnergySpent)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Power<Hack>().UpgradeValueBy(3m);
    }
}

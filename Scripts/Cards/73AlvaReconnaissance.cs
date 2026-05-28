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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using GFAlva.Scripts.Patchs;
using GFAlva.Scripts.Powers;

namespace GFAlva.Scripts.Cards;

[Pool(typeof(GFAlvaCardPool))]
public class AlvaReconnaissance : CustomCardModel
{
    //基础信息
    public AlvaReconnaissance() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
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
        new PowerVar<WeakPower>(1m),
        new PowerVar<VulnerablePower>(1m),
        new ChillVar(5m)
    ];

    //打出效果
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay);
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        ArgumentNullException.ThrowIfNull(cardPlay.Target.Monster);

        MonsterModel monster = cardPlay.Target.Monster;

        if (monster.NextMove.Intents.Any(i => i.IntentType == IntentType.Attack || i.IntentType == IntentType.DeathBlow))
        {
            await PowerCmd.Apply<WeakPower>(
                cardPlay.Target,
                DynamicVars.Power<WeakPower>().BaseValue,
                null,
                null
            );
        }
        if (monster.NextMove.Intents.Any(i => i.IntentType == IntentType.Defend))
        {
            await PowerCmd.Apply<VulnerablePower>(
                cardPlay.Target,
                DynamicVars.Power<VulnerablePower>().BaseValue,
                null,
                null
            );
        }
        if (monster.NextMove.Intents.Any(
            i => i.IntentType != IntentType.Attack && 
            i.IntentType != IntentType.DeathBlow && 
            i.IntentType != IntentType.Defend))
        {
            await AlvaEffect.ChillEffect(
                cardPlay.Target,
                choiceContext,
                DynamicVars["Alva-Chill"].BaseValue,
                cardPlay.Target,
                this
            );
        }
    }

    //升级效果
    protected override void OnUpgrade()
    {
        DynamicVars.Power<WeakPower>().UpgradeValueBy(1m);
        DynamicVars.Power<VulnerablePower>().UpgradeValueBy(1m);
        DynamicVars["Alva-Chill"].UpgradeValueBy(3m);
    }
}

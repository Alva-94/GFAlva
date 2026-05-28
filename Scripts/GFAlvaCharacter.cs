using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities;
using MegaCrit.Sts2.Core.Entities.Characters;
using GFAlva.Scripts.Cards;
using GFAlva.Scripts.Relics;
using Godot;

namespace GFAlva.Scripts;

public class GFAlvaCharacter : PlaceholderCharacterModel
{
    //初始血量
    public override int StartingHp => 75;
    //初始金币
    public override int StartingGold => 99;

    // 角色名称颜色
    public override Color NameColor => new(0.93f, 0.90f, 0.86f);
    // 能量图标轮廓颜色
    public override Color EnergyLabelOutlineColor => new(0.43f, 0.43f, 0.43f);

    // 人物性别（男女中立）
    public override CharacterGender Gender => CharacterGender.Feminine;

    // 人物模型tscn路径。要自定义见下。
    public override string CustomVisualPath => "res://GFAlva/scenes/GFAlva_character.tscn";
    // 卡牌拖尾场景。
    // public override string CustomTrailPath => "res://scenes/vfx/card_trail_ironclad.tscn";
    // 人物头像路径。
    public override string CustomIconTexturePath => "res://GFAlva/images/head_GFAlva.png";
    // 人物头像2号。
    public override string CustomIconPath => "res://GFAlva/scenes/head_GFAlva.tscn";
    // 能量表盘tscn路径。要自定义见下。
    public override string CustomEnergyCounterPath => "res://GFAlva/scenes/GFAlva_energy_counter.tscn";
    // 篝火休息场景。
    // public override string CustomRestSiteAnimPath => "res://scenes/rest_site/characters/ironclad_rest_site.tscn";
    // 商店人物场景。
    // public override string CustomMerchantAnimPath => "res://scenes/merchant/characters/ironclad_merchant.tscn";
    // 多人模式-手指。
    // public override string CustomArmPointingTexturePath => null;
    // 多人模式剪刀石头布-石头。
    // public override string CustomArmRockTexturePath => null;
    // 多人模式剪刀石头布-布。
    // public override string CustomArmPaperTexturePath => null;
    // 多人模式剪刀石头布-剪刀。
    // public override string CustomArmScissorsTexturePath => null;

    // 人物选择背景。
    public override string CustomCharacterSelectBg => "res://GFAlva/scenes/GFAlva_bg.tscn";
    // 人物选择图标。
    public override string CustomCharacterSelectIconPath => "res://GFAlva/images/character/char_select_GFAlva.png";
    // 人物选择图标-锁定状态。
    public override string CustomCharacterSelectLockedIconPath => "res://GFAlva/images/character/char_select_GFAlva_lock.png";
    // 人物选择过渡动画。
    // public override string CustomCharacterSelectTransitionPath => "res://materials/transitions/ironclad_transition_mat.tres";
    // 地图上的角色标记图标、表情轮盘上的角色头像
    public override string CustomMapMarkerPath => "res://GFAlva/images/character/icon_GFAlva.png";
    // 攻击音效
    // public override string CustomAttackSfx => null;
    // 施法音效
    // public override string CustomCastSfx => null;
    // 死亡音效
    // public override string CustomDeathSfx => null;
    // 角色选择音效
    // public override string CharacterSelectSfx => null;
    // 过渡音效。这个不能删。
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override CardPoolModel CardPool => ModelDb.CardPool<GFAlvaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<GFAlvaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<GFAlvaPotionPool>();

    // 初始卡组
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<AlvaStrike>(),
        ModelDb.Card<AlvaStrike>(),
        ModelDb.Card<AlvaStrike>(),
        ModelDb.Card<AlvaStrike>(),
        ModelDb.Card<AlvaDefend>(),
        ModelDb.Card<AlvaDefend>(),
        ModelDb.Card<AlvaDefend>(),
        ModelDb.Card<AlvaDefend>(),
        ModelDb.Card<AlvaHyperBurst>(),
        ModelDb.Card<AlvaSight>(),
    ];

    // 初始遗物
    public override IReadOnlyList<RelicModel> StartingRelics => [
        ModelDb.Relic<An94ModernizationKit>(),
    ];

    // 攻击建筑师的攻击特效列表
    public override List<string> GetArchitectAttackVfx() => [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];
}
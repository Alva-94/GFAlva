using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace GFAlva.Scripts.Patchs;

public static class GFAlvaKeywords
{
    [CustomEnum("PENETRATE")]
    // 放在原版卡牌描述的位置，这里是卡牌描述的前面
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Penetrate;
    [CustomEnum("SHOT")]
    // 放在原版卡牌描述的位置，这里是卡牌描述的前面
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Shot;
    [CustomEnum("BULLET")]
    // 放在原版卡牌描述的位置，这里是卡牌描述的前面
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Bullet;
}

public class GFAlvaCardTags
{
    [CustomEnum]
    public static CardTag Bullet;
}
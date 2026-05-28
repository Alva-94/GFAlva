using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace GFAlva.Scripts.Patchs;

public interface AlvaInterfaces
{
    decimal ModifyChillAmount(
        Creature source,
        decimal amount,
        CardModel? cardSource
    );
}
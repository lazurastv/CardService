using CardMicroservice.Models.Cards.Enums;

namespace CardMicroservice.Models.Cards.Db
{
    public record CardDetails(string CardNumber, CardType CardType, CardStatus CardStatus, bool IsPinSet);
}

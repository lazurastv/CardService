using CardMicroservice.Models.Cards.Db;
using CardMicroservice.Models.Cards.Enums;
using CardMicroservice.Services;
using MediatR;

namespace CardMicroservice.Areas.Cards.Handlers.Queries
{
    public record GetCardActionsQuery(string UserId, string CardNumber) : IRequest<GetCardActionsQueryResponse>;
    public record GetCardActionsQueryResponse(IEnumerable<ActionType> Actions);

    public class GetCardActionsQueryHandler(ICardService cardService) : IRequestHandler<GetCardActionsQuery, GetCardActionsQueryResponse>
    {
        public async Task<GetCardActionsQueryResponse> Handle(GetCardActionsQuery query, CancellationToken cancellationToken)
        {
            var card = await cardService.GetCardDetails(query.UserId, query.CardNumber)
                ?? throw new KeyNotFoundException("User or card not found.");

            var possibleActions = Enum.GetValues<ActionType>().AsEnumerable();
            possibleActions = FilterActionsForCardType(card, possibleActions);
            possibleActions = FilterActionsForCardStatus(card, possibleActions);
            possibleActions = FilterActionsForPinStatus(card, possibleActions);
            return new(possibleActions);
        }

        private static IEnumerable<ActionType> FilterActionsForCardType(CardDetails card, IEnumerable<ActionType> actions)
        {
            if (card.CardType != CardType.Credit)
            {
                return actions.Where(x => x != ActionType.Action5);
            }

            return actions;
        }

        private static IEnumerable<ActionType> FilterActionsForCardStatus(CardDetails card, IEnumerable<ActionType> actions)
        {
            List<int> disallowedActions = card.CardStatus switch
            {
                CardStatus.Ordered => [1, 2, 11],
                CardStatus.Inactive => [1],
                CardStatus.Active => [2],
                CardStatus.Blocked => [1, 2, 10, 11, 12, 13],
                _ => [1, 2, 6, 7, 8, 10, 11, 12, 13],
            };

            return actions.Where(x => !disallowedActions.Select(x => (ActionType)x).Contains(x));
        }

        private static IEnumerable<ActionType> FilterActionsForPinStatus(CardDetails card, IEnumerable<ActionType> actions)
        {
            switch (card.CardStatus)
            {
                case CardStatus.Ordered:
                case CardStatus.Inactive:
                case CardStatus.Active:
                    if (card.IsPinSet) return actions.Where(x => x != ActionType.Action7);
                    else return actions.Where(x => x != ActionType.Action6);
                case CardStatus.Blocked:
                    if (card.IsPinSet) return actions;
                    else return actions.Where(x => x != ActionType.Action6 && x != ActionType.Action7);
                default:
                    return actions;
            }
        }
    }
}

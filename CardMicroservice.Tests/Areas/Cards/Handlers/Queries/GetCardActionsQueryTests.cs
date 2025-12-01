using CardMicroservice.Areas.Cards.Handlers.Queries;
using CardMicroservice.Models.Cards.Db;
using CardMicroservice.Models.Cards.Enums;
using CardMicroservice.Services;
using Moq;

namespace CardMicroservice.Tests.Areas.Cards.Handlers.Queries
{
    [TestClass]
    public sealed class GetCardActionsQueryTests
    {
        [TestMethod]
        public async Task TestDebitOrderedWithPinCard()
        {
            var cardNumber = "Card";
            var userId = "User";
            var card = new CardDetails(cardNumber, CardType.Debit, CardStatus.Ordered, true);
            var cardService = new Mock<ICardService>();
            cardService.Setup(x => x.GetCardDetails(cardNumber, userId)).Returns(Task.FromResult<CardDetails?>(card));
            ActionType[] expectedResult = new List<int>([3, 4, 6, 8, 9, 10, 12, 13]).Select(x => (ActionType) x).ToArray();

            var query = new GetCardActionsQuery(cardNumber, userId);
            var handler = new GetCardActionsQueryHandler(cardService.Object);
            var result = await handler.Handle(query, new CancellationToken());

            Assert.IsTrue(expectedResult.SequenceEqual(result.Actions));
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public async Task TestNullCard()
        {
            var cardNumber = "Card";
            var userId = "User";
            var cardService = new Mock<ICardService>();
            cardService.Setup(x => x.GetCardDetails(cardNumber, userId)).Returns(Task.FromResult<CardDetails?>(null));

            var query = new GetCardActionsQuery(cardNumber, userId);
            var handler = new GetCardActionsQueryHandler(cardService.Object);
            var result = await handler.Handle(query, new CancellationToken());
        }
    }
}

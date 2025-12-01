using CardMicroservice.Areas.Cards.Handlers.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CardMicroservice.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CardsController(IMediator mediator) : ControllerBase
    {
        [HttpPost("actions")]
        public async Task<GetCardActionsQueryResponse> Get(GetCardActionsQuery query)
        {
            return await mediator.Send(query);
        }
    }
}

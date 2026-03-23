
using FlashBank.Application.Transfer.DTO;
using FlashBank.Application.Transfer.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace FlashBank.Api.Transfer.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors("CustomCorsPolicy")]
    public class TransactionsController : ControllerBase
    {
        private readonly ILogger<TransactionsController> _logger;
        private readonly ITransferService _transferService;
        public TransactionsController(ILogger<TransactionsController> logger, ITransferService transferService)
        {
            _logger = logger;
            _transferService = transferService;
        }


        [HttpPost("PostTransfer")]
        public async Task<IActionResult> PostTransfer([FromBody] TransferRequest request, CancellationToken cancellationToken)
        {
            var result = await _transferService.PostTransfer(request.NumnerAccount, request.Amount, request.Money, request.Description, cancellationToken);
            return Ok(result);
        }
    }
}

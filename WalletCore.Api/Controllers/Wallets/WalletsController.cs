using MediatR;
using Microsoft.AspNetCore.Mvc;
using WalletCore.Api.Controllers.Wallets.Contracts;
using WalletCore.Application.Dtos;
using WalletCore.Application.Handlers.CreateWallet;
using WalletCore.Application.Handlers.Transfer;
using WalletCore.Application.Interfaces;
using WalletCore.Application.Queries.History;
using WalletCore.Domain.Exceptions;

namespace WalletCore.Api.Controllers.Wallets;

[ApiController]
[Route("api/[controller]")]
public class WalletsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWalletQueryService _queryService;

    public WalletsController(IMediator mediator, IWalletQueryService queryService)
    {
        _mediator = mediator;
        _queryService = queryService;
    }

    /// <summary>
    /// Создание нового кошелька пользователя с начальным балансом
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateWalletRequest request, CancellationToken ct)
    {
        try
        {
            // Маппим DTO во внутреннюю CQRS команду Application слоя
            var command = new CreateWalletCommand(request.UserId, request.InitialBalance);

            var walletId = await _mediator.Send(command, ct);

            // Возвращаем HTTP 201 Created и ID созданного ресурса
            return CreatedAtAction(nameof(GetHistory), new { id = walletId }, walletId);
        }
        catch (DomainException ex)
        {
            // Если передан отрицательный баланс, домен выбросит исключение. 
            // Перехватываем его и отдаем понятный HTTP 400 со стороны API.
            return BadRequest(new { Error = ex.Message });
        }
    }

    /// <summary>
    /// Эндпоинт перевода денег между кошельками под жесткой защитой от Race Condition
    /// </summary>
    [HttpPost("transfer")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken ct)
    {
        try
        {
            // Формируем команду для MediatR
            var command = new TransferCommand(request.SourceWalletId, request.DestinationWalletId, request.Amount);

            var result = await _mediator.Send(command, ct);

            if (result) return Ok(new { Message = "Перевод успешно выполнен" });

            return BadRequest("Не удалось выполнить операцию перевода");
        }
        catch (DomainException ex)
        {
            // Перехватываем бизнес-ошибки доменного слоя и превращаем в HTTP 400
            return BadRequest(new { Error = ex.Message });
        }
        catch (Exception ex)
        {
            // Системные ошибки (логируются middleware) превращаем в HTTP 500
            return StatusCode(500, new { Error = "Внутренняя ошибка сервера при процессе транзакции" });
        }
    }

    /// <summary>
    /// Высокопроизводительное чтение истории без аллокаций памяти и с покрывающим индексом
    /// </summary>
    [HttpGet("{id:guid}/history")]
    [ProducesResponseType(typeof(TransactionDto[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistory(
        [FromRoute] Guid id,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10,
        CancellationToken ct = default)
    {
        // Инициализируем легковесную структуру (без аллокаций в Heap)
        var query = new HistoryQuery
        {
            WalletId = id,
            Skip = skip,
            Take = take
        };

        // ValueTask экономит выделение Task в куче
        var history = await _queryService.GetHistoryAsync(query, ct);

        return Ok(history);
    }
}
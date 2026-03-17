using System;
using System.Threading.Tasks;
using CreditCardApi.Application.DTOs;
using CreditCardApi.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CreditCardApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardsController : ControllerBase
    {
        private readonly CardService _cardService;

        public CardsController(CardService cardService)
        {
            _cardService = cardService;
        }

        /// <summary>
        /// Create a new card
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CardResponseDto>> CreateCard([FromBody] CreateCardDto dto)
        {
            var card = await _cardService.CreateCard(dto.CreditLimit);

            var response = new CardResponseDto
            {
                Id = card.Id,
                CreditLimit = card.CreditLimit,
                CreatedAt = card.CreatedAt
            };

            return CreatedAtAction(nameof(GetCard), new { cardId = card.Id }, response);
        }

        /// <summary>
        /// Get a card by Id
        /// </summary>
        [HttpGet("{cardId:guid}")]
        public async Task<ActionResult<CardResponseDto>> GetCard(Guid cardId)
        {
            var card = await _cardService.GetCard(cardId);

            var response = new CardResponseDto
            {
                Id = card.Id,
                CreditLimit = card.CreditLimit,
                CreatedAt = card.CreatedAt
            };

            return Ok(response);
        }


        // [HttpGet("{cardId:guid}")]
        // public async Task<ActionResult<CardResponseDto>> GetCard(Guid cardId)
        // {
        //     var card = await _cardService.GetCard(cardId);

        //     if (card == null)
        //     {
        //         return NotFound(new
        //         {
        //             message = $"Card with id '{cardId}' was not found."
        //         });
        //     }

        //     var response = new CardResponseDto
        //     {
        //         Id = card.Id,
        //         CreditLimit = card.CreditLimit,
        //         CreatedAt = card.CreatedAt
        //     };

        //     return Ok(response);
        // }

        /// <summary>
        /// Get available balance of a card in specified currency
        /// </summary>
        [HttpGet("{cardId:guid}/balance")]
        public async Task<ActionResult<CardBalanceDto>> GetAvailableBalance(Guid cardId, [FromQuery] string? currency = null)
        {
            var balance = await _cardService.GetAvailableBalance(cardId, currency);
            return Ok(balance);
        }
    }
}
using EShop.Checkout.Application.DTOs;
using EShop.Checkout.Application.Services;
using EShop.Checkout.Domain.Exceptions;
using EShop.Checkout.Presentation.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace EShop.Checkout.Presentation.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(
                request.CustomerId, cancellationToken);

            return CreatedAtAction(
                nameof(GetOrder),
                new { orderId = order.OrderId },
                order);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

    [HttpGet("{orderId:guid}")]
    public async Task<ActionResult<OrderDto>> GetOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderAsync(
            orderId, cancellationToken);

        if (order is null)
        {
            return NotFound(new
            {
                code = "order.not_found",
                message = $"Order '{orderId}' was not found."
            });
        }

        return Ok(order);
    }

    [HttpPost("{orderId:guid}/items")]
    public async Task<ActionResult<OrderDto>> AddItem(
        Guid orderId,
        [FromBody] AddOrderItemRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedOrder = await _orderService.AddItemAsync(
                orderId,
                request.ProductId,
                request.Quantity,
                cancellationToken);

            return Ok(updatedOrder);
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

    [HttpPost("{orderId:guid}/place")]
    public async Task<ActionResult<OrderDto>> PlaceOrder(
        Guid orderId,
        [FromBody] PlaceOrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedOrder = await _orderService.PlaceOrderAsync(
                orderId,
                request.Street,
                request.PostalCode,
                request.City,
                request.Country,
                cancellationToken);

            return Ok(updatedOrder);
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                code = "validation.invalid_argument",
                message = ex.Message
            });
        }
    }

        [HttpGet("customer/{customerId:guid}")]
    public async Task<IActionResult> GetOrdersByCustomerId(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetOrdersByCustomerIdAsync(
            customerId,
            cancellationToken);

        return Ok(orders);
    }

    [HttpDelete("{orderId:guid}")]
    public async Task<IActionResult> DeleteOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _orderService.DeleteOrderAsync(
                orderId,
                cancellationToken);

            return NoContent();
        }
        catch (DomainException ex)
        {
            return MapDomainException(ex);
        }
    }

    private ActionResult MapDomainException(DomainException ex)
        => ex switch
        {
            OrderNotFoundException => NotFound(new
            {
                code = ex.Code,
                message = ex.Message
            }),

            InvalidQuantityException quantityEx => BadRequest(new
            {
                code = quantityEx.Code,
                message = quantityEx.Message,
                attemptedQuantity = quantityEx.AttemptedQuantity
            }),

            OrderModificationForbiddenException modificationEx
                => UnprocessableEntity(new
                {
                    code = modificationEx.Code,
                    message = modificationEx.Message,
                    orderId = modificationEx.OrderId
                }),

            _ => UnprocessableEntity(new
            {
                code = ex.Code,
                message = ex.Message
            })
        };
}
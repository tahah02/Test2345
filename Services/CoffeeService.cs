using ChannelApp.DTOs;
using ChannelApp.Models;
using ChannelApp.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Services
{
    public class CoffeeService : ICoffeeService
    { 
        private readonly ICoffeeRepository _repository;

        public CoffeeService(ICoffeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<TableResponse> RegisterTableAsync(CreateTableRequest request, CancellationToken cancellationToken)
        {
            var existingTable = await _repository.GetTableByNumberOrTokenAsync(request.TableNumber, request.QrCodeToken, cancellationToken);
            if (existingTable != null)
            {
                throw new InvalidOperationException("Table with the same table number or QR code token already exists.");
            }

            var table = new Table
            {
                TableNumber = request.TableNumber,
                QrCodeToken = request.QrCodeToken,
                LocationDescription = request.LocationDescription,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddTableAsync(table, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToTableResponse(table);
        }

        public async Task<TableResponse> GetTableByQrTokenAsync(string qrCodeToken, CancellationToken cancellationToken)
        {
            var table = await _repository.GetTableByQrTokenAsync(qrCodeToken, cancellationToken);
            if (table == null)
            {
                throw new KeyNotFoundException($"Table with QR token '{qrCodeToken}' was not found.");
            }

            return MapToTableResponse(table);
        }

        public async Task<MenuItemResponse> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken cancellationToken)
        {
            var menuItem = new MenuItem
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category,
                ImageUrl = request.ImageUrl,
                IsAvailable = request.IsAvailable,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddMenuItemAsync(menuItem, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToMenuItemResponse(menuItem);
        }

        public async Task<List<MenuItemResponse>> GetMenuItemsAsync(string? category, CancellationToken cancellationToken)
        {
            var items = await _repository.GetMenuItemsAsync(category, cancellationToken);
            return items.Select(MapToMenuItemResponse).ToList();
        }

        public async Task<OrderResponse> PlaceOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var table = await _repository.GetTableByQrTokenAsync(request.QrCodeToken, cancellationToken);
            if (table == null)
            {
                throw new KeyNotFoundException($"Table with QR token '{request.QrCodeToken}' was not found.");
            }

            if (!table.IsActive)
            {
                throw new InvalidOperationException("Table is inactive.");
            }

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var itemReq in request.Items)
            {
                var menuItem = await _repository.GetMenuItemByIdAsync(itemReq.MenuItemId, cancellationToken);
                if (menuItem == null || !menuItem.IsAvailable)
                {
                    throw new KeyNotFoundException($"Menu item with ID {itemReq.MenuItemId} was not found or is unavailable.");
                }

                var subtotal = menuItem.Price * itemReq.Quantity;
                totalAmount += subtotal;

                orderItems.Add(new OrderItem
                {
                    MenuItemId = menuItem.Id,
                    Quantity = itemReq.Quantity,
                    UnitPrice = menuItem.Price
                });
            }

            var dateStr = DateTime.UtcNow.ToString("yyyyMMdd");
            var randomSuffix = new Random().Next(1000, 9999);
            var orderReference = string.Format("ORD-{0}-{1}", dateStr, randomSuffix);

            var order = new Order
            {
                OrderReference = orderReference,
                TableId = table.Id,
                Table = table,
                CustomerName = request.CustomerName,
                Status = OrderStatus.Pending,
                TotalAmount = totalAmount,
                SpecialInstructions = request.SpecialInstructions,
                CreatedAt = DateTime.UtcNow,
                Items = orderItems
            };

            await _repository.AddOrderAsync(order, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToOrderResponse(order);
        }

        public async Task<OrderResponse> GetOrderByReferenceAsync(string orderReference, CancellationToken cancellationToken)
        {
            var order = await _repository.GetOrderByReferenceAsync(orderReference, cancellationToken);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with reference '{orderReference}' was not found.");
            }

            return MapToOrderResponse(order);
        }

        public async Task<OrderResponse> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
        {
            var order = await _repository.GetOrderByIdAsync(id, cancellationToken);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {id} was not found.");
            }

            order.UpdateStatus(request.Status);
            await _repository.SaveChangesAsync(cancellationToken);

            return MapToOrderResponse(order);
        }

        private static TableResponse MapToTableResponse(Table t) => new()
        {
            Id = t.Id,
            TableNumber = t.TableNumber,
            QrCodeToken = t.QrCodeToken,
            LocationDescription = t.LocationDescription,
            IsActive = t.IsActive,
            CreatedAt = t.CreatedAt
        };

        private static MenuItemResponse MapToMenuItemResponse(MenuItem m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description,
            Price = m.Price,
            Category = m.Category,
            ImageUrl = m.ImageUrl,
            IsAvailable = m.IsAvailable,
            CreatedAt = m.CreatedAt
        };

        private static OrderResponse MapToOrderResponse(Order o) => new()
        {
            Id = o.Id,
            OrderReference = o.OrderReference,
            TableId = o.TableId,
            TableNumber = o.Table?.TableNumber ?? string.Empty,
            CustomerName = o.CustomerName,
            Status = o.Status.ToString(),
            TotalAmount = o.TotalAmount,
            SpecialInstructions = o.SpecialInstructions,
            CreatedAt = o.CreatedAt,
            Items = o.Items.Select(i => new OrderItemResponse
            {
                MenuItemId = i.MenuItemId,
                MenuItemName = i.MenuItem?.Name ?? string.Empty,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.Subtotal
            }).ToList()
        };
    }
}

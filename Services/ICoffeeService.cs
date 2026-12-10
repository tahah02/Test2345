using ChannelApp.DTOs;
using ChannelApp.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Services
{
    public interface ICoffeeService
    {
        Task<TableResponse> RegisterTableAsync(CreateTableRequest request, CancellationToken cancellationToken = default);
        Task<TableResponse> GetTableByQrTokenAsync(string qrCodeToken, CancellationToken cancellationToken = default);

        Task<MenuItemResponse> CreateMenuItemAsync(CreateMenuItemRequest request, CancellationToken cancellationToken = default);
        Task<List<MenuItemResponse>> GetMenuItemsAsync(string? category, CancellationToken cancellationToken = default);

        Task<OrderResponse> PlaceOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
        Task<OrderResponse> GetOrderByReferenceAsync(string reference, CancellationToken cancellationToken = default);
        Task<OrderResponse> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default);
    }
}

using ChannelApp.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Repositories
{
    public interface ICoffeeRepository
    {
        Task<Table?> GetTableByQrTokenAsync(string qrCodeToken, CancellationToken cancellationToken);
        Task<Table?> GetTableByNumberOrTokenAsync(string tableNumber, string qrCodeToken, CancellationToken cancellationToken);
        Task<Table?> GetTableByIdAsync(int id, CancellationToken cancellationToken);
        Task<Table?> GetTableByNumberAsync(string tableNumber, CancellationToken cancellationToken);
        Task<Table> AddTableAsync(Table table, CancellationToken cancellationToken);
        
        Task<MenuItem?> GetMenuItemByIdAsync(int id, CancellationToken cancellationToken);
        Task<MenuItem> AddMenuItemAsync(MenuItem menuItem, CancellationToken cancellationToken);
        Task<List<MenuItem>> GetMenuItemsAsync(string? category, CancellationToken cancellationToken);
        
        Task<Order?> GetOrderByReferenceAsync(string orderReference, CancellationToken cancellationToken);
        Task<Order?> GetOrderByIdAsync(int id, CancellationToken cancellationToken);
        Task<Order> AddOrderAsync(Order order, CancellationToken cancellationToken);
        Task UpdateOrderAsync(Order order, CancellationToken cancellationToken);
        
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}

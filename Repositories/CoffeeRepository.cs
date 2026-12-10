using ChannelApp.Data;
using ChannelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Repositories
{
    public class CoffeeRepository : ICoffeeRepository
    {
        private readonly AppDbContext _context;

        public CoffeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Table> AddTableAsync(Table table, CancellationToken cancellationToken)
        {
            var entry = await _context.Tables.AddAsync(table, cancellationToken);
            return entry.Entity;
        }

        public async Task<Table?> GetTableByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Tables
                .Include(t => t.Orders)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<Table?> GetTableByNumberAsync(string tableNumber, CancellationToken cancellationToken)
        {
            return await _context.Tables
                .Include(t => t.Orders)
                .FirstOrDefaultAsync(t => t.TableNumber == tableNumber, cancellationToken);
        }

        public async Task<Table?> GetTableByQrTokenAsync(string qrCodeToken, CancellationToken cancellationToken)
        {
            return await _context.Tables
                .Include(t => t.Orders)
                .FirstOrDefaultAsync(t => t.QrCodeToken == qrCodeToken, cancellationToken);
        }

        public async Task<Table?> GetTableByNumberOrTokenAsync(string tableNumber, string qrCodeToken, CancellationToken cancellationToken)
        {
            return await _context.Tables
                .FirstOrDefaultAsync(t => t.TableNumber == tableNumber || t.QrCodeToken == qrCodeToken, cancellationToken);
        }

        public async Task<MenuItem> AddMenuItemAsync(MenuItem menuItem, CancellationToken cancellationToken)
        {
            var entry = await _context.MenuItems.AddAsync(menuItem, cancellationToken);
            return entry.Entity;
        }

        public async Task<MenuItem?> GetMenuItemByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.MenuItems.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<List<MenuItem>> GetMenuItemsAsync(string? category, CancellationToken cancellationToken)
        {
            var query = _context.MenuItems.AsQueryable();
            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(m => m.Category.ToLower() == category.ToLower());
            }
            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Order> AddOrderAsync(Order order, CancellationToken cancellationToken)
        {
            var entry = await _context.Orders.AddAsync(order, cancellationToken);
            return entry.Entity;
        }

        public async Task UpdateOrderAsync(Order order, CancellationToken cancellationToken)
        {
            _context.Orders.Update(order);
            await Task.CompletedTask;
        }

        public async Task<Order?> GetOrderByReferenceAsync(string orderReference, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.Items)
                    .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(o => o.OrderReference == orderReference, cancellationToken);
        }

        public async Task<Order?> GetOrderByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.Items)
                    .ThenInclude(i => i.MenuItem)
                .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

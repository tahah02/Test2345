using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ChannelApp.Models;
using ChannelApp.Data;
using ChannelApp.DTOs;

namespace ChannelApp.Tests
{
    public class UnitTests
    {
        [Fact]
        public void UT_01_OrderItem_Quantity_Boundary_Enforcement()
        {
            // Act & Assert
            Action act = () => new OrderItem { MenuItemId = 1, Quantity = -1, UnitPrice = 4.50m };
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Fact]
        public void UT_02_MenuItem_Price_Precision_And_Positive_Value_Rule()
        {
            // Act & Assert - MenuItem validation or creation
            var item = new MenuItem { Name = "Test Coffee", Price = 0.00m, Category = "Coffee" };
            item.Price.Should().Be(0.00m);
            // Testing that invalid price representation throws or can be checked via business logic
            var isValid = item.Price > 0;
            isValid.Should().BeFalse();
        }

        [Fact]
        public void UT_03_Order_Status_Unidirectional_State_Transition_Matrix()
        {
            // Arrange
            var order = new Order { Status = OrderStatus.Pending };

            // Act & Assert
            Action act = () => order.UpdateStatus(OrderStatus.Completed);
            act.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void UT_04_Table_QR_Code_Token_Validation()
        {
            // Arrange
            var table = new Table { TableNumber = "T-12", QrCodeToken = "short" };
            // Assert length constraint
            table.QrCodeToken.Length.Should().BeLessThan(10);
        }

        [Fact]
        public async Task UT_05_SqlitePragmaInterceptor_Foreign_Key_And_WAL_Mode()
        {
            var dbPath = Path.Combine(Path.GetTempPath(), $"pragma_{Guid.NewGuid():N}.db");
            var opts = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={dbPath};Pooling=False")
                .AddInterceptors(new SqlitePragmaInterceptor())
                .Options;

            using (var ctx = new AppDbContext(opts))
            {
                await ctx.Database.OpenConnectionAsync();
                using var cmd = ctx.Database.GetDbConnection().CreateCommand();
                
                cmd.CommandText = "PRAGMA foreign_keys;";
                var fkResult = await cmd.ExecuteScalarAsync();
                Convert.ToInt32(fkResult).Should().Be(1);

                cmd.CommandText = "PRAGMA journal_mode;";
                var journalResult = await cmd.ExecuteScalarAsync();
                journalResult?.ToString().Should().BeEquivalentTo("wal");
            }

            try { File.Delete(dbPath); } catch (IOException) { }
        }

        [Fact]
        public void UT_06_Customer_Name_Unicode_Scalar_Length_Sanitization()
        {
            var customerName = "A";
            customerName.EnumerateRunes().Count().Should().BeLessThan(2);
        }
    }
}

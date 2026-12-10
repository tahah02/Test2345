using System;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ChannelApp;
using ChannelApp.Models;
using ChannelApp.DTOs;

namespace ChannelApp.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task IT_01_Register_Cafe_Table_Success_Contract()
        {
            var client = _factory.CreateClient();
            var request = new CreateTableRequest
            {
                TableNumber = "TEST-IT01-TABLE",
                QrCodeToken = "qr-tok-it01-uniq-987654",
                LocationDescription = "Terrace Section"
            };

            var response = await client.PostAsJsonAsync("/api/v1/tables", request);
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<TableResponse>();
            result.Should().NotBeNull();
            result!.TableNumber.Should().Be("TEST-IT01-TABLE");
            result.IsActive.Should().BeTrue();
            result.CreatedAt.Should().NotBe(default(DateTime));
        }

        [Fact]
        public async Task IT_02_Get_Table_By_QR_Code_Resolution_Success()
        {
            var client = _factory.CreateClient();
            var token = "qr-tok-it02-" + Guid.NewGuid().ToString("N");
            var request = new CreateTableRequest
            {
                TableNumber = "TEST-IT02-" + Guid.NewGuid().ToString("N").Substring(0, 4),
                QrCodeToken = token,
                LocationDescription = "Window Side"
            };

            await client.PostAsJsonAsync("/api/v1/tables", request);

            var response = await client.GetAsync($"/api/v1/tables/qr/{token}");
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await response.Content.ReadFromJsonAsync<TableResponse>();
            result.Should().NotBeNull();
            result!.QrCodeToken.Should().Be(token);
        }

        [Fact]
        public async Task IT_03_Place_Order_Via_QR_Scan_Checkout_Success()
        {
            var client = _factory.CreateClient();
            var token = "qr-tok-it03-" + Guid.NewGuid().ToString(
 "N");
            var tableReq = new CreateTableRequest
            {
                TableNumber = "TEST-IT03-" + Guid.NewGuid().ToString("N").Substring(0, 4),
                QrCodeToken = token,
                LocationDescription = "Bar Stool"
            };
            await client.PostAsJsonAsync("/api/v1/tables", tableReq);

            var menuReq = new CreateMenuItemRequest
            {
                Name = "Mocha Latte IT03",
                Description = "Rich espresso with chocolate",
                Price = 5.25m,
                Category = "Coffee",
                IsAvailable = true
            };
            var menuRes = await client.PostAsJsonAsync("/api/v1/menu", menuReq);
            var menuCreated = await menuRes.Content.ReadFromJsonAsync<MenuItemResponse>();

            var orderReq = new CreateOrderRequest
            {
                QrCodeToken = token,
                CustomerName = "Sarah Jenkins",
                SpecialInstructions = "Extra hot, oat milk please",
                Items = new()
                {
                    new OrderItemRequest { MenuItemId = menuCreated!.Id, Quantity = 2 }
                }
            };

            var orderResponse = await client.PostAsJsonAsync("/api/v1/orders", orderReq);
            orderResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var orderResult = await orderResponse.Content.ReadFromJsonAsync<OrderResponse>();
            orderResult.Should().NotBeNull();
            orderResult!.OrderReference.Should().StartWith("ORD-");
            orderResult.CustomerName.Should().Be("Sarah Jenkins");
            orderResult.Status.Should().Be("Pending");
            orderResult.TotalAmount.Should().Be(10.50m);
        }

        [Fact]
        public async Task IT_04_Conflict_Rejection_On_Duplicate_Table_Number_Or_QR_Token()
        {
            var client = _factory.CreateClient();
            var token = "qr-tok-it04-" + Guid.NewGuid().ToString("N");
            var tableNumber = "TEST-IT04-" + Guid.NewGuid().ToString("N").Substring(0, 4);

            var request = new CreateTableRequest
            {
                TableNumber = tableNumber,
                QrCodeToken = token,
                LocationDescription = "Patio"
            };

            await client.PostAsJsonAsync("/api/v1/tables", request);

            // Duplicate creation attempt
            var duplicateResponse = await client.PostAsJsonAsync("/api/v1/tables", request);
            duplicateResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task IT_05_Unprocessable_Entity_On_Invalid_Menu_Item_Or_Inactive_Table_Order()
        {
            var client = _factory.CreateClient();
            var orderReq = new CreateOrderRequest
            {
                QrCodeToken = "non-existent-qr-token",
                CustomerName = "Elena Rostova",
                Items = new()
                {
                    new OrderItemRequest { MenuItemId = 99999, Quantity = 1 }
                }
            };

            var response = await client.PostAsJsonAsync("/api/v1/orders", orderReq);
            ((int)response.StatusCode).Should().BeOneOf(404, 422);
        }

        [Fact]
        public async Task IT_06_Health_Check_Endpoint_Diagnostic_Verification()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/health");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}

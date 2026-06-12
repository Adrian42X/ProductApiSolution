using API.Tests.Helpers;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace API.Tests
{
    public class AuthorizationIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;
        public AuthorizationIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _factory= factory;
        }

        [Fact]
        public async Task GetProducts_WithoutToken_Returns401()
        {
            var response = await _client.GetAsync("/api/v1/products");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetProducts_WithValidToken_Returns200()
        {
            var token = TokenHelper.GenerateToken("admin", "Admin");
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/v1/products");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetItems_WithoutToken_Returns401()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/v1/items");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetItems_WithValidToken_Returns200()
        {
            var token = TokenHelper.GenerateToken("admin", "Admin");
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/v1/items");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task PostProduct_WithExpiredToken_Returns401()
        {
            // Token with -1 minute expiry = already expired
            var token = TokenHelper.GenerateToken_WithExpiry(DateTime.UtcNow.AddMinutes(-1));
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.PostAsJsonAsync("/api/v1/products",
                new { productName = "Test" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}

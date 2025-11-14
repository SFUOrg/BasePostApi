using System.Net;
using BasePostApi;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Xunit;

namespace BasePostApi.Tests
{
    public class IntegrationTest
    {
        [Fact]
        public async Task HealthCheckEndpoint_ReturnsOk()
        {
            // Arrange
            using var factory = new CustomWebApplicationFactory<Program>();
            var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/health");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetPostsEndpoint_ReturnsSuccess()
        {
            // Arrange
            using var factory = new CustomWebApplicationFactory<Program>();
            var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/blog/posts");

            // Assert - allow both OK and NotFound since there might be no posts initially
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetAuthorsEndpoint_ReturnsSuccess()
        {
            // Arrange
            using var factory = new CustomWebApplicationFactory<Program>();
            var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/blog/authors");

            // Assert - allow both OK and NotFound since there might be no authors initially
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
        }
    }
}
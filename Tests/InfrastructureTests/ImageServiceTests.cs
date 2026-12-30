using FluentAssertions;
using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace Tests.InfrastructureTests;

public class ImageServiceTests : IDisposable
{
    private readonly string _webRoot = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public async Task DeleteImage_ShouldRemoveTheSavedFile()
    {
        // Arrange
        var environment = new Mock<IWebHostEnvironment>();
        environment.Setup(x => x.WebRootPath).Returns(_webRoot);
        var imageService = new ImageService(environment.Object);

        using var image = new MemoryStream([1, 2, 3]);
        var imagePath = await imageService.SaveImageAsync(image, "soup.jpg");
        SavedFiles().Should().HaveCount(1);

        // Act
        await imageService.DeleteImageAsync(imagePath);

        // Assert
        SavedFiles().Should().BeEmpty();
    }

    public void Dispose() => Directory.Delete(_webRoot, recursive: true);

    private string[] SavedFiles() => Directory.GetFiles(_webRoot, "*", SearchOption.AllDirectories);
}

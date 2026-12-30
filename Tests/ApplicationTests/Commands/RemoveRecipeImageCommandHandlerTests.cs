using Application.Interfaces;
using Application.Recipes.Commands.RemoveRecipeImage;
using Domain.Entities;
using FluentAssertions;
using Moq;

namespace Tests.ApplicationTests.Commands;

public class RemoveRecipeImageCommandHandlerTests
{
    private const string ImagePath = "/images/recipes/soup.jpg";

    private readonly Guid _userId = Guid.NewGuid();
    private readonly Mock<IRecipeRepository> _mockRecipeRepository = new();
    private readonly Mock<IImageService> _mockImageService = new();
    private readonly RemoveRecipeImageCommandHandler _handler;

    public RemoveRecipeImageCommandHandlerTests()
    {
        var mockCurrentUserService = new Mock<ICurrentUserService>();
        mockCurrentUserService.Setup(x => x.GetUserId()).Returns(_userId);

        _handler = new RemoveRecipeImageCommandHandler(
            _mockRecipeRepository.Object,
            _mockImageService.Object,
            mockCurrentUserService.Object);
    }

    [Fact]
    public async Task Handle_OwnRecipe_ShouldClearPathAndDeleteFile()
    {
        // Arrange
        var recipe = AddRecipe(ownerId: _userId);

        // Act
        var result = await _handler.Handle(new RemoveRecipeImageCommand { RecipeId = recipe.Id }, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        recipe.ImagePath.Should().BeNull();
        _mockRecipeRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
        _mockImageService.Verify(x => x.DeleteImageAsync(ImagePath), Times.Once);
    }

    [Fact]
    public async Task Handle_AnotherUsersRecipe_ShouldFailAndKeepImage()
    {
        // Arrange
        var recipe = AddRecipe(ownerId: Guid.NewGuid());

        // Act
        var result = await _handler.Handle(new RemoveRecipeImageCommand { RecipeId = recipe.Id }, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        recipe.ImagePath.Should().Be(ImagePath);
        _mockImageService.Verify(x => x.DeleteImageAsync(It.IsAny<string>()), Times.Never);
    }

    private Recipe AddRecipe(Guid ownerId)
    {
        var recipe = new Recipe { Id = Guid.NewGuid(), UserId = ownerId, ImagePath = ImagePath };
        _mockRecipeRepository.Setup(x => x.GetByIdAsync(recipe.Id)).ReturnsAsync(recipe);
        return recipe;
    }
}

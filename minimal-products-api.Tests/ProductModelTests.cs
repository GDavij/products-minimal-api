using minimal_products_api.App.Products;
using minimal_products_api.Models;
using Shouldly;

namespace minimal_products_api.Tests;

public sealed class ProductModelTests
{
    [Fact]
    public void ProductCreate_ShouldInitializeTrimmedFieldsAndId_WhenArgumentsAreValid()
    {
        // Arrange
        var name = "  Mechanical Keyboard  ";
        var description = "  Tactile switches  ";
        var price = 149.90m;
        var category = "  Peripherals  ";

        // Act
        var product = Product.Create(name, description, price, category);

        // Assert
        product._id.ShouldNotBeNull();
        product.Name.ShouldBe("Mechanical Keyboard");
        product.Description.ShouldBe("Tactile switches");
        product.Price.ShouldBe(149.90m);
        product.Category.ShouldBe("Peripherals");
    }

    [Theory]
    [InlineData("", "Peripherals", 10)]
    [InlineData("   ", "Peripherals", 10)]
    [InlineData("Keyboard", "", 10)]
    public void ProductCreate_ShouldThrowArgumentException_WhenRequiredTextIsEmpty(
        string name,
        string category,
        decimal price)
    {
        // Arrange & Act
        var act = () => Product.Create(name, null, price, category);

        // Assert
        Should.Throw<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5.50)]
    public void ProductCreate_ShouldThrowArgumentOutOfRangeException_WhenPriceIsNotPositive(decimal price)
    {
        // Arrange & Act
        var act = () => Product.Create("Keyboard", null, price, "Peripherals");

        // Assert
        Should.Throw<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void ProductResponseFromEntity_ShouldMapAllFields_WhenProductIsValid()
    {
        // Arrange
        var product = Product.Create("Mouse", "Wireless", 79.50m, "Peripherals");

        // Act
        var response = ProductResponse.FromEntity(product);

        // Assert
        response.Id.ShouldBe(product._id!.Value.ToString());
        response.Name.ShouldBe("Mouse");
        response.Description.ShouldBe("Wireless");
        response.Price.ShouldBe(79.50m);
        response.Category.ShouldBe("Peripherals");
        response.CreatedAtUtc.ShouldBe(product.CreatedAtUtc);
    }

    [Fact]
    public void CategoryCreate_ShouldInitializeTrimmedNameAndId_WhenNameIsValid()
    {
        // Arrange
        var name = "  Electronics  ";

        // Act
        var category = Category.Create(name);

        // Assert
        category._id.ShouldNotBeNull();
        category.Name.ShouldBe("Electronics");
    }
}

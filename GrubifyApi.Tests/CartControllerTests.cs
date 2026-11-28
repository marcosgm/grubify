using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GrubifyApi.Tests;

public class CartControllerTests
{
    [Fact]
    public void RepeatedAddItemDoesNotRetainLargePerRequestBuffers()
    {
        var controller = new CartController();
        var userId = Guid.NewGuid().ToString();
        var request = new AddCartItemRequest { FoodItemId = 1, Quantity = 1 };

        // Force a collection before measuring retained memory, then exercise the same cart.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        var before = GC.GetTotalMemory(forceFullCollection: true);
        Cart? cart = null;
        for (var i = 0; i < 8; i++)
        {
            var response = controller.AddItemToCart(userId, request);
            cart = Assert.IsType<Cart>(Assert.IsType<OkObjectResult>(response.Result).Value);
        }

        var retainedBytes = GC.GetTotalMemory(forceFullCollection: true) - before;
        Assert.NotNull(cart);
        Assert.Single(cart.Items);
        Assert.Equal(8, cart.Items[0].Quantity);
        Assert.True(retainedBytes < 20 * 1024 * 1024,
            $"Eight cart additions retained {retainedBytes} bytes (expected less than 20 MiB).");
    }
}

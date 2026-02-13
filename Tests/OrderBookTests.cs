using SimpleOrderBookApp.Classes;
using SimpleOrderBookApp.Enums;

namespace TestProject1;

public class OrderBookTests
{
    [Fact]
    public void Constructor_ShouldInitializeAllCollections()
    {
        // Arrange & Act
        var orderBook = new OrderBook();
        
        // Assert
        Assert.NotNull(orderBook.BuyOrders);
        Assert.NotNull(orderBook.BuyOrderLookUpTable);
        Assert.NotNull(orderBook.SellOrders);
        Assert.NotNull(orderBook.SellOrderLookUpTable);
    }
    
    [Fact]
    public void Constructor_ShouldInitializeEmptyCollections()
    {
        // Arrange & Act
        var orderBook = new OrderBook();
        
        // Assert
        Assert.Empty(orderBook.BuyOrderLookUpTable);
        Assert.Empty(orderBook.SellOrderLookUpTable);
        Assert.Equal(0, orderBook.BuyOrders.Count);
        Assert.Equal(0, orderBook.SellOrders.Count);
    }
    
    [Fact]
    public void AddOrder_ShouldAddBuyOrder_WhenOrderTypeIsBuy()
    {
        // Arrange
        var orderBook = new OrderBook();
        var buyOrder = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.50m,
            Quantity = 10 
        };
        
        // Act
        var result = orderBook.AddOrder(buyOrder);
        
        // Assert
        Assert.True(result);
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(100.50m));
        Assert.Single(orderBook.BuyOrderLookUpTable[100.50m]);
    }
    
    [Fact]
    public void AddOrder_ShouldAddSellOrder_WhenOrderTypeIsSell()
    {
        // Arrange
        var orderBook = new OrderBook();
        var sellOrder = new Order 
        { 
            OrderType = OrderType.Sell, 
            Price = 100.50m,
            Quantity = 10 
        };
        
        // Act
        var result = orderBook.AddOrder(sellOrder);
        
        // Assert
        Assert.True(result);
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(100.50m));
    }
    
    [Fact]
    public void AddOrder_ShouldReturnFalse_WhenOrderTypeIsInvalid()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order = new Order 
        { 
            OrderType = (OrderType)999, // Invalid enum value
            Price = 100.50m 
        };
        
        // Act
        var result = orderBook.AddOrder(order);
        
        // Assert
        Assert.False(result);
    }
    
    [Fact]
    public void AddBuyOrder_ShouldCreateNewQueue_WhenPriceLevelDoesNotExist()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.00m,
            Quantity = 5 
        };
        
        // Act
        orderBook.AddOrder(order);
        
        // Assert
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(100.00m));
        Assert.Single(orderBook.BuyOrderLookUpTable[100.00m]);
    }
    
    [Fact]
    public void AddBuyOrder_ShouldAddToExistingQueue_WhenPriceLevelExists()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order1 = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.00m,
            Quantity = 5 
        };
        var order2 = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.00m,
            Quantity = 10 
        };
        
        // Act
        orderBook.AddOrder(order1);
        orderBook.AddOrder(order2);
        
        // Assert
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(100.00m));
        Assert.Equal(2, orderBook.BuyOrderLookUpTable[100.00m].Count);
    }
    
    [Fact]
    public void AddBuyOrder_ShouldMaintainFIFOOrder()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order1 = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.00m,
            Quantity = 5 
        };
        var order2 = new Order 
        { 
            OrderType = OrderType.Buy, 
            Price = 100.00m,
            Quantity = 10 
        };
        
        // Act
        orderBook.AddOrder(order1);
        orderBook.AddOrder(order2);
        
        // Assert
        var queue = orderBook.BuyOrderLookUpTable[100.00m];
        var firstOrder = queue.Peek();
        Assert.Equal(5, firstOrder.Quantity); // First order added should be first
    }
    
    [Fact]
    public void AddBuyOrder_ShouldHandleMultiplePriceLevels()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order1 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 5 };
        var order2 = new Order { OrderType = OrderType.Buy, Price = 101.00m, Quantity = 10 };
        var order3 = new Order { OrderType = OrderType.Buy, Price = 99.00m, Quantity = 15 };
        var order4 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 100 };
        // Act
        orderBook.AddOrder(order1);
        orderBook.AddOrder(order2);
        orderBook.AddOrder(order3);
        orderBook.AddOrder(order4);
        
        // Assert
        Assert.Equal(3, orderBook.BuyOrderLookUpTable.Count);
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(100.00m));
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(101.00m));
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(99.00m));
    }
    
    [Fact]
    public void AddSellOrder_ShouldCreateNewQueue_WhenPriceLevelDoesNotExist()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order = new Order 
        { 
            OrderType = OrderType.Sell, 
            Price = 105.00m,
            Quantity = 20 
        };
    
        // Act
        orderBook.AddOrder(order);
    
        // Assert
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(105.00m));
        Assert.Single(orderBook.SellOrderLookUpTable[105.00m]);
    }

    [Fact]
    public void AddSellOrder_ShouldAddToExistingQueue_WhenPriceLevelExists()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order1 = new Order 
        { 
            OrderType = OrderType.Sell, 
            Price = 105.00m,
            Quantity = 20 
        };
        var order2 = new Order 
        { 
            OrderType = OrderType.Sell, 
            Price = 105.00m,
            Quantity = 15 
        };
    
        // Act
        orderBook.AddOrder(order1);
        orderBook.AddOrder(order2);
    
        // Assert
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(105.00m));
        Assert.Equal(2, orderBook.SellOrderLookUpTable[105.00m].Count);
    }

    [Fact]
    public void AddSellOrder_ShouldHandleMultiplePriceLevels()
    {
        // Arrange
        var orderBook = new OrderBook();
        var order1 = new Order { OrderType = OrderType.Sell, Price = 105.00m, Quantity = 10 };
        var order2 = new Order { OrderType = OrderType.Sell, Price = 106.00m, Quantity = 15 };
        var order3 = new Order { OrderType = OrderType.Sell, Price = 104.50m, Quantity = 20 };
    
        // Act
        orderBook.AddOrder(order1);
        orderBook.AddOrder(order2);
        orderBook.AddOrder(order3);
    
        // Assert
        Assert.Equal(3, orderBook.SellOrderLookUpTable.Count);
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(105.00m));
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(106.00m));
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(104.50m));
    }

    [Fact]
    public void AddAndSubmitOrders_ShouldProcessSales()
    {
        var orderBook = new OrderBook();
        var sellOrder1 = new Order { OrderType = OrderType.Sell, Price = 105.00m, Quantity = 10 };
        var sellOrder2 = new Order { OrderType = OrderType.Sell, Price = 106.00m, Quantity = 15 };
        var sellOrder3 = new Order { OrderType = OrderType.Sell, Price = 104.50m, Quantity = 20 }; 
        
        var buyOrder1 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 5 };
        var buyOrder2 = new Order { OrderType = OrderType.Buy, Price = 101.00m, Quantity = 10 };
        var buyOrder3 = new Order { OrderType = OrderType.Buy, Price = 99.00m, Quantity = 15 };
        var buyOrder4 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 100 };
        
        orderBook.SubmitOrder(sellOrder1);
        orderBook.SubmitOrder(sellOrder2);
        orderBook.SubmitOrder(sellOrder3);
        
        orderBook.SubmitOrder(buyOrder1);
        orderBook.SubmitOrder(buyOrder2);
        orderBook.SubmitOrder(buyOrder3);
        orderBook.SubmitOrder(buyOrder4);
        
        var sellOrder4 = new Order { OrderType = OrderType.Sell, Price = 100.00m, Quantity = 20 }; 
        var buyOrder5 = new Order { OrderType = OrderType.Buy, Price = 105.00m, Quantity = 100 };
        orderBook.SubmitOrder(sellOrder4);
        orderBook.SubmitOrder(buyOrder5);
    }
    
    
    [Fact]
    public void OrderBook_ShouldMatchOrdersCorrectly_ComplexScenario()
    {
        // Arrange & Act
        var orderBook = new OrderBook();
        
        var sellOrder1 = new Order { OrderType = OrderType.Sell, Price = 105.00m, Quantity = 10 };
        var sellOrder2 = new Order { OrderType = OrderType.Sell, Price = 106.00m, Quantity = 15 };
        var sellOrder3 = new Order { OrderType = OrderType.Sell, Price = 104.50m, Quantity = 20 }; 

        var buyOrder1 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 5 };
        var buyOrder2 = new Order { OrderType = OrderType.Buy, Price = 101.00m, Quantity = 10 };
        var buyOrder3 = new Order { OrderType = OrderType.Buy, Price = 99.00m, Quantity = 15 };
        var buyOrder4 = new Order { OrderType = OrderType.Buy, Price = 100.00m, Quantity = 100 };

        orderBook.SubmitOrder(sellOrder1);
        orderBook.SubmitOrder(sellOrder2);
        orderBook.SubmitOrder(sellOrder3);

        // Assert: After adding sell orders - no matches yet
        Assert.Equal(3, orderBook.SellOrderLookUpTable.Count);
        Assert.Empty(orderBook.BuyOrderLookUpTable);

        orderBook.SubmitOrder(buyOrder1);
        orderBook.SubmitOrder(buyOrder2);
        orderBook.SubmitOrder(buyOrder3);
        orderBook.SubmitOrder(buyOrder4);

        // Assert: After adding buy orders - still no matches (prices don't cross)
        // Best sell is 104.50, best buy is 101.00 - no overlap
        Assert.Equal(3, orderBook.SellOrderLookUpTable.Count);
        Assert.Equal(3, orderBook.BuyOrderLookUpTable.Count); // 99, 100, 101
        Assert.Equal(2, orderBook.BuyOrderLookUpTable[100.00m].Count); // buyOrder1 and buyOrder4

        var sellOrder4 = new Order { OrderType = OrderType.Sell, Price = 100.00m, Quantity = 20 }; 
        orderBook.SubmitOrder(sellOrder4);

        // Assert: sellOrder4 should match with buyOrder2 (101.00) and buyOrder1/buyOrder4 (100.00)
        // sellOrder4 wants 100.00, best buy is 101.00 - MATCH!
        // 20 shares sold: 10 @ 101.00 (buyOrder2 fully filled), 10 @ 100.00 (partial fill of buyOrder1 or buyOrder4)
        Assert.False(orderBook.BuyOrderLookUpTable.ContainsKey(101.00m)); // buyOrder2 completely filled
        // Depending on implementation, either:
        // - 100.00 price level still exists with reduced quantity, OR
        // - sellOrder4 is partially filled and remains in sell book

        var buyOrder5 = new Order { OrderType = OrderType.Buy, Price = 105.00m, Quantity = 100 };
        orderBook.SubmitOrder(buyOrder5);

        // Assert: buyOrder5 should match ALL sell orders (104.50, 105.00, 106.00)
        // buyOrder5 wants up to 105.00, matches:
        // - 20 shares @ 104.50 (sellOrder3)
        // - 10 shares @ 105.00 (sellOrder1)
        // Total: 30 shares matched, 70 shares of buyOrder5 remain
        Assert.False(orderBook.SellOrderLookUpTable.ContainsKey(104.50m)); // sellOrder3 fully filled
        Assert.False(orderBook.SellOrderLookUpTable.ContainsKey(105.00m)); // sellOrder1 fully filled
        Assert.True(orderBook.SellOrderLookUpTable.ContainsKey(106.00m)); // sellOrder2 remains (price too high)
        
        // buyOrder5 should have 70 shares remaining at 105.00
        Assert.True(orderBook.BuyOrderLookUpTable.ContainsKey(105.00m));
        // Check remaining quantity in the queue
        var remainingBuyOrders = orderBook.BuyOrderLookUpTable[105.00m];
        var totalRemainingBuyQuantity = remainingBuyOrders.Sum(o => o.Quantity);
        Assert.Equal(70, totalRemainingBuyQuantity);
    }
}
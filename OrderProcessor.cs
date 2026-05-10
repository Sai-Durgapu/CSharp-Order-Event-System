using System;

public delegate void OrderPlacedHandler(Order order);

public class OrderProcessor
{
    public event OrderPlacedHandler? OnOrderPlaced;

    public void ProcessOrder(Order order)
    {
        Console.WriteLine("Order Placed: " + order.OrderId);

        if (OnOrderPlaced != null)
        {
            foreach (OrderPlacedHandler handler in OnOrderPlaced.GetInvocationList())
            {
                try
                {
                    handler(order);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}
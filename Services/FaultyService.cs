using System;

public class FaultyService
{
    public void ThrowError(Order order)
    {
        throw new Exception("Notification service failed");
    }
}
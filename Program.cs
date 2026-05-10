using System;

public class Program
{
    public static void Main(string[] args)
    {
        OrderProcessor processor = new OrderProcessor();

        EmailService emailService = new EmailService();
        SMSService smsService = new SMSService();
        LoggerService loggerService = new LoggerService();
        FaultyService faultyService = new FaultyService();

        // Subscribe services
        processor.OnOrderPlaced += emailService.SendEmail;
        processor.OnOrderPlaced += smsService.SendSMS;
        processor.OnOrderPlaced += loggerService.LogOrder;
        processor.OnOrderPlaced += faultyService.ThrowError;

        // Bonus: Unsubscribe SMS service
        processor.OnOrderPlaced -= smsService.SendSMS;

        // Create order
        Order order = new Order()
        {
            OrderId = 101,
            CustomerName = "Durgapu Sai Krishna",
            Amount = 2500
        };

        // Process order
        processor.ProcessOrder(order);
    }
}
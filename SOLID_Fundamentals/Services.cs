namespace SOLID_Fundamentals
{
    using System;

    

    public class OrderService
    {
        public void PlaceOrder(IEmailService EmailService, ISmsService SmsService, Order order)
        {
            EmailService.SendEmail(order.CustomerEmail, "Order Confirmation", "Your order has been placed");
            SmsService.SendPromotion(order.CustomerPhone, "Your order has been placed");
        }
    }

    public interface IEmailService 
    {
        public void SendEmail(string to, string subject, string body);
    }
    public interface ISmsService
    {
        public void SendPromotion(string to, string promotion);
    }

    public class EmailService : IEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email to {to}: {subject}");
        }
    }


    public class SmsService : ISmsService
    {
        public void SendPromotion(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
        }
    }
}

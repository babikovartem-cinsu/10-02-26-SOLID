namespace SOLID_Fundamentals
{

    public interface IOrderOperations
    {
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int orderId);
        
    }
    public interface ShippingProcess { void ShipOrder(Order order); }

    public interface PaymentProcess {
        void ProcessPayment(Order order);
        void GenerateInvoice(Order order);
    }
    public interface ReportProcess {
        void GenerateReport(DateTime from, DateTime to);
        void ExportToExcel(string filePath);
    }
    public interface DbInteractions {
        void BackupDatabase();
        void RestoreDatabase();
    }
    public interface Notificator { void SendNotification(Order order); }

    public class OrderManager : IOrderOperations, ShippingProcess, PaymentProcess, ReportProcess, DbInteractions
    {
    
        public void CreateOrder(Order order)
        {
            Console.WriteLine("Order created");
        }

        public void UpdateOrder(Order order)
        {
            Console.WriteLine("Order updated");
        }

        public void DeleteOrder(int orderId)
        {
            Console.WriteLine("Order deleted");
        }

        public void ProcessPayment(Order order)
        {
            Console.WriteLine("Payment processed");
        }

        public void ShipOrder(Order order)
        {
            Console.WriteLine("Order shipped");
        }

        public void GenerateInvoice(Order order)
        {
            Console.WriteLine("Invoice generated");
        }

        public void SendNotification(Order order)
        {
            Console.WriteLine("Notification sent");
        }

        public void GenerateReport(DateTime from, DateTime to)
        {
            Console.WriteLine("Report generated");
        }

        public void ExportToExcel(string filePath)
        {
            Console.WriteLine("Exported to Excel");
        }

        public void BackupDatabase()
        {
            Console.WriteLine("Database backed up");
        }

        public void RestoreDatabase()
        {
            Console.WriteLine("Database restored");
        }
    }

    public class CustomerPortal : IOrderOperations
    {
        public void CreateOrder(Order order)
        {
            Console.WriteLine("Order created by customer");
        }

        public void UpdateOrder(Order order)
        {
            Console.WriteLine("Order updated by customer");
        }

        public void DeleteOrder(int orderId)
        {
            Console.WriteLine("Order deleted by customer");
        }
        
    }
}

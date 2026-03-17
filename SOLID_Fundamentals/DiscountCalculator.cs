namespace SOLID_Fundamentals
{
    public abstract class Client { 
    
    }
    public class Discountable
    {
        virtual public decimal CalculateDiscount(decimal orderAmount)
        {
            return 0;
        }
    }

    public class RegularCustomer : Discountable
    {
        override public decimal CalculateDiscount(decimal orderAmount) {
            return orderAmount * 0.05m;
        }
    }
    public class PremiumCustomer : Discountable
    {
        override public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.10m;
        }
    }
    public class VIPCustomer : Discountable
    {
        override public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.15m;
        }
    }
    public class StudentCustomer : Discountable
    {
        override public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.08m;
        }
    }
    public class SeniorCustomer : Discountable
    {
        override public decimal CalculateDiscount(decimal orderAmount)
        {
            return orderAmount * 0.07m;
        }
    }

    public class ShippingCostCalculable
    {
        virtual public decimal CalculateShippingCost(decimal weight)
        {
            return 0;
        }
    }

    public class StandardShipping : ShippingCostCalculable
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 5.00m + (weight * 0.5m);
        }
    }
    public class ExpressShipping : ShippingCostCalculable
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 15.00m + (weight * 1.0m);
        }
    }
    public class OvernightShipping : ShippingCostCalculable
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 25.00m + (weight * 2.0m);
        }
    }
    public class InternationalShipping : ShippingCostCalculable
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 0;
        }
    }
    public class USAShipping : InternationalShipping
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 30.00m;
        }
    }
    public class EuropeShipping : InternationalShipping
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 35.00m;
        }
    }
    public class AsiaShipping : InternationalShipping
    {
        override public decimal CalculateShippingCost(decimal weight)
        {
            return 40.00m;
        }
    }
}

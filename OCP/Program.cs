using System.Runtime.InteropServices;

namespace OCP
{
    //Code smells - Class DiscountCalculator tính giảm giá theo loại khách hàng, nếu tương lai có thêm khách hàng mới sẽ phải sửa code trong class này
    /*class DiscountCalculator 
    {
        public double CalculateDiscount(string customerType, double amount) 
        {
            if (customerType == "Normal") {
                return amount * 0.05;
            } 
            else if (customerType == "VIP") {
                return amount * 0.10;
            }
            return 0;
        }
    }*/

    public interface IDiscountFomula
    {
        double CalculateDiscount(double amount);
    }

    //Các class thực thi theo từng loại : Open for êxtension
    public class NormalCustomerDiscount : IDiscountFomula
    {
        public double CalculateDiscount(double amount)
        {
            return amount*0.05;
        }
    }

    public class VipCustomerDiscount : IDiscountFomula
    {
        public double CalculateDiscount(double amount)
        {
            return amount*0.1;
        }
    }

    // Class quản lí : Close for modification
    public class DiscountCalculator
    {
        private readonly IDiscountFomula _discountFomular;

        //Dependency Injection: nhận interface qua constructor
        public DiscountCalculator (IDiscountFomula discountFomula)
        {
            _discountFomular = discountFomula;
        }

        public double Calculate(double amount)
        {
            return _discountFomular.CalculateDiscount(amount);
        }
    }
    
    internal class Program
    {
        public static void Main(string[] args)
        {
            double OrderAmount = 10000;

            IDiscountFomula normalDiscount = new NormalCustomerDiscount();
            DiscountCalculator calculator = new DiscountCalculator(normalDiscount);
            double Discount = calculator.Calculate(OrderAmount);
        }
    }

}
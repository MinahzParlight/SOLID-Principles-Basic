using System.ComponentModel;

namespace SRP
{
    
    /*Code smells - Chức năng tính tiền có tới 3 lý do để thay đổi: Thay đổi cách tính tiền, thay đổi định dạng in, thay đổi database
    public class Invoice {
        public int InvoiceID {set; get;}
        public decimal TaxRate {set; get;}
        public void CalculateTotal() { 
            // Logic tính tổng tiền
        }
        public void PrintInvoice() { 
            // Logic in hóa đơn ra máy in
        }
        public void SaveToDatabase() { 
            // Logic kết nối SQL và lưu dữ liệu
        }
    }*/

    public class Invoice
    {
        public int InvoiceID {set; get;}
        public decimal TaxRate {set; get;}
    }

    public class IinvoiceCaculator
    {
        public void CaculateTotal(decimal TaxRate)
        {}
    }
    public class IinvoicePrinter
    {
        public void PrintInvoice(){}
    }
    public class IinvoiceRepository
    {
        public void saveDatabase() {}
    }
}

namespace ISP
{
    //Code Smells: Interface quá chubby (Fat Interface), các class implement interface này phải ném ra các exception vô cùng ko cần thiết
    public class Document { }
    /*
    public interface IMachine
    {
        void Print(Document d);
        void Scan(Document d);
        void Fax(Document d);
    }
    public class MultiFunctionPrinter : IMachine
    {
        public void Print(Document d) {
            Console.WriteLine("Đang in tài liệu...");
        }
        
        public void Scan(Document d) {
            Console.WriteLine("Đang quét tài liệu...");
        }
        
        public void Fax(Document d) {
            Console.WriteLine("Đang gửi fax...");
        }
    }
    public class BasicPrinter : IMachine
    {
        public void Print(Document d) {
            Console.WriteLine("Đang in tài liệu...");
        }
        
        public void Scan(Document d) {
            throw new NotSupportedException("Máy in cơ bản không hỗ trợ chức năng Scan!");
        }
        
        public void Fax(Document d) {
            throw new NotSupportedException("Máy in cơ bản không hỗ trợ chức năng Fax!");
        }
    }
    */
    public interface IPrinter
    {
        void Print( Document d);
    }

    public interface IScaner
    {
        void Scan( Document d);
    }

    public interface IFax
    {
        void Fax( Document d);
    }

    public class MultiFunctionPrinter : IPrinter, IScaner, IFax
    {
        public void Print(Document d)
        {
            Console.WriteLine("In tài liệu ...");
        }

        public void Scan(Document d)
        {
            Console.WriteLine("Scan tài liệu ...");
        }

        public void Fax(Document d)
        {
            Console.WriteLine("Gửi fax ...");
        }
    }

    public class BasicPrinter : IPrinter
    {
        public void Print(Document d)
        {}
    }
}
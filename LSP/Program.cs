using System.Runtime.InteropServices;

namespace LSP
{
    //Code smells - Class Hình vuông kế thừa hình chữ nhật
    // Nếu gọi một rectangle = new Square(); hình chữ nhật này sẽ luôn có cd và cr bằng nhau => class hình vuông làm thay đổi tính đúng đắn của lớp cha
    /*
    class Rectangle 
    {
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int GetArea() => Width * Height;
    }

    class Square : Rectangle 
    {
        public override int Width { 
            set { base.Width = value; base.Height = value; } 
        }
        public override int Height { 
            set { base.Width = value; base.Height = value; } 
        }
    }*/

    public interface IShape
    {
        int GetArea();
    }

    public class Rectangle : IShape
    {
        public int Width {set; get;}
        public int Height {set; get;}

        public int GetArea() => Width*Height;
    }

    public class Square : IShape
    {
        public int Side {set; get;}
        public int GetArea() => Side*Side;
    }
}
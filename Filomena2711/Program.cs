using Filomena2711.Controllers;

namespace Filomena2711
{
    public class Program
    {
        public static void Main(string[] args)
        {
            StudenteControllers controller = new StudenteControllers();
            controller.Run();
        }
    }
}

using SchoolManagement.BL;
using SchoolManagement.DAL.Entities;
namespace Test
{
    public class Program
    {
        static void Main(string[] args)
        {
            Role role = new Role();
            role.Name = " Admin";
            Console.WriteLine(role.Name);
        }
    }
}

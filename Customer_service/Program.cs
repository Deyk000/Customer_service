using Customer_service.Data;
using Customer_service.Data.Models;

namespace Customer_service
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var ctx = new TechServiceDbContext();
        }
        
    }
}

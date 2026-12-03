using Customer_service.Data;
using Customer_service.Data.Models;
using Microsoft.Identity.Client;
using System.Text;

namespace Customer_service
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Console.OutputEncoding = Encoding.UTF8;
            TechServiceDbContext ctx = new TechServiceDbContext();
            GetAllCustomersAndDevices(ctx);
        }
        public static void GetAllCustomersAndDevices(TechServiceDbContext ctx)
        {
            var customers = ctx.Customers
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Devices
                })
                .ToList();
            int i = 0;
            foreach (var customer in customers)
            {
                var devices = ctx.Devices.Where(d => d.CustomerId == customers[i].Id).Select(d => d.Model).ToList();
                Console.WriteLine($"Id: {customer.Id}, Name: {customer.Name}, Devices: {devices[0]}");
                i++;
            }

        }

        public static void GetAllUnfinishedDeviceInfo(TechServiceDbContext ctx)
        {
            var repairOrderResult = ctx.RepairOrders
                .Where(c => c.IsCompleted == false)
                .Select(c => new
                {
                    c.Id,
                    c.ReportedProblem,
                    c.DeviceId,
                    c.Device.Model
                })
                .ToList();
            int i = 0;
            foreach (var order in repairOrderResult)
            {
                var devices = ctx.Devices
                    .Where(d => d.Id == repairOrderResult[i].DeviceId)
                    .Select(d => new {

                    })
                    .ToList();
                Console.WriteLine($"Id: {order.Id}, Report: {order.ReportedProblem}, Devices: {devices[0]}");
                i++;
            }
        }
        
    }
}

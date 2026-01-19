using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dependency
{
    //dependency interface
    public interface ILogger
    {
        void Log(string message);
    }
    //concrete dependency
    public class ConsoleLogger : ILogger
    {
        public void Log(string message) => Console.WriteLine($"[LOG]:{message}");
    }
    //dependent class
    public class Userservice
    {
        //dependency injected via method parameter
        public void CreateUser(string name,ILogger logger) 
        {
            //using dependency
            logger.Log($"user '{name}' created successfully"); ;
        }
    }
    //program demonstarting IOC+DI
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = new ConsoleLogger();
            //DI: inject dependency into userservice
            Userservice userservice = new Userservice();

            //using the service
            userservice.CreateUser("Thiru",logger);
            userservice.CreateUser("shiva", logger);
        }
    }
}
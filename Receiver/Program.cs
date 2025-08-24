using Google.Protobuf;
using NetMQ;
using NetMQ.Sockets;
using ProtobufLearning.Customer;

namespace Receiver
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            const string bindAddress = "tcp://127.0.0.1:5555";
            Console.WriteLine($"[Receiver] Binding on {bindAddress} (REP) ...");

            using var rep = new ResponseSocket();
            rep.Bind(bindAddress);

            //recv -> send -> recv -> send ...
            var reqBytes = rep.ReceiveFrameBytes();

            var customer = Customer.Parser.ParseFrom(reqBytes);
            Console.WriteLine("[Receiver] Received:");
            PrintCustomer(customer);

            customer.Phone = "+90 5xx xxx xx xx"; // oneof: Phone in mail out
            customer.AdditionalInfo += " alınır.";
           

            var respBytes = customer.ToByteArray();
            rep.SendFrame(respBytes);

            Console.WriteLine("[Receiver] Updated customer sent back.");
            Console.ReadLine();

        }

        static void PrintCustomer(Customer c)
        {
            Console.WriteLine("=== Customer ===");
            Console.WriteLine($"Id   : {c.Id}");
            Console.WriteLine($"Name : {c.Name}");
            Console.WriteLine($"Age  : {c.Age}");
            Console.Write("Contact: ");
            switch (c.ContactCase)
            {
                case Customer.ContactOneofCase.Email:
                    Console.WriteLine($"email={c.Email}");
                    break;
                case Customer.ContactOneofCase.Phone:
                    Console.WriteLine($"phone={c.Phone}");
                    break;
                default:
                    Console.WriteLine("(none)");
                    break;
            }
            Console.WriteLine($"AdditionalInfo: {c.AdditionalInfo}");
        }

    }
}

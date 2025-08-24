using Google.Protobuf;
using NetMQ;
using NetMQ.Sockets;
using ProtobufLearning.Customer;

namespace Sender
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string connectAddress = "tcp://127.0.0.1:5555";
            Console.WriteLine($"[Sender] Connecting to {connectAddress} (REQ) ...");

            using var req = new RequestSocket();
            req.Connect(connectAddress);

            var outgoing = new Customer
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Berkay",
                Age = 25,
                Email = "berkay@example.com",  // oneof: Email set
                AdditionalInfo = "Egemenlik verilmez,"

            };

            Console.WriteLine("[Sender] Sending:");
            PrintCustomer(outgoing);

            // Protobuf -> bytes
            var bytes = outgoing.ToByteArray();
            req.SendFrame(bytes);

            // Yanıtı al ve çöz
            var replyBytes = req.ReceiveFrameBytes();
            var incoming = Customer.Parser.ParseFrom(replyBytes);

            Console.WriteLine("\n[Sender] Received response:");
            PrintCustomer(incoming);

            Console.WriteLine("[Sender] Done. Press Enter to exit.");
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

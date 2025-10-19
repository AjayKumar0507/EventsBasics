// namespace EventsBasics
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Database db = new Database();
//             IdCardGenerator id = new IdCardGenerator();
//             EmailGenerator eg = new EmailGenerator();

//             UserProcessor.UserProcessorEvent += db.SaveToDb;
//             UserProcessor.UserProcessorEvent += id.GenerateIdCard;
//             UserProcessor.UserProcessorEvent += eg.SendEmailToUser;

//             Console.WriteLine("Commands Accepted:");
//             Console.WriteLine("1. new: Add new User");
//             Console.WriteLine("2. exit: Close the Application");

//             while (true)
//             {
//                 Console.WriteLine("\nEnter Command");
//                 string cmdInput = Console.ReadLine();

//                 if (cmdInput.Equals("exit"))
//                     break;
//                 else if (cmdInput.Equals("new"))
//                 {
//                     Console.Write("\nEnter User Name: ");
//                     var name = Console.ReadLine();
//                     Console.Write("\nEnter User Age: ");
//                     var age = int.Parse(Console.ReadLine());

//                     Console.WriteLine("\nEmail sending needed? (y/n)");
//                     var emailNeeded = Console.ReadLine();

//                     if (emailNeeded.Equals("n"))
//                         UserProcessor.UserProcessorEvent -= eg.SendEmailToUser;

//                     UserProcessor.ProcessUser(name, age);
//                 }
//                 else
//                 {
//                     Console.WriteLine("Invalid Command!!");
//                 }
//             }
//         }
//     }
// }



using System;

namespace EventsBasics
{
    class Program
    {
        static void Main(string[] args)
        {
            Counter c = new Counter(new Random().Next(10));
            c.ThresholdReached += c_ThresholdReached;

            Console.WriteLine("press 'a' key to increase total");
            while (Console.ReadKey(true).KeyChar == 'a')
            {
                Console.WriteLine("adding one");
                c.Add(1);
            }
        }

        static void c_ThresholdReached(object? sender, ThresholdReachedEventArgs e)
        {
            Console.WriteLine($"The threshold of {e.Threshold} was reached at {e.TimeReached}.");
            Environment.Exit(0);
        }
    }

    class Counter
    {
        private int threshold;
        private int total;

        public Counter(int passedThreshold)
        {
            threshold = passedThreshold;
        }

        public void Add(int x)
        {
            total += x;
            if (total >= threshold)
            {
                ThresholdReachedEventArgs args = new ThresholdReachedEventArgs();
                args.Threshold = threshold;
                args.TimeReached = DateTime.Now;
                OnThresholdReached(args);
            }
        }

        protected virtual void OnThresholdReached(ThresholdReachedEventArgs e)
        {
            ThresholdReached?.Invoke(this, e);
        }

        public event EventHandler<ThresholdReachedEventArgs> ThresholdReached;
    }

    public class ThresholdReachedEventArgs : EventArgs
    {
        public int Threshold { get; set; }
        public DateTime TimeReached { get; set; }
    }
}
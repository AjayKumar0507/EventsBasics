namespace EventsBasics
{
    public class UserProcessor
    {
        public static event EventHandler<UserArgs> UserProcessorEvent;

        public static void ProcessUser(string name, int age)
        {
            UserArgs args = new UserArgs();
            args.Age = age;
            args.Name = name;

            UserProcessorEvent?.Invoke(null, args);
        }
    }
}
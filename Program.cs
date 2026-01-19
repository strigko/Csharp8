using System.Text;

namespace CS8
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;



            Console.WriteLine("-=-=- IPLUGIN -=-=-");

            string text = "I suppose, pizza and banana are nothing compared to a chocolate bar";

            IPlugin[] plugins =
{
                new UpperCase(),
                new Censor(),
                new Reverse(),
                new RandomColor()
            };

            foreach (var p in plugins)
                text = p.Execute(text);

            Console.WriteLine(text);
            Console.ResetColor();

            //---------------------------2------------------------------
            Console.WriteLine("\n---|||--- ICOMMAND ---|||---");

            List<int> numbers = new List<int>();
            ICommand cmd = new AddCommand(numbers, 5);

            cmd.Run();
            Console.WriteLine("After Run(): " + numbers.Count);

            cmd.Undo();
            Console.WriteLine("After Undo(): " + numbers.Count);

            //---------------------------3------------------------------
            Console.WriteLine("\n---|||--- ICACHE ---|||---");

            ICache cache = new Cache();

            Console.WriteLine(Sum(3, 4, cache));
            Console.WriteLine(Sum(3, 4, cache));

            //---------------------------4------------------------------
            Console.WriteLine("\n---|||--- IJSON ---|||---");

            StudentJournal journal = new StudentJournal();
            Console.WriteLine(journal.ToJson());
        }



        //----------------------------------------------------------
        static int Sum(int a, int b, ICache cache)
        {
            string key = a + "+" + b;

            if (cache.Exist(key))
            {
                Console.WriteLine("From cache");
                return cache.Get(key);
            }

            int result = a + b;
            cache.Set(key, result);
            Console.WriteLine("Calculated");
            return result;
        }
    }
}


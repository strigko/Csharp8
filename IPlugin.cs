using System;
using System.Collections.Generic;
using System.Text;

namespace CS8
{
    public interface IPlugin
    {
        string Execute(string text);
    }

    public class UpperCase : IPlugin
    {
        public string Execute(string text) => text.ToUpper();
    }

    public class Censor : IPlugin
    {
        public string Execute(string text)
        {
            return text.Replace("pizza", "🤬").Replace("banana", "🤬").Replace("orange", "🤬");
        }
    }

    public class Reverse : IPlugin
    {
        public string Execute(string text)
        {
            char[] arr = text.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }
    }

    public class RandomColor : IPlugin
    {
        public string Execute(string text)
        {
            Console.ForegroundColor = (ConsoleColor)new Random().Next(1, 16);
            return text;
        }
    }
}

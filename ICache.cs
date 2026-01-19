using System;
using System.Collections.Generic;
using System.Text;

namespace CS8
{
    internal interface ICache
    {
        bool Exist(string key);
        int Get(string key);
        void Set(string key, int value);
    }

    public class Cache : ICache
    {
        private Dictionary<string, int> data = new();

        public bool Exist(string key) => data.ContainsKey(key);
        public int Get(string key) => data[key];
        public void Set(string key, int value) => data[key] = value;
    }


}

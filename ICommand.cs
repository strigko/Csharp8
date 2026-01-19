using System;
using System.Collections.Generic;
using System.Text;

namespace CS8
{
    internal interface ICommand
    {
        void Run();
        void Undo();
    }

    public class AddCommand : ICommand {
        private List<int> list;
        private int value;

        public AddCommand(List<int> list, int value)
        {
            this.list = list;
            this.value = value;
        }

        public void Run() => list.Add(value);

        public void Undo() => list.Remove(value);
    }
}

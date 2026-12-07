using System;
using System.Collections.Generic;
using System.Text;

namespace _44.Level31_FountainOfObjects_Challenge
{
    internal interface ICommand
    {
        void Execute(Player player, Board board);
    }
}
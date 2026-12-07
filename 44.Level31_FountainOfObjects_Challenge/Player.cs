using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace _44.Level31_FountainOfObjects_Challenge
{
    internal class Player
    {
        //Player position in the cavern grid
        public int Row { get; set; }
        public int Column { get; set; }

        public Player()
        {
            Row = 0;
            Column = 0;
        }

        public void PerformAction(ICommand command, Board board)
        {
            command.Execute(this, board);
        }
    }
}
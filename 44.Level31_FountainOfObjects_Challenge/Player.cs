using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace _44.Level31_FountainOfObjects_Challenge
{
    internal class Player
    {
        //Player position in the cavern grid
        public int positionX { get; set; }
        public int positionY { get; set; }

        public Player()
        {
            positionX = 0;
            positionY = 0;
        }

        public void Move(ICommand Command, Board board)
        {
            Command.Execute(this, board);
        }
    }
}
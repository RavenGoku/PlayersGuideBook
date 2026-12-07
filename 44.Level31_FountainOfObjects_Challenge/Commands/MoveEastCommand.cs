using System;
using System.Collections.Generic;
using System.Text;

namespace _44.Level31_FountainOfObjects_Challenge.Commands
{
    internal class MoveEastCommand : ICommand
    {
        public void Execute(Player player, Board board)
        {
            int destinationColumn = player.Column + 1;

            if (board.IsPositionValid(player.Row, destinationColumn))
            {
                player.Column++;
            }
        }
    }
}
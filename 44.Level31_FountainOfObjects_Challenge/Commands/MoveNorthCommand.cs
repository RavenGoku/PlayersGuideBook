using System;
using System.Collections.Generic;
using System.Text;

namespace _44.Level31_FountainOfObjects_Challenge.Commands
{
    internal class MoveNorthCommand : ICommand
    {
        public void Execute(Player player, Board board)
        {
            int destinationRow = player.Row - 1;

            if (board.IsPositionValid(destinationRow, player.Column))
            {
                player.Row--;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace _44.Level31_FountainOfObjects_Challenge
{
    /// <summary>
    /// The Board class represents the game board, which is a grid of rooms.
    /// </summary>
    internal class Board
    {
        private Room[,] Rooms { get; }

        // Constructor
        public Board()
        {
            Rooms = new Room[4, 4];
            for (int i = 0; i < Rooms.GetLength(0); i++) // for now
            {
                for (int j = 0; j < Rooms.GetLength(1); j++)
                {
                    if (i == 0 && j == 0)
                    {
                        Rooms[i, j] = new Room(Enums.RoomType.Entrance);
                        continue;
                    }

                    if (i == 0 && j == 2)
                    {
                        Rooms[i, j] = new Room(Enums.RoomType.Fountain);
                        continue;
                    }

                    Rooms[i, j] = new Room();
                }
            }
        }

        public int GetLenght(int dimension)
        {
            return Rooms.GetLength(dimension);
        }

        public bool IsPositionValid(int row, int column)
        {
            if (row >= Rooms.GetLength(0) || row < 0 ||
                column >= Rooms.GetLength(1) || column < 0)
                return false;

            return true;
        }
    }

    //TODO: Make a BoardSize enum to allow for different sized boards. This will be useful for future challenges.
    //enum BoardSize
    //{
    //    small,
    //    medium,
    //    large
    //};
}
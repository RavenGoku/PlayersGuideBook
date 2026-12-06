using _44.Level31_FountainOfObjects_Challenge.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace _44.Level31_FountainOfObjects_Challenge
{
    internal class Room
    {
        private RoomType Type { get; set; }

        //Parameterless Constructor 
        public Room()
        {
            Type = RoomType.Empty;
        }

        // Constructor
        public Room(RoomType _type)
        {
            Type = _type;
        }

        public void ChangeType(RoomType change)
        {
            Type = change;
        }
    }
}
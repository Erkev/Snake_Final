using Snake_Final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Snake_Final.Models
{
    public class Vector
    {
        public Coordinate Coordinate { get; set; }

        public Vector()
        {
            Coordinate = new Coordinate(0, 1);
        }

        public Vector(int x, int y)
        {
            Coordinate = new Coordinate((short)x, (short)y);
        }

        public void MoveUp()
        {
            if (Coordinate.Y != 1)
            {
                Coordinate = new Coordinate(0, -1);
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveDown()
        {
            if (Coordinate.Y != -1)
            {
                Coordinate = new Coordinate(0, 1);
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveLeft()
        {
            if (Coordinate.X != 1)
            {
                Coordinate = new Coordinate(-1, 0);
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public void MoveRigt()
        {
            if (Coordinate.X != -1)
            {
                Coordinate = new Coordinate(1, 0);
            }
            else
            {
                throw new Exception("Ошибка");
            }
        }

        public override string ToString()
        {
            return Coordinate.ToString();
        }
    }
}
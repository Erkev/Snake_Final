using Snake_Final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Snake_Final.Models
{
    public class Food
    {
        public Coordinate Position;
        private Random random = new Random();

        public Food()
        {
            Position = new Coordinate(10, 5);
        }

        public void Spawn(Field field, Snake snake)
        {
            Random random = new Random();
            bool placed = false;

            while (!placed)
            {
                int x = random.Next(1, field.wight - 1);
                int y = random.Next(1, field.hight - 1);

                bool onSnake = false;
                foreach (var segment in snake.Segments)
                {
                    if (segment.X == x && segment.Y == y)
                    {
                        onSnake = true;
                        break;
                    }
                }

                if (!onSnake)
                {
                    Position = new Coordinate((short)x, (short)y);
                    placed = true;
                }
            }
        }
    }
}
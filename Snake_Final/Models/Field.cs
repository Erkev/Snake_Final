using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Snake_Final.Models
{
    public class Field
    {
        public ushort wight;
        public ushort hight;
        public List<List<char>> field = new List<List<char>>();

        public Field(ushort wight = 20, ushort hight = 10)
        {
            this.wight = wight;
            this.hight = hight;
            Render();
        }

        public void Draw()
        {
            for (int i = 0; i < hight; i++)
            {
                for (int j = 0; j < wight; j++)
                {
                    Console.Write(field[i][j]);
                }
                Console.WriteLine();
            }
        }

        public void Render()
        {
            field.Clear();
            for (int i = 0; i < hight; i++)
            {
                field.Add(new List<char>());
                for (int j = 0; j < wight; j++)
                {
                    if (i == 0 || i == hight - 1)
                        field[i].Add('-');
                    else if (j == 0 || j == wight - 1)
                        field[i].Add('|');
                    else
                        field[i].Add(' ');
                }
            }
        }

        public void DrawSnakeAndFood(Snake snake, Food food)
        {
            Render();
            field[food.Position.Y][food.Position.X] = '$';
            for (int i = 0; i < snake.Segments.Count; i++)
            {
                var segment = snake.Segments[i];
                if (i == 0)
                    field[segment.Y][segment.X] = '@'; 
                else
                    field[segment.Y][segment.X] = 'o'; 
            }
        }
    }
}
using Snake_Final.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Snake_Final.Models
{
    public class Snake
    {
        public List<Coordinate> Segments { get; set; }
        public Vector Vector { get; set; }

        public Coordinate Head
        {
            get { return Segments[0]; }
        }

        public int Length
        {
            get { return Segments.Count; }
        }

        public Snake()
        {
            Segments = new List<Coordinate>();
            Segments.Add(new Coordinate(5, 5));
            Segments.Add(new Coordinate(4, 5));
            Segments.Add(new Coordinate(3, 5));
            Vector = new Vector(1, 0);
        }

        public void Move()
        {
            Coordinate dir = Vector.Coordinate; 

            Coordinate newHead = new Coordinate(
                (short)(Head.X + dir.X),
                (short)(Head.Y + dir.Y)
            );

            Segments.Insert(0, newHead);
            Segments.RemoveAt(Segments.Count - 1);
        }

        public void Grow()
        {
            Coordinate last = Segments[Segments.Count - 1];
            Segments.Add(new Coordinate(last.X, last.Y));
        }
    }
}
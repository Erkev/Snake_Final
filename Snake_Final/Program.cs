using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using Snake_Final.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        Field field = new Field(20, 10);
        Snake snake = new Snake();
        Food food = new Food();

        food.Spawn(field, snake);

        Console.WriteLine("1. Начало игры");
        Console.WriteLine("2. Управление: WASD | 1 - выход");
        Console.WriteLine("3. Нажми клавишу");
        Console.ReadKey();

        bool start = true;

        while (start)
        {
            field.DrawSnakeAndFood(snake, food);

            Console.Clear();
            field.Draw();
            Console.WriteLine($"Длина змейки: {snake.Segments.Count} | Очки: {snake.Segments.Count - 3}");

            char move = Console.ReadKey(true).KeyChar;

            Coordinate oldHead = new Coordinate(snake.Head.X, snake.Head.Y);

            switch (move)
            {
                case 'w':
                    snake.Vector.MoveUp();
                    snake.Move();
                    break;
                case 's':
                    snake.Vector.MoveDown();
                    snake.Move();
                    break;
                case 'a':
                    snake.Vector.MoveLeft();
                    snake.Move();
                    break;
                case 'd':
                    snake.Vector.MoveRigt();
                    snake.Move();
                    break;
                case '1':
                    start = false;
                    continue;
            }

            if (snake.Head.X <= 0 || snake.Head.X >= field.wight - 1 ||
                snake.Head.Y <= 0 || snake.Head.Y >= field.hight - 1)
            {
                Console.Clear();
                Console.WriteLine($"Поражение. Очки: {snake.Segments.Count - 3}");
                Console.ReadKey();
                break;
            }

            for (int i = 1; i < snake.Segments.Count; i++)
            {
                if (snake.Head.X == snake.Segments[i].X &&
                    snake.Head.Y == snake.Segments[i].Y)
                {
                    Console.Clear();
                    Console.WriteLine($"Поражение, врезался в себя. Очки: {snake.Segments.Count - 3}");
                    Console.ReadKey();
                    start = false;
                    break;
                }
            }

            if (!start) break;

            if (snake.Head.X == food.Position.X && snake.Head.Y == food.Position.Y)
            {
                snake.Grow();
                food.Spawn(field, snake);
            }
        }

        Console.WriteLine("Игра окончена");
    }
}
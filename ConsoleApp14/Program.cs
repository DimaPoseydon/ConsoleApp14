using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Vector2D v1 = new Vector2D(1, 2);
            Vector2D v2 = new Vector2D(2, 4);

            Console.WriteLine($"Вектор 1: {v1}");
            Console.WriteLine($"Вектор 2: {v2}");

            Console.WriteLine($"Длина вектора 1: {v1.Length()}");
            Console.WriteLine($"Длина вектора 2: {v2.Length()}");

            Vector2D normalizedV1 = v1.Normalize();
            Console.WriteLine($"Нормализованный вектор 1: {normalizedV1}");
            Console.WriteLine($"Длина нормализованного вектора: {normalizedV1.Length()}");

            double dotProduct = v1.Dot(v2);
            Console.WriteLine($"Скалярное произведение: {dotProduct}");
        }
    }
    public struct Vector2D
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }
        public double Length()
        {
            return Math.Sqrt(X * X + Y * Y);
        }
        public Vector2D Normalize()
        {
            double length = Length();

            if (length == 0)
            {
                Console.WriteLine("Невозможно нормализовать нулевой вектор");
            }

            return new Vector2D(X / length, Y / length);
        }
        public double Dot(Vector2D other)
        {
            return X * other.X + Y * other.Y;
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
        public static Vector2D Zero => new Vector2D(0, 0);
        public static Vector2D One => new Vector2D(1, 1);
        public static Vector2D UnitX => new Vector2D(1, 0);
        public static Vector2D UnitY => new Vector2D(0, 1);
    }
}

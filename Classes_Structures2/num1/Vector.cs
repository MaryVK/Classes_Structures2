using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_Structures2.num1
{
    public struct Vector
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public Vector(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public void Show()
        {
            Console.WriteLine($"({X}, {Y}, {Z})");
        }

        public Vector Multiply(int scalar)
        {
            return new Vector(X * scalar, Y * scalar, Z * scalar);
        }

        public Vector Sum(Vector other)
        {
            return new Vector(X + other.X, Y + other.Y, Z + other.Z);
        }

        public Vector Substruct(Vector other)
        {
            return new Vector(X - other.X, Y - other.Y, Z - other.Z);
        }
    }
}

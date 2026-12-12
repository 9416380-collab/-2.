using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_2
{
    
    public class Vector : IComparable<Vector>
    {
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vector(string name, double x, double y, double z)
        {
            Name = name;
            X = x;
            Y = y;
            Z = z;
        }


        public double GetLength()
        {
            return Math.Sqrt(X * X + Y * Y + Z * Z);
        }

     
        public int CompareTo(Vector other)
        {
            if (other == null) return 1;
            return GetLength().CompareTo(other.GetLength());
        }

        public override string ToString()
        {
            return $"{Name}({X}; {Y}; {Z}) | Довжина = {GetLength():F2}";
        }

  
        public override bool Equals(object obj)
        {
            if (obj is Vector other)
            {
                return Name == other.Name &&
                       Math.Abs(X - other.X) < 1e-6 &&
                       Math.Abs(Y - other.Y) < 1e-6 &&
                       Math.Abs(Z - other.Z) < 1e-6;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, X, Y, Z);
        }
    }

    public class VectorDescendingComparer : IComparer<Vector>
    {
        public int Compare(Vector v1, Vector v2)
        {
            if (v1 == null && v2 == null) return 0;
            if (v1 == null) return 1;
            if (v2 == null) return -1;

            return v2.GetLength().CompareTo(v1.GetLength());
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_5.First_Project
{
    internal class Point3D : ICloneable, IComparable<Point3D>
    {
        #region Properties
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        #endregion
        #region Constructor
        public Point3D() : this(0, 0, 0)
        {
            
        }

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        #endregion

        #region Override
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public override bool Equals(object? obj)
        {
            if (obj is Point3D p)
                return X == p.X && Y == p.Y && Z == p.Z;
            return false;
        }

        public override int GetHashCode()
        {
            return X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
        }
        #endregion

        #region Operator overloading ==
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if(ReferenceEquals(p1,null) &&  ReferenceEquals(p2,null)) 
                return true;
            if(ReferenceEquals(p1,null) || ReferenceEquals(p2,null))
                return false;

            return p1.Equals(p2);
        }
        #endregion

        #region Operator overloading !=
        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }
        #endregion

        #region ICloneable implementation
        public object Clone()
        {
           return new Point3D(this.X, this.Y, this.Z);
        }
        #endregion

        #region IComparable implementation
        public int CompareTo(Point3D? other)
        {
            if (this.X != other.X)
                return this.X.CompareTo(other.X);
            else
                return this.Y.CompareTo(other.Y);
        } 
        #endregion
    }
}

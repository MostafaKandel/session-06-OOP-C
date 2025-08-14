using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal class Point3D: IComparable<Point3D>,ICloneable
    {


        #region Properties
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        #endregion

        #region Constructors

        // Default constructor
        public Point3D()
        {
            X = 0;
            Y = 0;
            Z = 0;
        }

      public Point3D(double x, double y) : this(x, y, 0) 
        {
            
        }
        public Point3D(double x, double y, double z) { 
            X = x;
            Y = y;
            Z = z;
        
        }

        #endregion
        #region Methods
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }
        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;

            Point3D p = (Point3D)obj;
            return X == p.X && Y == p.Y && Z == p.Z;
        }

        public int CompareTo(Point3D? other)
        {
            int compareResult = X.CompareTo(other?.X);
            if(compareResult == 0)
                compareResult = Y.CompareTo(other?.Y);
            return compareResult;
            
        }

        public object Clone()
        {
            return new Point3D()
            {
                X = X,
                Y = Y,
                Z = Z
            };
        }

        public static bool operator == (Point3D left, Point3D right)
        {
            //if (left.GetHashCode() == right.GetHashCode()) return true;
            //if(left is null || right is null) return false;
            //return left.Equals(right);
            if(left is null)
            {
                if (right is null)
                {
                    return true ;
                }
                return false;
            }
            return left.Equals(right);
        }

        public static bool operator !=(Point3D left, Point3D right) {
                return !(left == right);
        }

        
        
        #endregion
   
    
    
    }
}

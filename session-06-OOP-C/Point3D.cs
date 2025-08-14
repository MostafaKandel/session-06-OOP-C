using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_06_OOP_C
{
    internal class Point3D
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
        #endregion
   
    
    
    }
}

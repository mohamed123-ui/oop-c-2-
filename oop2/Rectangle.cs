using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop2
{
    internal class Rectangle
    {
            public double Width;
            public double Height;

            public double Area
            {
                get { return Width * Height; }
        }
    }
}

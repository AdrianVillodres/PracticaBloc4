using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Core.Models
{

    public class Point2DRef
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Point2DRef(float x, float y)
        {
            X = x;
            Y = y;
        }

        public override string ToString() => $"X = {X}, Y = {Y}";

    }
}


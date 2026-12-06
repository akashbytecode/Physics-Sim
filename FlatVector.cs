using System;
using System.Collections.Generic;
using System.Text;

namespace FlatPhysics
{
    public readonly struct FlatVector
    {
        public readonly float x;
        public readonly float y;

        public FlatVector(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }
}

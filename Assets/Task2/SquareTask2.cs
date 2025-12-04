using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public class SquareTask2 : RectangleTask2
    {
        public SquareTask2(float side) : base(side, side)
        {
        }

        public override float CountPerimeter()
        {
            return 4 * SideA;
        }

        public override float CountArea()
        {
            return SideA * SideA;
        }
    }
}
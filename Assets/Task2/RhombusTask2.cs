using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public class RhombusTask2 : ParallelogramTask2
    {
        public RhombusTask2(float side, float angle) : base(side, side, angle)
        {
        }

        public override float CountPerimeter()
        {
            return 4 * SideA;
        }

    }
}
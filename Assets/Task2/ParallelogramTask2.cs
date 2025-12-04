using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public class ParallelogramTask2 : BaseTetragon
    {
        public ParallelogramTask2(float a, float b, float angle) : base(a, b, angle)
        {
            
        }

        public override float CountPerimeter()
        {
            return 2 * (SideA + SideB);
        }

        public override float CountArea()
        {
            return CalculateAreaByTwoSides();
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public class RectangleTask2 : ParallelogramTask2
    {
        public RectangleTask2(float width, float height) : base(width, height, 90f)
        {

        }
        public override float CountArea()
        {
            return SideA * SideB;
        }
    }
}
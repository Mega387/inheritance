using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{

    public class ConvexTetragonTask2 : ITetragon
    {
        private float sideA;
        private float sideB;
        private float sideC;
        private float sideD;
        private float angle;

        public float SideA => sideA;
        public float SideB => sideB;
        public float Angle => angle;

        public ConvexTetragonTask2(float a, float b, float c, float d, float angle)
        {
            sideA = a;
            sideB = b;
            sideC = c;
            sideD = d;
            this.angle = angle;
        }

        public float CountPerimeter()
        {
            return sideA + sideB + sideC + sideD;
        }

        public float CountArea()
        {
            float radians = angle * Mathf.Deg2Rad;
            float area1 = sideA * sideB * Mathf.Sin(radians) / 2;
            float area2 = sideC * sideD * Mathf.Sin(radians) / 2;
            return area1 + area2;
        }
    }
}
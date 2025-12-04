using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public abstract class BaseTetragon : ITetragon
    {
        public float SideA { get; protected set; }
        public float SideB { get; protected set; }
        public float Angle { get; protected set; }


        protected BaseTetragon(float a, float b, float angle)
        {
            SideA = a;
            SideB = b;
            Angle = angle;
        }

        public abstract float CountPerimeter();
        public abstract float CountArea();
        protected float CalculateAreaByTwoSides()
        {
            float radians = Angle * Mathf.Deg2Rad;
            return SideA * SideB * Mathf.Sin(radians);
        }
    }
}
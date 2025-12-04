using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rhombus : Parallelogram
{
    public Rhombus(float side, float angle) : base(side, side, angle)
    {
        //sideA = side , sideB = side
    }

    public override float CountPerimeter()
    {
        return 4 * sideA;
    }
    public override float CountArea()
    {
        float radians = angle * Mathf.Deg2Rad;
        return sideA * sideA * Mathf.Sin(radians);
    }
}
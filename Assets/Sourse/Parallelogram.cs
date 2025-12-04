using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallelogram : ConvexTetragon
{
    public Parallelogram(float a, float b, float angle) : base(a, b, a, b, angle)
    {

    }
    public override float CountPerimeter()
    {
        return 2 * (sideA + sideB);
    }

}
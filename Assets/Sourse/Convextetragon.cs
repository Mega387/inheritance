using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConvexTetragon : Tetragon
{
    protected float sideC;
    protected float sideD;

    public ConvexTetragon(float a, float b, float c, float d, float angle) : base(a, b, angle)
    {
        sideC = c;
        sideD = d;
    }
    public override float CountPerimeter()
    {
        return sideA + sideB + sideC + sideD;
    }
}
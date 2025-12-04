using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tetragon
{
    protected float sideA;
    protected float sideB;
    protected float angle;

    public Tetragon(float a, float b, float angle)
    {
        sideA = a;
        sideB = b;
        this.angle = angle;
    }
    public virtual float CountPerimeter()
    {
        return 2 * (sideA + sideB);
    }

    public virtual float CountArea()
    {
        float radians = angle * Mathf.Deg2Rad;
        return sideA * sideB * Mathf.Sin(radians);
    }

    public float GetSideA() => sideA;
    public float GetSideB() => sideB;
    public float GetAngle() => angle;
}
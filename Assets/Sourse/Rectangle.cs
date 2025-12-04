using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rectangle : Parallelogram
{
    public Rectangle(float width, float height) : base(width, height, 90f)
    {
        
    }
    public override float CountArea()
    {
        return sideA * sideB;
    }
}
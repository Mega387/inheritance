using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Square : Rectangle
{
    public Square(float side) : base(side, side)
    {
        //sideA = side , sideB = side
    }
    public override float CountPerimeter()
    {
        return 4 * sideA;
    }
    public override float CountArea()
    {
        return sideA * sideA;
    }
}
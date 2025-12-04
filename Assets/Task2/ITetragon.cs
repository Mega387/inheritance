using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Task2
{
    public interface ITetragon
    {
        float CountPerimeter();
        float CountArea();
        float SideA { get; }
        float SideB { get; }
        float Angle { get; }
    }
}
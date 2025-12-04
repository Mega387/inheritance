using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestTetragons : MonoBehaviour
{

    void Start()
    {
        //четырехугольник
        Tetragon tetra = new Tetragon(5, 4, 30);
        Debug.Log($"Tetragon (a=5, b=4, angle=30): Perimeter={tetra.CountPerimeter()}, Area={tetra.CountArea()}");

        //Выпуклый четырехугольник
        ConvexTetragon convex = new ConvexTetragon(5, 4, 6, 3, 30);
        Debug.Log($"ConvexTetragon (5,4,6,3,30): Perimeter={convex.CountPerimeter()}, Area={convex.CountArea()}");

        //Параллелограмм
        Parallelogram parall = new Parallelogram(5, 4, 30);
        Debug.Log($"Parallelogram (5,4,30): Perimeter={parall.CountPerimeter()}, Area={parall.CountArea()}");

        //ромб
        Rhombus rhombus = new Rhombus(5, 30);
        Debug.Log($"Rhombus (5,30): Perimeter={rhombus.CountPerimeter()}, Area={rhombus.CountArea()}");

        //прямоугольник
        Rectangle rect = new Rectangle(5, 4);
        Debug.Log($"Rectangle (5,4): Perimeter={rect.CountPerimeter()}, Area={rect.CountArea()}");

        //Квадрат
        Square square = new Square(5);
        Debug.Log($"Square (5): Perimeter={square.CountPerimeter()}, Area={square.CountArea()}");
    }
}
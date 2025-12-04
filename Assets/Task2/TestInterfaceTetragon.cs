using System.Collections;
using System.Collections.Generic;
using Task2;
using UnityEngine;

public class TestInterfaceTetragons : MonoBehaviour
{
    void Start()
    {

        //Параллелограмм
        ITetragon parall = new ParallelogramTask2(5, 4, 30);
        Debug.Log($"Parallelogram (5,4,30): Perimeter={parall.CountPerimeter()}, Area={parall.CountArea()}");

        //Прямоугольник
        ITetragon rect = new RectangleTask2(5, 4);
        Debug.Log($"Rectangle (5,4): Perimeter={rect.CountPerimeter()}, Area={rect.CountArea()}");
        //Квадрат
        ITetragon square = new SquareTask2(5);
        Debug.Log($"Square (5): Perimeter={square.CountPerimeter()}, Area={square.CountArea()}");

        //Ромб
        ITetragon rhombus = new RhombusTask2(5, 30);
        Debug.Log($"Rhombus (5,30): Perimeter={rhombus.CountPerimeter()}, Area={rhombus.CountArea()}");

        //выпуклый четырехугольник
        ITetragon convex = new ConvexTetragonTask2(5, 4, 6, 3, 30);
        Debug.Log($"ConvexTetragon (5,4,6,3,30): Perimeter={convex.CountPerimeter()}, Area={convex.CountArea()}");

        Debug.Log("Демонстрация полиаморфизма");
        ITetragon[] tetragons = new ITetragon[]
        {
            new ParallelogramTask2(3, 4, 45),
            new RectangleTask2(3, 4),
            new SquareTask2(3),
            new ConvexTetragonTask2(3, 4, 5, 6, 60)
        };

        foreach (var tetragon in tetragons)
        {
            Debug.Log($"Type: {tetragon.GetType().Name}, Perimeter: {tetragon.CountPerimeter()}, Area: {tetragon.CountArea()}");
        }
    }
}
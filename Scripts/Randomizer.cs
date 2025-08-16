using System;
using UnityEngine;

public class Randomizer : MonoBehaviour
{
    private static System.Random s_random = new System.Random();

    public static int GetRandomPositiveNumber(int positiveNumber1, int positiveNumber2)
    {
        positiveNumber1 = Math.Abs(positiveNumber1);
        positiveNumber2 = Math.Abs(positiveNumber2);

        int minNumber = Math.Min(positiveNumber1, positiveNumber2);
        int maxNumber = Math.Max(positiveNumber1, positiveNumber2);

        return s_random.Next(minNumber, maxNumber + 1);
    }

    public static float GetProbability()
    {
        return (float)s_random.NextDouble();
    }
}

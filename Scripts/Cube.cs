using UnityEngine;

public class Cube : MonoBehaviour
{
    private Material _material;

    private void Start()
    {
        _material = gameObject.GetComponent<Renderer>().material;

        SetRandomColor();
    }

    private void SetRandomColor()
    {
        Color randomColor = new Color();

        randomColor.r = Randomizer.GetProbability();
        randomColor.g = Randomizer.GetProbability();
        randomColor.b = Randomizer.GetProbability();

        _material.color = randomColor;
    }
}
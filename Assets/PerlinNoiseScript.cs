using System.CodeDom.Compiler;
using Unity.VisualScripting;
using UnityEngine;

public class PerlinNoiseScript : MonoBehaviour
{
    

    public int width = 256, height = 256;//Defining the resolution 
    public float scale = 20f;//Allows to scale

    public float offsetX = 100, offsetY = 100;//Allows to pan

    void Start()
    {
        //Randomizing the noise 

        offsetX = Random.Range(1f, 99999f);
        offsetY = Random.Range(1f, 99999f);
    }
    void Update()
    {
        // Creating a ref to the renderer 
        Renderer renderer = GetComponent<Renderer>();
        renderer.material.mainTexture = GenerateTexture();
    }

    Texture2D GenerateTexture()
    {
        Texture2D texture = new Texture2D(width, height);

        //Generate perlin noise map for the texture 

        //nested for loop used to run through all pixels using the width and height of the map
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Color pixelColor = CalculateColor(x, y);
                texture.SetPixel(x, y, pixelColor);
            }
        }
        texture.Apply();
        return texture;
    }

    //Creating a method to calculate the colour assigned to a pixel

    Color CalculateColor(int x, int y)
    {
        float xCoord = (float)x / width * scale + offsetX;
        float yCoord = (float) y / height * scale + offsetY;
        float sampleColor = Mathf.PerlinNoise(xCoord, yCoord);

        //Will return 1, 0 or a number in between giving white black and grayscale results
        return new Color(sampleColor, sampleColor, sampleColor); 
    }
}

//Ref video: https://www.youtube.com/watch?v=bG0uEXV6aHQ&ab_channel=Brackeys 
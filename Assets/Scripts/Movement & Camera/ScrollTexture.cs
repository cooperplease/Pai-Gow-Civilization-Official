using UnityEngine;

public class ScrollTexture : MonoBehaviour
{
    public Vector2 speed = new Vector2(0.01f, 0.005f);
    Material material;
    
    void Start() =>  material = GetComponent<Renderer>().material;
    void Update() => material.mainTextureOffset += speed * Time.deltaTime;
}

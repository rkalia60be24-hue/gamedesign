using UnityEngine;

public class CoinRotation : MonoBehaviour
{
    float Rotation = 0f;

    void Update()
    {
        transform.rotation = Quaternion.Euler(0, Rotation, 0);
        Rotation += 2f;
    }
}
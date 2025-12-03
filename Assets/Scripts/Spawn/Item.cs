using UnityEngine;

public class Item : MonoBehaviour
{
    public void ReceivePosition(Vector2 position)
    {
        transform.position = position;
    }
}
using UnityEngine;

public class BouncingBallViewMB : MonoBehaviour
{
    public void Move(Vector3 translation)
    {
        transform.position += translation;
    }
}

using UnityEngine;

public class PropellerSpin : MonoBehaviour
{
    public float spinSpeed = 2000f;
    public Vector3 spinAxis = Vector3.forward;   // Try changing this

    void Update()
    {
        transform.Rotate(spinAxis, spinSpeed * Time.deltaTime, Space.Self);
    }
}
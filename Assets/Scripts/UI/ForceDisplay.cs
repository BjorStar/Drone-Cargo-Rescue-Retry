using UnityEngine;
using UnityEngine.UI;

public class ForceDisplay : MonoBehaviour
{
    public ElasticRope rope;
    public Text forceText;

    void Update()
    {
        if (rope == null || forceText == null) return;

        float current = rope.GetCurrentMaxForce();
        float max = rope.maxForce;

        forceText.text = $"Max Force: {max:F0} N\nCurrent Force: {current:F2} N";

        // Optional color warning
        if (current > max * 0.8f)
            forceText.color = Color.red;
        else if (current > max * 0.6f)
            forceText.color = Color.yellow;
        else
            forceText.color = Color.white;
    }
}
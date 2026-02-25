using UnityEngine;
using UnityEngine.UI;
using System.Collections;



public class CameraShake : MonoBehaviour
{
    public IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        Vector3 originalPos = transform.localPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            // MOVEMENT MOINS FORT
            float x = Mathf.PerlinNoise(Time.time * 10f, 0f) - 0.5f;
            float y = Mathf.PerlinNoise(0f, Time.time * 10f) - 0.5f;

            transform.localPosition = originalPos + new Vector3(x, y, 0) * magnitude;

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }

    // a appeler depuis ton piège
    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }
}


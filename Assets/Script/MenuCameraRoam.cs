using System.Collections;
using UnityEngine;

public class MenuCameraRoam : MonoBehaviour
{
    [SerializeField] private Transform[] viewPoints;
    [SerializeField, Min(0.1f)] private float pauseDuration = 3f;

    private void OnEnable()
    {
        if (viewPoints == null || viewPoints.Length == 0) return;

        transform.SetPositionAndRotation(viewPoints[0].position, viewPoints[0].rotation);
        if (viewPoints.Length > 1) StartCoroutine(Roam());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator Roam()
    {
        int currentIndex = 0;

        while (true)
        {
            yield return new WaitForSecondsRealtime(pauseDuration);

            // Chọn ngẫu nhiên một điểm khác điểm hiện tại.
            int destinationIndex = Random.Range(0, viewPoints.Length - 1);
            if (destinationIndex >= currentIndex) destinationIndex++;

            Transform destination = viewPoints[destinationIndex];
            transform.SetPositionAndRotation(destination.position, destination.rotation);
            currentIndex = destinationIndex;
        }
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Chỉ điều khiển camera trong phần hướng dẫn; không thay đổi góc gameplay đã lưu.
public class IntroSequence : MonoBehaviour
{
    [Serializable]
    private class Shot
    {
        public Transform viewpoint;
        [TextArea(2, 4)] public string caption;
        [Min(0.1f)] public float duration = 3f;
    }

    [SerializeField] private GameObject captionPanel;
    [SerializeField] private Text captionText;
    [SerializeField] private GameObject skipButton;
    [SerializeField] private Shot[] shots;

    private bool isPlaying;
    private Coroutine sequenceCoroutine;
    private Action onFinished;

    private void Awake()
    {
        captionPanel.SetActive(false);
        skipButton.SetActive(false);
    }

    public void Play(Transform cameraTransform, Action onFinished)
    {
        if (isPlaying) return;
        isPlaying = true;
        this.onFinished = onFinished;
        sequenceCoroutine = StartCoroutine(ShowShots(cameraTransform));
    }

    public void Skip()
    {
        if (!isPlaying) return;

        if (sequenceCoroutine != null) StopCoroutine(sequenceCoroutine);
        Complete();
    }

    private IEnumerator ShowShots(Transform cameraTransform)
    {
        captionPanel.SetActive(true);
        skipButton.SetActive(true);
        foreach (Shot shot in shots)
        {
            if (shot.viewpoint != null)
            {
                cameraTransform.SetPositionAndRotation(
                    shot.viewpoint.position, shot.viewpoint.rotation);
            }

            captionText.text = shot.caption;
            yield return new WaitForSecondsRealtime(shot.duration);
        }

        Complete();
    }

    private void Complete()
    {
        if (!isPlaying) return;

        isPlaying = false;
        sequenceCoroutine = null;
        captionPanel.SetActive(false);
        skipButton.SetActive(false);

        Action callback = onFinished;
        onFinished = null;
        callback?.Invoke();
    }
}

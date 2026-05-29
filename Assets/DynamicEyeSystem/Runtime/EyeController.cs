using System.Collections;
using UnityEngine;

public class EyeController : MonoBehaviour
{
    private EyeConfig config;

    private Transform pupil;
    private Transform background;
    private Transform outline;

    private Vector3 pupilBasePosition;

    private Camera mainCamera;

    public void Initialize(EyeConfig cfg)
    {
        config = cfg;

        pupil = transform.Find("Pupil");
        background = transform.Find("Background");
        outline = transform.Find("Outline");

        if (pupil != null)
        {
            pupilBasePosition = pupil.localPosition;
        }

        mainCamera = Camera.main;

        if (config.enableBlinking)
        {
            StartCoroutine(BlinkRoutine());
        }
    }

    private void Update()
    {
        if (config == null || pupil == null)
            return;

        UpdatePupilTracking();
    }

    private void UpdatePupilTracking()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10f;

        Vector3 worldMouse =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector3 direction =
            (worldMouse - pupil.position).normalized;

        Vector3 offset =
            direction * config.followStrength;

        offset = Vector3.ClampMagnitude(
            offset,
            config.maxOffset);

        Vector3 targetPosition =
            pupilBasePosition + offset;

        pupil.localPosition = Vector3.Lerp(
            pupil.localPosition,
            targetPosition,
            Time.deltaTime * config.smoothSpeed);
    }

    private IEnumerator BlinkRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(
                config.blinkIntervalMin,
                config.blinkIntervalMax);

            yield return new WaitForSeconds(waitTime);

            yield return StartCoroutine(Blink());
        }
    }

    private IEnumerator Blink()
    {
        float timer = 0f;

        Vector3 originalScale = transform.localScale;

        while (timer < config.blinkDuration)
        {
            timer += Time.deltaTime;

            float t = timer / config.blinkDuration;

            float yScale =
                Mathf.Lerp(1f, 0.05f, t);

            transform.localScale =
                new Vector3(
                    originalScale.x,
                    yScale * originalScale.y,
                    originalScale.z);

            yield return null;
        }

        timer = 0f;

        while (timer < config.blinkDuration)
        {
            timer += Time.deltaTime;

            float t = timer / config.blinkDuration;

            float yScale =
                Mathf.Lerp(0.05f, 1f, t);

            transform.localScale =
                new Vector3(
                    originalScale.x,
                    yScale * originalScale.y,
                    originalScale.z);

            yield return null;
        }

        transform.localScale = originalScale;
    }
}
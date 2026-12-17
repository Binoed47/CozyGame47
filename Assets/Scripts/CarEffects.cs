using System.Collections;
using UnityEngine;

public class CarEffects : MonoBehaviour
{
    [SerializeField] private CarWash carWash;
    [SerializeField] private Animator carAnimator;
    [SerializeField] private SpriteRenderer[] sparkles;
    [SerializeField] private float effectDuration = 1.4f;

    private Coroutine effectRoutine;

    private void Awake()
    {
        SetSparklesVisible(false);
    }

    private void OnEnable()
    {
        carWash.OnWashCompleted += HandleWashCompleted;
    }

    private void OnDisable()
    {
        carWash.OnWashCompleted -= HandleWashCompleted;
    }

    private void HandleWashCompleted()
    {
        carAnimator.SetTrigger("Clean");

        if (effectRoutine != null)
            StopCoroutine(effectRoutine);

        effectRoutine = StartCoroutine(PlayCleanEffect());
    }

    private IEnumerator PlayCleanEffect()
    {
        SetSparklesVisible(true);

        float elapsed = 0f;
        while (elapsed < effectDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / effectDuration);

            for (int i = 0; i < sparkles.Length; i++)
            {
                float phase = Mathf.Clamp01(progress * 1.4f - i * 0.1f);
                float pulse = Mathf.Sin(phase * Mathf.PI);

                sparkles[i].transform.localScale = Vector3.one * (0.4f + pulse * 0.8f);

                Color color = sparkles[i].color;
                color.a = pulse;
                sparkles[i].color = color;
            }

            yield return null;
        }

        SetSparklesVisible(false);
        effectRoutine = null;
    }

    private void SetSparklesVisible(bool visible)
    {
        for (int i = 0; i < sparkles.Length; i++)
        {
            sparkles[i].enabled = visible;
            sparkles[i].transform.localScale = Vector3.one;

            Color color = sparkles[i].color;
            color.a = visible ? 1f : 0f;
            sparkles[i].color = color;
        }
    }
}

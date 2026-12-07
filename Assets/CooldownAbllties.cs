using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CooldownAbilities : MonoBehaviour
{
    [System.Serializable]
    private class AbilityConfig
    {
        public string title = "Способность";
        public Button button;
        public TMP_Text buttonLabel;
        public float cooldown = 3f;
        public Color targetColor = Color.white;
        public bool pulseScale;
        [HideInInspector] public bool isOnCooldown;
    }

    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float pulseMultiplier = 1.25f;
    [SerializeField] private float pulseDuration = 0.25f;

    [SerializeField]
    private AbilityConfig ability1 = new AbilityConfig
    {
        title = "Способность 1",
        cooldown = 2f,
        targetColor = Color.red,
        pulseScale = false
    };

    [SerializeField]
    private AbilityConfig ability2 = new AbilityConfig
    {
        title = "Способность 2",
        cooldown = 4f,
        targetColor = Color.green,
        pulseScale = false
    };

    [SerializeField]
    private AbilityConfig ability3 = new AbilityConfig
    {
        title = "Способность 3",
        cooldown = 7f,
        targetColor = Color.cyan,
        pulseScale = true
    };

    private Vector3 initialScale;

    private void Awake()
    {
        if (targetRenderer != null)
        {
            initialScale = targetRenderer.transform.localScale;
        }

        BindButton(ability1);
        BindButton(ability2);
        BindButton(ability3);
    }

    private void BindButton(AbilityConfig ability)
    {
        if (ability.buttonLabel != null)
        {
            ability.buttonLabel.text = ability.title;
        }

        if (ability.button != null)
        {
            ability.button.onClick.AddListener(() => TryActivate(ability));
        }
    }

    private void TryActivate(AbilityConfig ability)
    {
        if (ability.isOnCooldown)
        {
            return;
        }

        ApplyAbilityEffect(ability);
        StartCoroutine(CooldownRoutine(ability));
    }

    private void ApplyAbilityEffect(AbilityConfig ability)
    {
        if (targetRenderer != null)
        {
            targetRenderer.material.color = ability.targetColor;

            if (ability.pulseScale)
            {
                StartCoroutine(PulseScaleRoutine(targetRenderer.transform));
            }
        }
    }

    private IEnumerator PulseScaleRoutine(Transform target)
    {
        target.localScale = initialScale * pulseMultiplier;
        yield return new WaitForSeconds(pulseDuration);
        target.localScale = initialScale;
    }

    private IEnumerator CooldownRoutine(AbilityConfig ability)
    {
        ability.isOnCooldown = true;

        if (ability.button != null)
        {
            ability.button.interactable = false;
        }

        float remaining = ability.cooldown;

        while (remaining > 0f)
        {
            if (ability.buttonLabel != null)
            {
                ability.buttonLabel.text = $"{remaining:0.0} с";
            }

            yield return null;
            remaining -= Time.deltaTime;
        }

        if (ability.buttonLabel != null)
        {
            ability.buttonLabel.text = ability.title;
        }

        if (ability.button != null)
        {
            ability.button.interactable = true;
        }

        ability.isOnCooldown = false;
    }
}
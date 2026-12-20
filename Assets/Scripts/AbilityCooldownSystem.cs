using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldownSystem : MonoBehaviour
{
    [Serializable]
    public class AbilitySlot
    {
        public string abilityName = "Ability";
        public float cooldownDuration = 3f;

        [Header("UI")]
        public Button button;
        public Image cooldownFill;
        public TMP_Text timerText;

        [Header("Effect")]
        public Color targetColor = Color.cyan;
        public Vector3 scaleMultiplier = Vector3.one;

        [NonSerialized] public Coroutine cooldownRoutine;
        public bool IsOnCooldown => cooldownRoutine != null;
    }

    [Header("Target Object")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Transform targetTransform;

    [Header("Abilities (3 slots)")]
    [SerializeField] private List<AbilitySlot> abilities = new List<AbilitySlot>();

    private Vector3 baseScale;
    private MaterialPropertyBlock propBlock;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private void Awake()
    {
        baseScale = targetTransform.localScale;

        propBlock = new MaterialPropertyBlock();

        for (int i = 0; i < abilities.Count; i++)
        {
            int index = i;
            AbilitySlot slot = abilities[i];

            slot.button.onClick.AddListener(() => TryActivateAbility(index));

            SetSlotReadyUI(slot);
        }
    }

    public void TryActivateAbility(int index)
    {
        if (index < 0 || index >= abilities.Count) return;

        AbilitySlot slot = abilities[index];
        if (slot.IsOnCooldown) return;

        ApplyAbilityEffect(slot);

        if (slot.cooldownDuration > 0f)
            slot.cooldownRoutine = StartCoroutine(CooldownRoutine(slot));
    }

    private IEnumerator CooldownRoutine(AbilitySlot slot)
    {
        float remaining = slot.cooldownDuration;

        slot.button.interactable = false;

        while (remaining > 0f)
        {
            UpdateCooldownUI(slot, remaining);
            yield return null;
            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        }

        slot.cooldownRoutine = null;
        SetSlotReadyUI(slot);
    }

    private void ApplyAbilityEffect(AbilitySlot slot)
    {
        targetRenderer.GetPropertyBlock(propBlock);
        if (targetRenderer.sharedMaterial != null && targetRenderer.sharedMaterial.HasProperty(BaseColorId))
            propBlock.SetColor(BaseColorId, slot.targetColor);
        else
            propBlock.SetColor(ColorId, slot.targetColor);
        targetRenderer.SetPropertyBlock(propBlock);
        

        targetTransform.localScale = Vector3.Scale(baseScale, slot.scaleMultiplier);
    }

    private void UpdateCooldownUI(AbilitySlot slot, float remaining)
    {
        slot.cooldownFill.fillAmount = remaining / slot.cooldownDuration;

        slot.timerText.text = $"{remaining:0.0}s";
    }

    private void SetSlotReadyUI(AbilitySlot slot)
    {
        slot.button.interactable = true;

        slot.cooldownFill.fillAmount = 0f;

        slot.timerText.text = string.Empty;
    }

    private void OnDisable()
    {
        for (int i = 0; i < abilities.Count; i++)
        {
            AbilitySlot slot = abilities[i];
            if (slot.cooldownRoutine != null)
            {
                StopCoroutine(slot.cooldownRoutine);
                slot.cooldownRoutine = null;
                SetSlotReadyUI(slot);
            }
        }
    }
}

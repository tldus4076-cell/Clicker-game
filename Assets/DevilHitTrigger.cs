using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
public class DevilHitTrigger : MonoBehaviour
{
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string hitTriggerName = "hit Trigger";
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private int initialPoolSize = 5;
    [SerializeField] private float popupRiseDistance = 1.2f;
    [SerializeField] private float popupDuration = 0.6f;
    [SerializeField] private Color popupColor = Color.white;

    private BoxCollider2D boxCollider2D;
    private int hitTriggerHash;
    private bool hasHitTrigger;
    private Camera mainCamera;
    private readonly List<DamagePopup> popupPool = new List<DamagePopup>();

    private void Awake()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();
        mainCamera = Camera.main;

        if (targetAnimator == null)
        {
            targetAnimator = GetComponent<Animator>();
        }

        if (targetAnimator != null)
        {
            hitTriggerHash = Animator.StringToHash(hitTriggerName);
            hasHitTrigger = HasTriggerParameter(hitTriggerName);

            if (!hasHitTrigger)
            {
                Debug.LogWarning($"{targetAnimator.name} Animator does not have a trigger named '{hitTriggerName}'.", this);
            }
        }

        BuildPool();
    }

    private void Update()
    {
        if (Mouse.current == null || boxCollider2D == null)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;

            if (mainCamera == null)
            {
                return;
            }
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector3 clickWorldPosition = GetMouseWorldPosition();

        if (!boxCollider2D.OverlapPoint(clickWorldPosition))
        {
            return;
        }

        Debug.Log($"Clicked {name} at {clickWorldPosition}.", this);
        PlayHit(clickWorldPosition);
    }

    public void PlayHit(Vector3 clickWorldPosition)
    {
        int damage = damageAmount;

        if (UserData.Instance != null)
        {
            damage = UserData.Instance.AttackPower;
        }

        ShowDamagePopup(clickWorldPosition, damage);

        Devil devil = GetComponent<Devil>();
        if (devil != null)
        {
            devil.TakeDamage(damage, clickWorldPosition);
        }

        if (targetAnimator != null && hasHitTrigger)
        {
            Debug.Log($"Trigger '{hitTriggerName}' fired on {targetAnimator.name}.", this);
            targetAnimator.SetTrigger(hitTriggerHash);
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPosition = Mouse.current.position.ReadValue();
        float distanceToObject = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        screenPosition.z = distanceToObject;
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition);
        worldPosition.z = transform.position.z;
        return worldPosition;
    }

    private void BuildPool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            popupPool.Add(CreatePopup());
        }
    }

    private void ShowDamagePopup(Vector3 clickWorldPosition, int damage)
    {
        DamagePopup popup = GetAvailablePopup();
        popup.Show(clickWorldPosition, damage, popupRiseDistance, popupDuration, popupColor);
    }

    private DamagePopup GetAvailablePopup()
    {
        foreach (DamagePopup popup in popupPool)
        {
            if (!popup.gameObject.activeSelf)
            {
                return popup;
            }
        }

        DamagePopup newPopup = CreatePopup();
        popupPool.Add(newPopup);
        return newPopup;
    }

    private DamagePopup CreatePopup()
    {
        GameObject popupObject = new GameObject("DamagePopup");
        popupObject.transform.SetParent(transform, false);
        DamagePopup popup = popupObject.AddComponent<DamagePopup>();
        popup.Initialize();
        popupObject.SetActive(false);
        return popup;
    }

    private bool HasTriggerParameter(string parameterName)
    {
        foreach (AnimatorControllerParameter parameter in targetAnimator.parameters)
        {
            if (parameter.type == AnimatorControllerParameterType.Trigger && parameter.name == parameterName)
            {
                return true;
            }
        }

        return false;
    }
}

public class DamagePopup : MonoBehaviour
{
    private TextMesh textMesh;
    private float duration;
    private float elapsed;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private Color startColor;

    public void Initialize()
    {
        textMesh = gameObject.AddComponent<TextMesh>();
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.fontSize = 64;
        textMesh.characterSize = 0.08f;

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sortingOrder = 100;
    }

    public void Show(Vector3 worldPosition, int damageAmount, float popupRiseDistance, float popupDuration, Color popupColor)
    {
        startPosition = worldPosition;
        endPosition = worldPosition + Vector3.up * popupRiseDistance;
        duration = Mathf.Max(0.01f, popupDuration);
        elapsed = 0f;
        startColor = popupColor;

        transform.position = worldPosition;
        textMesh.text = damageAmount.ToString();
        textMesh.color = popupColor;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / duration);

        transform.position = Vector3.Lerp(startPosition, endPosition, progress);

        Color color = startColor;
        color.a = 1f - progress;
        textMesh.color = color;

        if (progress >= 1f)
        {
            gameObject.SetActive(false);
        }
    }
}
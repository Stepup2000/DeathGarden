
using UnityEngine;
using System.Collections.Generic;
using System;

public class HealthController : MonoBehaviour
{
    public static HealthController Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private int heartCount = 3;

    [Header("Heart Prefab")]
    [SerializeField] private Heart heartPrefab;
    [SerializeField] private RectTransform heartContainer;
    [SerializeField] private Vector2 heartSpacing = new Vector2(60f, 0f);

    private Heart[] hearts;

    public int MaxHealth => heartCount * 4;
    public int CurrentHealth { get; private set; }
    public event Action OnDamaged;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CreateHearts();

        CurrentHealth = MaxHealth;
        UpdateHearts();
    }

    private void CreateHearts()
    {
        List<Heart> existingHearts = new List<Heart>();

        // Find existing hearts in the container
        foreach (Transform child in heartContainer)
        {
            Heart heart = child.GetComponent<Heart>();

            if (heart != null)
                existingHearts.Add(heart);
        }

        hearts = new Heart[heartCount];

        for (int i = 0; i < heartCount; i++)
        {
            if (i < existingHearts.Count)
            {
                // Reuse existing heart
                hearts[i] = existingHearts[i];
            }
            else
            {
                // Create missing heart
                hearts[i] = Instantiate(heartPrefab, heartContainer);
            }

            // Position heart
            RectTransform rect = hearts[i].GetComponent<RectTransform>();

            rect.anchoredPosition = new Vector2(
                i * heartSpacing.x,
                i * heartSpacing.y
            );

            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;

            hearts[i].SetHealth(4);
        }

        // Remove extra hearts if there are too many
        for (int i = heartCount; i < existingHearts.Count; i++)
        {
            Destroy(existingHearts[i].gameObject);
        }
    }

    public void TakeDamage(int amount = 1)
    {
        CurrentHealth = Mathf.Clamp(
            CurrentHealth - amount, 0, MaxHealth
        );

        UpdateHearts();
        OnDamaged?.Invoke();
    }

    public void Heal(int amount = 1)
    {
        CurrentHealth = Mathf.Clamp(
            CurrentHealth + amount, 0, MaxHealth
        );

        UpdateHearts();
    }

    private void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            int heartHealth = Mathf.Clamp(
                CurrentHealth - (i * 4), 0, 4
            );

            hearts[i].SetHealth(heartHealth);
        }
    }
}

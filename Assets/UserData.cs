using UnityEngine;

public class UserData : MonoBehaviour
{
    private static UserData instance;
    public static UserData Instance => instance;

    [SerializeField] private int attackPower = 1;
    [SerializeField] private int currentGold = 0;

    public int AttackPower
    {
        get => attackPower;
        set => attackPower = Mathf.Max(1, value);
    }

    public int CurrentGold => currentGold;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddGold(int amount)
    {
        currentGold += Mathf.Max(0, amount);
        Debug.Log($"Gold added: {amount}. Total: {currentGold}", this);
    }

    public void SpendGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            Debug.Log($"Gold spent: {amount}. Remaining: {currentGold}", this);
        }
        else
        {
            Debug.LogWarning($"Not enough gold. Need: {amount}, Have: {currentGold}", this);
        }
    }
}
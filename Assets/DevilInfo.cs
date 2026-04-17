using UnityEngine;

[CreateAssetMenu(fileName = "NewDevilInfo", menuName = "Game/Devil Info")]
public class DevilInfo : ScriptableObject
{
    [SerializeField] private string devilName;
    [SerializeField] private int maxHealth;
    [SerializeField] private int goldReward;
    [SerializeField] private Sprite devilImage;
    [SerializeField] private string imagePath;

    public string Name => devilName;
    public int MaxHealth => maxHealth;
    public int GoldReward => goldReward;
    public Sprite Image => devilImage;
    public string ImagePath => imagePath;
}
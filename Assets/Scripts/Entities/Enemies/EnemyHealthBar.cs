using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthImage;
    [SerializeField] private Sprite[] healthReprecentation;

    public void SetHealth(int currentHp, int maxHp)
    {
        if (healthImage == null)
            return;

        healthImage.sprite = healthReprecentation[((healthReprecentation.Length - 1) * currentHp) / maxHp];
    }
}
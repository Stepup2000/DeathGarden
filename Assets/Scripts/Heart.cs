
using UnityEngine;
using UnityEngine.UI;

public class Heart : MonoBehaviour
{
    [Header("Heart States")]
    [SerializeField] private Sprite empty;
    [SerializeField] private Sprite quarter;
    [SerializeField] private Sprite half;
    [SerializeField] private Sprite threeQuarter;
    [SerializeField] private Sprite full;

    [SerializeField] private Image targetImage;

    public void SetHealth(int health)
    {
        health = Mathf.Clamp(health, 0, 4);

        switch (health)
        {
            case 0:
                targetImage.sprite = empty;
                break;

            case 1:
                targetImage.sprite = quarter;
                break;

            case 2:
                targetImage.sprite = half;
                break;

            case 3:
                targetImage.sprite = threeQuarter;
                break;

            case 4:
                targetImage.sprite = full;
                break;
        }
    }
}

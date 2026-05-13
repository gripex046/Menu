using UnityEngine;

public class Slots : MonoBehaviour
{
    [SerializeField] private Transform shieldSlot;
    [SerializeField] private GameObject shieldPrefab;
    void Start()
    {
        if (PlayerPrefs.GetInt("Shield", 0) == 1)
        {
            Instantiate(shieldPrefab, shieldSlot, false);
        }
    }
}

using UnityEngine;

public class Slots1 : MonoBehaviour
{
    [SerializeField] private Transform swordSlot;
    [SerializeField] private GameObject swordPrefab;
    void Start()
    {
        if (PlayerPrefs.GetInt("Sword", 0) == 1)
        {
            Instantiate(swordPrefab, swordSlot, false);
        }
    }
}

using UnityEngine;

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private Transform rightHandSlot;
    [SerializeField] private Transform leftHandSlot;
    [SerializeField] private Transform backSlot;

    private void Start()
    {
        LoadEquippedItems();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ItemsTag"))
        {
            EquipItem(other.gameObject);
        }
    }

    private void EquipItem(GameObject item)
    {
        Transform slot = null;
        string key = "";

        if (item.name.Contains("Sword") || item.name.Contains("Short_S") || item.name.Contains("Long_S") || item.name.Contains("Spear"))
        {
            slot = rightHandSlot;
            key = "Sword";
        }
        else if (item.name.Contains("Shield"))
        {
            slot = leftHandSlot;
            key = "Shield";
        }
        else if (item.name.Contains("Bow"))
        {
            slot = backSlot;
            key = "Bow";
        }
        else if (item.name.Contains("Arrow"))
        {
            slot = backSlot;
            key = "Arrow";
        }

        if (slot != null)
        {
            GameObject equipped = Instantiate(item, slot);
            equipped.transform.localPosition = Vector3.zero;
            equipped.transform.localRotation = Quaternion.identity;

            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
        }

        Destroy(item);
    }

    private void LoadEquippedItems()
    {
        if (PlayerPrefs.GetInt("Sword", 0) == 1) EquipPrefab("Sword", rightHandSlot);
        if (PlayerPrefs.GetInt("Shield", 0) == 1) EquipPrefab("Shield", leftHandSlot);
        if (PlayerPrefs.GetInt("Bow", 0) == 1) EquipPrefab("Bow", backSlot);
        if (PlayerPrefs.GetInt("Arrow", 0) == 1) EquipPrefab("Arrow", backSlot);
        if (PlayerPrefs.GetInt("Spear", 0) == 1) EquipPrefab("Spear", rightHandSlot);
    }

    private void EquipPrefab(string prefabName, Transform slot)
    {
        GameObject prefab = Resources.Load<GameObject>("3D Pixel Item Pack/1.Prefabs/Color_Pack_01/" + prefabName);
        if (prefab == null)
            prefab = Resources.Load<GameObject>("3D Pixel Item Pack/1.Prefabs/Color_Pack_02/" + prefabName);
        if (prefab == null)
            prefab = Resources.Load<GameObject>("3D Pixel Item Pack/1.Prefabs/Color_Pack_03/" + prefabName);

        if (prefab != null)
        {
            GameObject equipped = Instantiate(prefab, slot);
            equipped.transform.localPosition = Vector3.zero;
            equipped.transform.localRotation = Quaternion.identity;
        }
    }
}

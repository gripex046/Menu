using UnityEngine;

public class ItemShop : MonoBehaviour
{
    [Header("Настройки предмета")]
    [SerializeField] private string itemName; 
    [SerializeField] private int price;         

    [Header("Система монет")]
    [SerializeField] private Coins coinsSystem;

    public void BuyItem()
    {
        if (coinsSystem == null)
        {
            Debug.LogError("CoinsSystem не назначен в Inspector!");
            return;
        }

        if (string.IsNullOrEmpty(itemName))
        {
            Debug.LogError("ItemName пустой! Укажи название предмета.");
            return;
        }

        if (coinsSystem.SpendCoins(price))
        {
            PlayerPrefs.SetInt(itemName, 1);
            PlayerPrefs.Save();
            Debug.Log($"{itemName} куплен за {price} монет!");
        }
        else
        {
            Debug.Log($"Недостаточно монет для покупки {itemName}. Нужно {price}.");
        }
    }
}

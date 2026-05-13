using UnityEngine;
using UnityEngine.UI;

public class Coins : MonoBehaviour
{
    [SerializeField] private Text _coinsText;
    private int _coins;

    private void Awake()
    {
        _coins = PlayerPrefs.GetInt("Coins", 0);
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CoinsTag"))
        {
            AddCoins(1);
            Destroy(other.gameObject);
        }
    }

    public void AddCoins(int amount)
    {
        _coins += amount;
        SaveCoins();
    }

    public bool SpendCoins(int amount)
    {
        if (_coins >= amount)
        {
            _coins -= amount;
            SaveCoins();
            return true;
        }
        return false;
    }

    private void SaveCoins()
    {
        PlayerPrefs.SetInt("Coins", _coins);
        PlayerPrefs.Save();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_coinsText != null)
            _coinsText.text = _coins.ToString();
    }
}

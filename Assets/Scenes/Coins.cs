using UnityEngine;
using UnityEngine.UI;

public class Coins : MonoBehaviour
{
    [SerializeField] private int _coins;
    [SerializeField] private Text _coinsText;

    private void Start()
    {
        _coins = PlayerPrefs.GetInt("Coins", 0);
        _coinsText.text = _coins.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CoinsTag"))
        {
            _coins++;
            _coinsText.text = _coins.ToString();

            PlayerPrefs.SetInt("Coins", _coins);
            PlayerPrefs.Save();

            Destroy(other.gameObject);
        }
    }
}

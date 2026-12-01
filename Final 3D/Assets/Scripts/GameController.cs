using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    // Add member variables to store references to all of the UI text.
    [SerializeField] TMP_Text _timeRemainingUI;
    [SerializeField] TMP_Text _commonItemUI;
    [SerializeField] TMP_Text _uncommonItemUI;
    [SerializeField] TMP_Text _rareItemUI;
    [SerializeField] TMP_Text _finalScoreUI;
    [SerializeField] TMP_Text _finalCommonUI;
    [SerializeField] TMP_Text _finalUncommonUI;
    [SerializeField] TMP_Text _finalRareUI;



    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;

    private float _timeRemaining;
    private bool _runGame;

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;

            // Update the game timer text.

            if (_timeRemaining <= 0)
            {
                EndGame();
            }
            else
                _timeRemainingUI.text = ((int)_timeRemaining).ToString();
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        _timeRemainingUI.gameObject.SetActive(true);

        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;

        // Update the game timer text.
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);

        _timeRemainingUI.gameObject.SetActive(false);

        // Update the final score text in the game over UI.
        _finalCommonUI.text = _commonPoints + " common";
        _finalUncommonUI.text = _uncommonPoints + " uncommon";
        _finalRareUI.text = _rarePoints + " rare";
        _finalScoreUI.text = "Final Score: " + (_commonPoints * 1 + _uncommonPoints * 2 + _rarePoints * 3);
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem(Rarity itemRarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (itemRarity)
        {
            case Rarity.Common:
                _commonPoints++;
                break;
            case Rarity.Uncommon:
                _uncommonPoints++;
                break;
            case Rarity.Rare:
                _rarePoints++;
                break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem(Rarity itemRarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (itemRarity)
        {
            case Rarity.Common:
                _commonPoints--;
                break;
            case Rarity.Uncommon:
                _uncommonPoints--;
                break;
            case Rarity.Rare:
                _rarePoints--;
                break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
        _commonItemUI.text = "Common: " + _commonPoints;
        _uncommonItemUI.text = "Uncommon: " + _uncommonPoints;
        _rareItemUI.text = "Rare: " + _rarePoints;
    }
}
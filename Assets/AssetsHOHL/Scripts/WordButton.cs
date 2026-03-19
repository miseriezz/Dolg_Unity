using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WordButton : MonoBehaviour
{
    [Header("Components")]
    public Button button;
    public TextMeshProUGUI textComponent;
    public Image backgroundImage;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;
    public Color correctColor = Color.green;
    public Color incorrectColor = Color.red;

    private string _wordText;
    private bool _isLeftWord;
    private WordMatchingGame _gameController;

    public string wordText => _wordText;
    public bool isLeftWord => _isLeftWord;

    void Awake()
    {
        button = GetComponent<Button>();
        textComponent = GetComponentInChildren<TextMeshProUGUI>();
        backgroundImage = GetComponent<Image>();

        button.onClick.AddListener(OnClick);
    }

    public void Initialize(string word, bool isLeft, WordMatchingGame controller)
    {
        _wordText = word;
        _isLeftWord = isLeft;
        _gameController = controller;
        textComponent.text = word;
        ResetSelection();
    }

    public void OnClick()
    {
        Debug.Log($" нопка {_wordText} нажата, вызываем контроллер");
        _gameController.OnWordSelected(this);
    }

    public void Select()
    {
        backgroundImage.color = selectedColor;
    }

    public void ResetSelection()
    {
        backgroundImage.color = normalColor;
    }

    public void MarkCorrect()
    {
        backgroundImage.color = correctColor;
    }

    public void MarkIncorrect()
    {
        backgroundImage.color = incorrectColor;
    }

    public void SetInteractable(bool interactable)
    {
        button.interactable = interactable;
    }
}
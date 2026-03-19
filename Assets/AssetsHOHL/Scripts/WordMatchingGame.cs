using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

[System.Serializable]
public class LevelResult
{
    public string levelName;
    public WordMatchingGame.DifficultySettings difficulty;
    public bool isSuccess;
    public int score;
    public int correctMatches;
    public int totalMatches;
    public float timeLeft;
    public float timeUsed;
    public System.DateTime completionTime;
}

public class WordMatchingGame : MonoBehaviour
{
    [System.Serializable]
    public class WordPair
    {
        public string leftWord;
        public string rightWord;
    }

    [System.Serializable]
    public class DifficultySettings
    {
        public string name;
        public float timeLimit = 40f;
        public int wordCount = 5;
        public Color color;
    }

    [Header("Настройки игры")]
    public List<WordPair> allWordPairs = new List<WordPair>();
    public GameObject leftWordPrefab;
    public GameObject rightWordPrefab;

    [Header("Уровни сложности")]
    public DifficultySettings easySettings = new DifficultySettings
    {
        name = "Легкий",
        timeLimit = 40f,
        wordCount = 5,
        color = Color.green
    };

    public DifficultySettings mediumSettings = new DifficultySettings
    {
        name = "Средний",
        timeLimit = 30f,
        wordCount = 8,
        color = Color.yellow
    };

    public DifficultySettings hardSettings = new DifficultySettings
    {
        name = "Сложный",
        timeLimit = 20f,
        wordCount = 12,
        color = Color.red
    };

    [Header("Настройки бонусов")]
    public float timeBonusPerCorrect = 2f; // Бонусное время за правильное сопоставление

    [Header("UI элементы - Основные")]
    public Transform leftColumn;
    public Transform rightColumn;
    public Button restartButton;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    [Header("UI элементы - Верхняя панель")]
    public GameObject topPanel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI difficultyText;
    public TextMeshProUGUI wordsCounterText;
    public TextMeshProUGUI levelTimeText;
    public TextMeshProUGUI timeBonusText; // Текст для показа бонусного времени

    [Header("UI элементы - Выбор уровня")]
    public GameObject levelSelectionPanel;
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public TextMeshProUGUI selectionTitle;

    // UI элементы для отображения времени на панели выбора уровня
    public TextMeshProUGUI easyTimeText;
    public TextMeshProUGUI mediumTimeText;
    public TextMeshProUGUI hardTimeText;

    // Приватные переменные
    private List<WordButton> leftWordButtons = new List<WordButton>();
    private List<WordButton> rightWordButtons = new List<WordButton>();
    private WordButton selectedLeftWord = null;
    private int correctMatches = 0;
    private int totalMatches;
    private int score = 0;
    private float currentTime;
    private bool gameActive = false;
    private DifficultySettings currentDifficulty;

    // ПЕРЕМЕННЫЕ ДЛЯ ХРАНЕНИЯ РЕЗУЛЬТАТОВ
    private LevelResult currentLevelResult; // Результат текущего уровня
    private List<LevelResult> allLevelResults = new List<LevelResult>(); // Все результаты

    void Start()
    {
        Debug.Log("=== START GAME ===");

        // Проверяем основные компоненты
        CheckEssentialComponents();

        // Сначала скрываем ВСЕ игровые элементы
        HideAllGameElements();

        // Настраиваем кнопки выбора уровня
        easyButton.onClick.AddListener(() => StartGameWithDifficulty(easySettings));
        mediumButton.onClick.AddListener(() => StartGameWithDifficulty(mediumSettings));
        hardButton.onClick.AddListener(() => StartGameWithDifficulty(hardSettings));

        // Настраиваем кнопку рестарта
        restartButton.onClick.AddListener(ReturnToLevelSelection);

        // Обновляем отображение времени на кнопках уровней
        UpdateLevelTimeDisplay();

        // Показываем ТОЛЬКО панель выбора уровня
        ShowOnlyLevelSelection();

        Debug.Log("Инициализация завершена");
    }

    void CheckEssentialComponents()
    {
        Debug.Log("Проверка компонентов:");
        Debug.Log($"Canvas: {FindObjectOfType<Canvas>() != null}");
        Debug.Log($"GraphicRaycaster: {FindObjectOfType<GraphicRaycaster>() != null}");
        Debug.Log($"LeftColumn: {leftColumn != null}");
        Debug.Log($"RightColumn: {rightColumn != null}");
        Debug.Log($"LeftWordPrefab: {leftWordPrefab != null}");
        Debug.Log($"RightWordPrefab: {rightWordPrefab != null}");
        Debug.Log($"AllWordPairs: {allWordPairs.Count} пар");
        Debug.Log($"Easy time: {easySettings.timeLimit}, Medium time: {mediumSettings.timeLimit}, Hard time: {hardSettings.timeLimit}");
        Debug.Log($"Time bonus per correct: {timeBonusPerCorrect} seconds");

        Debug.Log($"ResultText: {resultText != null}");
        if (resultText == null)
        {
            Debug.LogError("ResultText не назначен! Перетащите TextMeshPro компонент в это поле.");
        }
    }

    void Update()
    {
        if (gameActive && currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            UpdateTimerDisplay();
            UpdateWordsCounterDisplay();

            if (currentTime <= 0)
            {
                gameActive = false;
                Debug.Log("ВРЕМЯ ВЫШЛО! Вызываем ShowGameResult(false)");
                ShowGameResult(false);
            }
        }
    }

    // Обновить отображение времени на кнопках уровней
    void UpdateLevelTimeDisplay()
    {
        if (easyTimeText != null)
            easyTimeText.text = FormatTime(easySettings.timeLimit);

        if (mediumTimeText != null)
            mediumTimeText.text = FormatTime(mediumSettings.timeLimit);

        if (hardTimeText != null)
            hardTimeText.text = FormatTime(hardSettings.timeLimit);
    }

    string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    // Скрыть все игровые элементы
    void HideAllGameElements()
    {
        if (leftColumn != null) leftColumn.gameObject.SetActive(false);
        if (rightColumn != null) rightColumn.gameObject.SetActive(false);
        if (topPanel != null) topPanel.gameObject.SetActive(false);
        if (restartButton != null) restartButton.gameObject.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    // Показать только панель выбора уровня
    void ShowOnlyLevelSelection()
    {
        HideAllGameElements();

        if (levelSelectionPanel != null)
        {
            levelSelectionPanel.SetActive(true);
        }

        gameActive = false;
    }

    // Показать только игровые элементы
    void ShowOnlyGameElements()
    {
        if (levelSelectionPanel != null) levelSelectionPanel.SetActive(false);
        if (leftColumn != null) leftColumn.gameObject.SetActive(true);
        if (rightColumn != null) rightColumn.gameObject.SetActive(true);
        if (topPanel != null) topPanel.gameObject.SetActive(true);
        if (restartButton != null) restartButton.gameObject.SetActive(true);

        gameActive = true;
    }

    // Начать игру с выбранной сложностью
    void StartGameWithDifficulty(DifficultySettings difficulty)
    {
        Debug.Log($"Начинаем игру с сложностью: {difficulty.name}");

        currentDifficulty = difficulty;
        ShowOnlyGameElements();
        InitializeGame();
    }

    void InitializeGame()
    {
        Debug.Log("Инициализация игры");

        // Очищаем предыдущие элементы
        ClearColumns();

        // Проверяем, что у нас достаточно пар слов
        if (allWordPairs.Count < currentDifficulty.wordCount)
        {
            Debug.LogError($"Недостаточно пар слов! Нужно: {currentDifficulty.wordCount}, есть: {allWordPairs.Count}");
            return;
        }

        // Выбираем случайные пары слов
        List<WordPair> selectedPairs = allWordPairs
            .OrderBy(x => Random.value)
            .Take(currentDifficulty.wordCount)
            .ToList();

        totalMatches = selectedPairs.Count;

        // Создаем кнопки для левой колонки
        foreach (WordPair pair in selectedPairs)
        {
            GameObject leftWordObj = Instantiate(leftWordPrefab, leftColumn);
            WordButton wordButton = leftWordObj.GetComponent<WordButton>();
            if (wordButton != null)
            {
                wordButton.Initialize(pair.leftWord, true, this);
                leftWordButtons.Add(wordButton);
            }
        }

        // Создаем кнопки для правой колонки (перемешанные)
        List<string> rightWords = selectedPairs.Select(x => x.rightWord).OrderBy(x => Random.value).ToList();
        foreach (string rightWord in rightWords)
        {
            GameObject rightWordObj = Instantiate(rightWordPrefab, rightColumn);
            WordButton wordButton = rightWordObj.GetComponent<WordButton>();
            if (wordButton != null)
            {
                wordButton.Initialize(rightWord, false, this);
                rightWordButtons.Add(wordButton);
            }
        }

        Debug.Log($"Всего создано кнопок: Left={leftWordButtons.Count}, Right={rightWordButtons.Count}");
        Debug.Log($"Ожидается сопоставлений: {totalMatches}");

        // Сбрасываем игровые переменные
        correctMatches = 0;
        score = 0;
        currentTime = currentDifficulty.timeLimit;
        gameActive = true;

        // Обновляем UI
        if (resultPanel != null) resultPanel.SetActive(false);
        UpdateAllDisplays();

        Debug.Log("Игра готова к началу");
    }

    void UpdateAllDisplays()
    {
        UpdateScoreDisplay();
        UpdateTimerDisplay();
        UpdateDifficultyDisplay();
        UpdateWordsCounterDisplay();
        UpdateLevelTimeDisplayInGame();
    }

    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            timerText.text = FormatTime(currentTime);

            // ИЗМЕНЕНИЕ: Всегда белый цвет, меняем только при малом времени
            if (currentTime < 10f)
                timerText.color = Color.red; // Красный только при критическом времени
            else
                timerText.color = Color.white; // Белый в остальное время
        }
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Очки: {score}";
            scoreText.color = Color.white;
        }
    }

    void UpdateDifficultyDisplay()
    {
        if (difficultyText != null)
        {
            difficultyText.text = $"Уровень: {currentDifficulty.name}";
            difficultyText.color = Color.white;
        }
    }

    void UpdateWordsCounterDisplay()
    {
        if (wordsCounterText != null)
        {
            wordsCounterText.text = $"Слова: {correctMatches}/{totalMatches}";
            wordsCounterText.color = Color.white;
        }
    }

    void UpdateLevelTimeDisplayInGame()
    {
        if (levelTimeText != null)
        {
            levelTimeText.text = $"Время уровня: {FormatTime(currentDifficulty.timeLimit)}";
            levelTimeText.color = Color.white;
        }
    }

    // НОВЫЙ МЕТОД: Показать бонусное время
    void ShowTimeBonus(float bonusTime)
    {
        if (timeBonusText != null)
        {
            timeBonusText.text = $"+{bonusTime} сек";
            timeBonusText.color = Color.green;
            timeBonusText.gameObject.SetActive(true);

            // Скрыть текст бонуса через 1.5 секунды
            StartCoroutine(HideTimeBonusAfterDelay(1.5f));
        }
    }

    IEnumerator HideTimeBonusAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (timeBonusText != null)
        {
            timeBonusText.gameObject.SetActive(false);
        }
    }

    // НОВЫЙ МЕТОД: Создать результат уровня
    LevelResult CreateLevelResult(bool isSuccess)
    {
        return new LevelResult
        {
            levelName = currentDifficulty.name,
            difficulty = currentDifficulty,
            isSuccess = isSuccess,
            score = score,
            correctMatches = correctMatches,
            totalMatches = totalMatches,
            timeLeft = currentTime,
            timeUsed = currentDifficulty.timeLimit - currentTime,
            completionTime = System.DateTime.Now
        };
    }

    public void OnWordSelected(WordButton wordButton)
    {
        if (!gameActive) return;

        if (wordButton.isLeftWord)
        {
            if (selectedLeftWord != null) selectedLeftWord.ResetSelection();
            selectedLeftWord = wordButton;
            wordButton.Select();
        }
        else
        {
            if (selectedLeftWord != null) CheckMatch(selectedLeftWord, wordButton);
        }
    }

    void CheckMatch(WordButton leftWord, WordButton rightWord)
    {
        WordPair pair = allWordPairs.Find(p =>
            p.leftWord == leftWord.wordText &&
            p.rightWord == rightWord.wordText);

        if (pair != null)
        {
            Debug.Log("Правильное сопоставление!");

            leftWord.MarkCorrect();
            rightWord.MarkCorrect();
            leftWord.SetInteractable(false);
            rightWord.SetInteractable(false);

            int pointsEarned = 15;
            if (currentDifficulty.name == "Средний") pointsEarned = 20;
            else if (currentDifficulty.name == "Сложный") pointsEarned = 25;

            score += pointsEarned;
            correctMatches++;

            // ДОБАВЛЕНО: Бонусное время за правильное сопоставление
            currentTime += timeBonusPerCorrect;
            Debug.Log($"Добавлено бонусное время: +{timeBonusPerCorrect} сек. Текущее время: {currentTime}");

            // Показать визуальный эффект бонусного времени
            ShowTimeBonus(timeBonusPerCorrect);

            UpdateScoreDisplay();
            UpdateWordsCounterDisplay();
            UpdateTimerDisplay(); // Обновляем отображение таймера

            Debug.Log($"Правильных сопоставлений: {correctMatches} из {totalMatches}");

            // ПРОВЕРКА УСПЕШНОГО ЗАВЕРШЕНИЯ ИГРЫ
            if (correctMatches >= totalMatches)
            {
                Debug.Log($"ИГРА УСПЕШНО ЗАВЕРШЕНА! Сопоставлено {correctMatches} из {totalMatches}");
                gameActive = false;

                int timeBonus = Mathf.RoundToInt(currentTime * 5);
                score += timeBonus;
                UpdateScoreDisplay();

                Debug.Log("ВСЕ СЛОВА СОПОСТАВЛЕНЫ! Вызываем ShowGameResult(true)");
                ShowGameResult(true);
            }
        }
        else
        {
            Debug.Log("Неправильное сопоставление!");

            leftWord.MarkIncorrect();
            rightWord.MarkIncorrect();
            StartCoroutine(ResetIncorrectSelection(leftWord, rightWord));

            score = Mathf.Max(0, score - 3);
            UpdateScoreDisplay();
        }

        selectedLeftWord = null;
    }

    IEnumerator ResetIncorrectSelection(WordButton leftWord, WordButton rightWord)
    {
        yield return new WaitForSeconds(0.8f);
        leftWord.ResetSelection();
        rightWord.ResetSelection();
    }

    void ShowGameResult(bool isSuccess)
    {
        // Убеждаемся, что игра остановлена
        gameActive = false;

        // СОЗДАЕМ И СОХРАНЯЕМ РЕЗУЛЬТАТ УРОВНЯ
        currentLevelResult = CreateLevelResult(isSuccess);
        allLevelResults.Add(currentLevelResult);

        Debug.Log($"=== РЕЗУЛЬТАТ УРОВНЯ {currentLevelResult.levelName} ===");
        Debug.Log($"Успех: {currentLevelResult.isSuccess}");
        Debug.Log($"Очки: {currentLevelResult.score}");
        Debug.Log($"Сопоставлено: {currentLevelResult.correctMatches}/{currentLevelResult.totalMatches}");
        Debug.Log($"Время осталось: {currentLevelResult.timeLeft:F1} сек");
        Debug.Log($"Время использовано: {currentLevelResult.timeUsed:F1} сек");
        Debug.Log($"=================================");

        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }

        if (resultText != null)
        {
            if (isSuccess)
            {
                resultText.text = $"Поздравляем!\nВы правильно сопоставили все слова!\nНабрано очков: {score}";
                Debug.Log("=== ПОКАЗАНО СООБЩЕНИЕ ОБ УСПЕХЕ ===");
            }
            else
            {
                resultText.text = $"Время вышло!\nВы не успели сопоставить все слова.\nСопоставлено: {correctMatches} из {totalMatches}\nПопробуйте еще раз!";
                Debug.Log("=== ПОКАЗАНО СООБЩЕНИЕ О НЕУДАЧЕ ===");
            }

            resultText.color = Color.white;
        }
        else
        {
            Debug.LogError("ResultText не назначен!");
        }

        Debug.Log($"Показан результат: Успех={isSuccess}, Сопоставлено={correctMatches}/{totalMatches}");
    }

    void ClearColumns()
    {
        foreach (Transform child in leftColumn) Destroy(child.gameObject);
        foreach (Transform child in rightColumn) Destroy(child.gameObject);
        leftWordButtons.Clear();
        rightWordButtons.Clear();
    }

    // Вернуться к выбору уровня
    void ReturnToLevelSelection()
    {
        ClearColumns();
        ShowOnlyLevelSelection();
    }

    // ДЛЯ РАБОТЫ С РЕЗУЛЬТАТАМИ - НОВЫЕ МЕТОДЫ:

    // Получить результат последнего уровня
    public LevelResult GetLastLevelResult()
    {
        return currentLevelResult;
    }

    // Получить все результаты
    public List<LevelResult> GetAllLevelResults()
    {
        return allLevelResults;
    }

    // Получить результаты по конкретному уровню
    public List<LevelResult> GetResultsByLevel(string levelName)
    {
        return allLevelResults.Where(r => r.levelName == levelName).ToList();
    }

    // Получить лучший результат по очкам
    public LevelResult GetBestScoreResult()
    {
        return allLevelResults.OrderByDescending(r => r.score).FirstOrDefault();
    }

    // Получить лучший результат по времени (быстрее всех)
    public LevelResult GetBestTimeResult()
    {
        return allLevelResults.Where(r => r.isSuccess).OrderBy(r => r.timeUsed).FirstOrDefault();
    }

    // Получить статистику по всем уровням
    public void PrintAllResults()
    {
        Debug.Log("=== ВСЕ РЕЗУЛЬТАТЫ ===");
        foreach (var result in allLevelResults)
        {
            Debug.Log($"{result.levelName}: {result.score} очков, Успех: {result.isSuccess}, Время: {result.timeUsed:F1} сек");
        }
    }

    // Очистить все результаты
    public void ClearAllResults()
    {
        allLevelResults.Clear();
        currentLevelResult = null;
        Debug.Log("Все результаты очищены");
    }

    // Для принудительного обновления из инспектора
    [ContextMenu("Обновить отображение уровней")]
    public void RefreshLevelDisplay()
    {
        UpdateLevelTimeDisplay();
    }

    [ContextMenu("Показать все результаты")]
    public void DebugShowAllResults()
    {
        PrintAllResults();
    }

    [ContextMenu("Показать последний результат")]
    public void DebugShowLastResult()
    {
        if (currentLevelResult != null)
        {
            Debug.Log($"Последний результат: {currentLevelResult.levelName}, Очки: {currentLevelResult.score}, Успех: {currentLevelResult.isSuccess}");
        }
        else
        {
            Debug.Log("Нет сохраненных результатов");
        }
    }
}
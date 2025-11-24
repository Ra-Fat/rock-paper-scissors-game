using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RPSGameManager : MonoBehaviour
{
    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;

    public RawImage userChoiceImage;
    public RawImage computerChoiceImage;

    public Texture rockTexture;
    public Texture paperTexture;
    public Texture scissorsTexture;

    public Button userScoreButton;
    public Button computerScoreButton;

    private TMP_Text userScoreButtonText;
    private TMP_Text computerScoreButtonText;

    private int userScore = 0;
    private int computerScore = 0;
    private bool gameOver = false;

    public GameSceneManager sceneManager;

    enum Choice { Rock, Paper, Scissors }

    void Start()
    {
        rockButton.onClick.AddListener(() => OnUserChoose(Choice.Rock));
        paperButton.onClick.AddListener(() => OnUserChoose(Choice.Paper));
        scissorsButton.onClick.AddListener(() => OnUserChoose(Choice.Scissors));

        userScoreButtonText = userScoreButton.GetComponentInChildren<TMP_Text>();
        computerScoreButtonText = computerScoreButton.GetComponentInChildren<TMP_Text>();

        userScoreButton.interactable = false;
        computerScoreButton.interactable = false;

        UpdateScoreUI();
    }

    void OnUserChoose(Choice userChoice)
    {
        if (gameOver) return;

        Choice computerChoice = (Choice)Random.Range(0, 3);

        userChoiceImage.texture = GetTexture(userChoice);
        computerChoiceImage.texture = GetTexture(computerChoice);

        int roundResult = GetRoundResult(userChoice, computerChoice);

        if (roundResult == 1) userScore++;
        else if (roundResult == -1) computerScore++;

        UpdateScoreUI();

        CheckGameOver();
    }

    Texture GetTexture(Choice choice)
    {
        switch (choice)
        {
            case Choice.Rock: return rockTexture;
            case Choice.Paper: return paperTexture;
            case Choice.Scissors: return scissorsTexture;
            default: return null;
        }
    }

    int GetRoundResult(Choice user, Choice computer)
    {
        if (user == computer) return 0;

        if ((user == Choice.Rock && computer == Choice.Scissors) ||
            (user == Choice.Scissors && computer == Choice.Paper) ||
            (user == Choice.Paper && computer == Choice.Rock))
        {
            return 1;
        }
        else
        {
            return -1;
        }
    }

    void UpdateScoreUI()
    {
        userScoreButtonText.text = " " + userScore;
        computerScoreButtonText.text = " " + computerScore;
    }

    void CheckGameOver()
    {
        if (userScore >= 3)
        {
            gameOver = true;
            Invoke(nameof(LoadGameWinScene), 1f);
        }
        else if (computerScore >= 3)
        {
            gameOver = true;
            Invoke(nameof(LoadGameOverScene), 1f);
        }
    }

    void LoadGameWinScene()
    {
        sceneManager.LoadGameWinScene();
    }

    void LoadGameOverScene()
    {
        sceneManager.LoadGameOverScene();
    }
}

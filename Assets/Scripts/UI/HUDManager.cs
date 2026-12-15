using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("TurnHUD")]
    [SerializeField] private TextMeshProUGUI turnText;
    [SerializeField] private TurnOrchestrator turnOrchestrator;
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private Button turnButton;
    [SerializeField] private Button ownershipButton;
    
    [Header("ZoneHUD")]
    [SerializeField] private Image zoneFillBar;
    [SerializeField] private Image fillBackground;
    [SerializeField] private TextMeshProUGUI zoneCounter;
    [SerializeField] private ZoneManager zoneManager;
    [SerializeField] private TextMeshProUGUI zoneStageText;

    [Header("StateHUD")]
    [SerializeField] private TextMeshProUGUI playerPointsText;

    [Header("BattleHUD")]
    [SerializeField] private GameObject battleHUD;

    private void OnEnable()
    {
        turnOrchestrator.HUDdisplay += UpdateTurnHUD;
        turnOrchestrator.HUDdisplay += UpdateZoneHUD;
        matchManager.OnPlayerPointsChanged += UpdateStateHUD;
    }

    private void OnDisable()
    {
        turnOrchestrator.HUDdisplay -= UpdateTurnHUD;
        turnOrchestrator.HUDdisplay -= UpdateZoneHUD;
        matchManager.OnPlayerPointsChanged -= UpdateStateHUD;
    }

    private void Awake()
    {
        if (turnOrchestrator == null)
        {
            turnOrchestrator = FindAnyObjectByType<TurnOrchestrator>();
        }

        if (matchManager == null)
        {
            matchManager = FindAnyObjectByType<MatchManager>();
        }

        if (zoneManager == null)
        {
            zoneManager = FindAnyObjectByType<ZoneManager>();
        }

        turnText.text = "Turn: 0";

        playerPointsText.text = "Points: 0";

        turnButton.gameObject.SetActive(false);

        ownershipButton.gameObject.SetActive(false);

        battleHUD.gameObject.SetActive(false);

        UpdateZoneHUD(0);
    }

    private void UpdateTurnHUD(int turn)
    {
        turnText.text = $"Turn: {turn}";

        if (turn > 0)
        {
            turnButton.gameObject.SetActive(true);
            ownershipButton.gameObject.SetActive(true);
        }
    }

    private void UpdateZoneHUD(int turn)
    {
        zoneStageText.text = $"Stage: {zoneManager.CurrentStage.ToString()}";

        if (zoneManager.IsShrinking)
        {
            zoneFillBar.fillAmount = zoneManager.ShrinkingFill;
            zoneCounter.text = zoneManager.ShrinkingCounter.ToString();
        }
        else
        {
            zoneCounter.text = zoneManager.StageCounter.ToString();
        }
    }

    private void UpdateStateHUD(int points)
    {
        playerPointsText.text = $"Points = {points}";
    }

    public void HideHUD()
    {
        turnButton.gameObject.SetActive(false);
        turnText.gameObject.SetActive(false);
        ownershipButton.gameObject.SetActive(false);
        zoneFillBar.gameObject.SetActive(false);
        fillBackground.gameObject.SetActive(false);
        zoneCounter.gameObject.SetActive(false);
        zoneStageText.gameObject.SetActive(false);
        playerPointsText.gameObject.SetActive(false);
    }

    public void ShowHUD(int turn)
    {
        turnText.gameObject.SetActive(true);
        zoneFillBar.gameObject.SetActive(true);
        fillBackground.gameObject.SetActive(true);
        zoneCounter.gameObject.SetActive(true);
        zoneStageText.gameObject.SetActive(true);
        playerPointsText.gameObject.SetActive(true);

        UpdateTurnHUD(turn);
        UpdateZoneHUD(turn);
    }

    public void ShowBattleHUD()
    {
        battleHUD.gameObject.SetActive(true);
    }

    public void HideBattleHUD()
    {
        battleHUD.gameObject.SetActive(false);
    }
}

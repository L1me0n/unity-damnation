using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderCard : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image teamColor;
    [SerializeField] private MatchManager matchManager;

    public void Init(string name, int teamId)
    {
        if (matchManager == null)
        {
            matchManager = FindAnyObjectByType<MatchManager>();
        }

        nameText.text = name;
        switch (teamId)
        {
            case 0:
                teamColor.color = matchManager.Team0;
                break;
            case 1:
                teamColor.color = matchManager.Team1;
                break;
            case 2:
                teamColor.color = matchManager.Team2;
                break;
            case 3:
                teamColor.color = matchManager.Team3;
                break;
        }
    }

    public void MakeDummy()
    {
        Color color = teamColor.color;
        color.a = 0f;
        teamColor.color = color;

        nameText.text = "";
    }
}

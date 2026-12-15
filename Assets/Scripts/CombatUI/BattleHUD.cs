using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BattleHUD : MonoBehaviour
{
    [Header("OverviewHUD")]
    [SerializeField] private TextMeshProUGUI message;
    [SerializeField] private Image orderRoulette;
    [SerializeField] private List<Button> buttons = new List<Button>();
    [SerializeField] private Button cancel;
    
    [Header("AttackHUD")]
    [SerializeField] private RectTransform controls;
    [SerializeField] private GameObject criticalCount;
    [SerializeField] private List<Image> counts = new List<Image>();
    [SerializeField] private Button up;
    [SerializeField] private Button down;
    [SerializeField] private Button left;
    [SerializeField] private Button right;
    [SerializeField] private Button center;
    [SerializeField] private Button confirm;
    

    // [Header("DefenseHUD")]

    [Header("Messages")]
    [SerializeField] private string attackModeMessage;
    [SerializeField] private string attackTargetMessage;
    [SerializeField] private string defendMessage;

    [Header("Controls Settings")]
    [SerializeField] private Vector2 teamUpPosition = new Vector2(0f, -300f);
    [SerializeField] private Vector2 teamLeftPosition = new Vector2(600f, 0f);
    [SerializeField] private Vector2 teamRightPosition = new Vector2(-600f, 0f);
    [SerializeField] private Vector2 defensePosition = new Vector2(0f, -200f);

    private void Awake()
    {
        cancel.gameObject.SetActive(true);
    }

    public void HideOverview()
    {
        message.gameObject.SetActive(false);
        orderRoulette.gameObject.SetActive(false);
        foreach (Button button in buttons)
        {
            button.gameObject.SetActive(false);
        }
    }

    public void HideInfo()
    {
        message.gameObject.SetActive(false);
        orderRoulette.gameObject.SetActive(false);
    }

    public void HideAttack()
    {
        controls.gameObject.SetActive(false);
    }

    public void HideDefense()
    {
        controls.gameObject.SetActive(false);
    }

    public void ShowOverview()
    {
        message.gameObject.SetActive(true);
        ShowAttackModeMessage();
        orderRoulette.gameObject.SetActive(true);
        foreach (Button button in buttons)
        {
            button.gameObject.SetActive(true);
        }
    }

    public void ShowInfo()
    {
        message.gameObject.SetActive(true);
        ShowAttackModeMessage();
        orderRoulette.gameObject.SetActive(true);
    }

    public void ShowAttack(AttackMode mode, string direction)
    {
        controls.gameObject.SetActive(true);
        switch (mode)
        {
            case AttackMode.Sword:
                up.gameObject.SetActive(true);
                down.gameObject.SetActive(true);
                left.gameObject.SetActive(true);
                right.gameObject.SetActive(true);
                center.gameObject.SetActive(false);
                confirm.gameObject.SetActive(false);
                criticalCount.gameObject.SetActive(true);
                foreach (Image count in counts)
                {
                    count.gameObject.SetActive(false);
                }
                break;

            case AttackMode.Hammer:
                up.gameObject.SetActive(false);
                down.gameObject.SetActive(false);
                left.gameObject.SetActive(true);
                right.gameObject.SetActive(true);
                center.gameObject.SetActive(true);
                confirm.gameObject.SetActive(false);
                criticalCount.gameObject.SetActive(false);
                foreach (Image count in counts)
                {
                    count.gameObject.SetActive(false);
                }
                break;

            default:
                break;
        }

        switch (direction)
        {
            case "top":
                controls.anchoredPosition = new Vector3(teamUpPosition.x, teamUpPosition.y, controls.position.z);
                break;

            case "left":
                controls.anchoredPosition = new Vector3(teamLeftPosition.x, teamLeftPosition.y, controls.position.z);
                break;

            case "right":
                controls.anchoredPosition = new Vector3(teamRightPosition.x, teamRightPosition.y, controls.position.z);
                break;

            default:
                break;
        }
    }

    public void ShowDefense(AttackMode mode)
    {
        controls.gameObject.SetActive(true);
        switch (mode)
        {
            case AttackMode.Sword:
                up.gameObject.SetActive(true);
                down.gameObject.SetActive(true);
                left.gameObject.SetActive(true);
                right.gameObject.SetActive(true);
                center.gameObject.SetActive(true);
                confirm.gameObject.SetActive(false);
                criticalCount.gameObject.SetActive(false);
                foreach (Image count in counts)
                {
                    count.gameObject.SetActive(false);
                }
                break;

            case AttackMode.Hammer:
                up.gameObject.SetActive(false);
                down.gameObject.SetActive(false);
                left.gameObject.SetActive(true);
                right.gameObject.SetActive(true);
                center.gameObject.SetActive(true);
                confirm.gameObject.SetActive(false);
                criticalCount.gameObject.SetActive(false);
                foreach (Image count in counts)
                {
                    count.gameObject.SetActive(false);
                }
                break;

            default:
                break;
        }

        controls.anchoredPosition = new Vector3(defensePosition.x, defensePosition.y, controls.position.z);
    }

    public void ShowCount()
    {
        foreach (Image count in counts)
        {
            if (!count.gameObject.activeSelf)
            {
                count.gameObject.SetActive(true);
                break;    
            }
        }
    }

    public void ResetCount()
    {
        foreach (Image count in counts)
        {
            count.gameObject.SetActive(false);
        }
    }

    public void ShowCancel()
    {
        cancel.gameObject.SetActive(true);
    }

    public void HideCancel()
    {
        cancel.gameObject.SetActive(false);
    }

    public void ShowAttackModeMessage()
    {
        message.text = attackModeMessage;
    }

    public void ShowAttackTargetMessage()
    {
        message.text = attackTargetMessage;
    }

    public void ShowDefendMessage()
    {
        message.text = defendMessage;
    }
}

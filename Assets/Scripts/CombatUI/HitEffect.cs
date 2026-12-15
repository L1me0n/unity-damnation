using UnityEngine;
using System;
using System.Collections;
using TMPro;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class HitEffect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Sword sword;
    [SerializeField] private Hammer hammer;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private CanvasGroup resultCanvasGroup;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI directionText;
    [SerializeField] private CanvasGroup damageCanvasGroup;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private AIWarrior aiWarrior;
    [SerializeField] private MatchManager matchManager;

    [Header("Settings")]
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private float finishDelay = 2f;
    [SerializeField] private float fadeDuration = 0.5f;
        
    [Header("Text Settings")]
    [SerializeField] private Vector2 resultTeamUpPosition = new Vector2(0f, 200f);
    [SerializeField] private Vector2 resultTeamLeftPosition = new Vector2(-300f, 0f);
    [SerializeField] private Vector2 resultTeamRightPosition = new Vector2(300f, 0f);
    [SerializeField] private List<Vector3> damageTeamUpPositions = new List<Vector3> {new Vector3(250f, 200f, 0f), new Vector3(-250f, 200f, 0f)};
    [SerializeField] private List<Vector3> damageTeamLeftPositions = new List<Vector3> {new Vector3(-300f, 125f, 0f), new Vector3(-300f, -125f, 0f)};
    [SerializeField] private List<Vector3> damageTeamRightPositions = new List<Vector3> {new Vector3(300f, 125f, 0f), new Vector3(300f, -125f, 0f)};
    [SerializeField] private List<Vector3> damagePlayerOffsets = new List<Vector3> {new Vector3(250f, 100f, 0f), new Vector3(-250f, 100f, 0f)};
    [SerializeField] private Vector2 playerOffset = new Vector2(0f, 100f);

    private float elapsedTime = 0f;
    private Color textColor;

    public event Action OnEffectResolved;

    private void OnEnable()
    {
        sword.OnHitResolved += ApplyEffect;
        hammer.OnHitResolved += ApplyEffect;
        aiWarrior.OnHitResolved += ApplyPlayerEffect;
    }

    private void OnDisable()
    {
        sword.OnHitResolved -= ApplyEffect;
        hammer.OnHitResolved -= ApplyEffect;
        aiWarrior.OnHitResolved -= ApplyPlayerEffect;
    }

    private void Awake()
    {
        resultText.gameObject.SetActive(false);
        damageText.gameObject.SetActive(false);

        if (sword == null)
        {
            sword = FindAnyObjectByType<Sword>();
        }

        if (hammer == null)
        {
            hammer = FindAnyObjectByType<Hammer>();
        }

        if (battleManager == null)
        {
            battleManager = FindAnyObjectByType<BattleManager>();
        }

        if (aiWarrior == null)
        {
            aiWarrior = FindAnyObjectByType<AIWarrior>();
        }

        if (matchManager == null)
        {
            matchManager = FindAnyObjectByType<MatchManager>();
        }
    }

    private void ApplyPlayerEffect(HitType hitType, WarriorManager target, float damage, CombatDirections defenderDirection, AttackMode mode)
    {
        if (hitType == HitType.None)
        {
            throw new Exception("No hit to apply effect on!");
        } 

        if (hitType != HitType.Miss)
        {
            SpriteRenderer[] spriteRenderers = target.GetComponentsInChildren<SpriteRenderer>();
            StartCoroutine(Flash(spriteRenderers, target.TeamId));
        }

        resultText.gameObject.SetActive(true);
        damageText.gameObject.SetActive(true);
        MovePlayerText(target);

        WriteText(hitType, damage, target.IsDead, defenderDirection, mode, target);

        ApplyTextColor(hitType);

        StartCoroutine(FadeOutText());
    }

    private void ApplyEffect(HitType hitType, WarriorManager target, float damage, CombatDirections defenderDirection, AttackMode mode)
    {
        if (hitType == HitType.None)
        {
            throw new Exception("No hit to apply effect on!");
        } 

        if (hitType != HitType.Miss)
        {
            SpriteRenderer[] spriteRenderers = target.GetComponentsInChildren<SpriteRenderer>();
            StartCoroutine(Flash(spriteRenderers, target.TeamId));
        }
        
        resultText.gameObject.SetActive(true);
        damageText.gameObject.SetActive(true);
        MoveText(target);

        WriteText(hitType, damage, target.IsDead, defenderDirection, mode, target);

        ApplyTextColor(hitType);

        StartCoroutine(FadeOutText());
    }


    private IEnumerator Flash(SpriteRenderer[] sprites, int teamId)
    {
        Color original = Color.white;
        switch (teamId)
        {
            case 0:
                original = matchManager.Team0;
                break;
            case 1:
                original = matchManager.Team1;
                break;
            case 2:
                original = matchManager.Team2;
                break;
            case 3:
                original = matchManager.Team3;
                break;
        }

        List<SpriteRenderer> flashedSprites = new List<SpriteRenderer>();
        foreach (SpriteRenderer sprite in sprites)
        {
            if (sprite.color != original)
            {
                continue;
            }

            sprite.color = Color.red;
            flashedSprites.Add(sprite);
        }
        
        yield return new WaitForSecondsRealtime(flashDuration);

        foreach (SpriteRenderer sprite in flashedSprites)
        {
            sprite.color = original;
        }
    }

    private void MoveText(WarriorManager target)
    {
        string direction = battleManager.GetTeamDirection(target.TeamId);

        RectTransform resultRectTransform = resultText.GetComponent<RectTransform>();
        RectTransform damageRectTransform = damageText.GetComponent<RectTransform>();

        int roll;

        Vector3 screenPos;
        Vector2 dir;

        switch (direction)
        {
            case "top":
                resultRectTransform.anchoredPosition = new Vector3(resultTeamUpPosition.x, resultTeamUpPosition.y, resultRectTransform.position.z);
                roll = Random.Range(0, 2);
                damageRectTransform.anchoredPosition = damageTeamUpPositions[roll];

                screenPos = mainCamera.WorldToScreenPoint(target.transform.position);
                dir = (Vector2)screenPos - (Vector2)damageRectTransform.position;
                damageRectTransform.up = -dir;
                break;

            case "left":
                resultRectTransform.anchoredPosition = new Vector3(resultTeamLeftPosition.x, resultTeamLeftPosition.y);
                roll = Random.Range(0, 2);
                damageRectTransform.anchoredPosition = damageTeamLeftPositions[roll];

                screenPos = mainCamera.WorldToScreenPoint(target.transform.position);
                dir = (Vector2)screenPos - (Vector2)damageRectTransform.position;
                damageRectTransform.up = -dir;
                break;

            case "right":
                resultRectTransform.anchoredPosition = new Vector3(resultTeamRightPosition.x, resultTeamRightPosition.y);
                roll = Random.Range(0, 2);
                damageRectTransform.anchoredPosition = damageTeamRightPositions[roll];

                screenPos = mainCamera.WorldToScreenPoint(target.transform.position);
                dir = (Vector2)screenPos - (Vector2)damageRectTransform.position;
                damageRectTransform.up = -dir;
                break;

            default:
                break;
        }
    }

    private void MovePlayerText(WarriorManager target)
    {
        RectTransform resultRectTransform = resultText.GetComponent<RectTransform>();
        RectTransform damageRectTransform = damageText.GetComponent<RectTransform>();

        int roll;

        Vector3 screenPos;
        Vector2 dir;

        screenPos = mainCamera.WorldToScreenPoint(target.transform.position);

        Canvas canvas = resultText.canvas;
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)resultRectTransform.parent, screenPos, uiCamera, out Vector2 resultLocal);

        resultRectTransform.localPosition = new Vector3(resultLocal.x + playerOffset.x, resultLocal.y + playerOffset.y, resultRectTransform.localPosition.z);

        roll = Random.Range(0, 2);

        canvas = damageText.canvas;
        uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)damageRectTransform.parent, screenPos, uiCamera, out Vector2 damageLocal);

        damageRectTransform.localPosition = new Vector3(damageLocal.x + damagePlayerOffsets[roll].x, damageLocal.y + damagePlayerOffsets[roll].y, damageRectTransform.localPosition.z);
        
        dir = (Vector2)screenPos - (Vector2)damageRectTransform.position;
        damageRectTransform.up = -dir;
    }

    private void WriteText(HitType hitType, float damage, bool isDead, CombatDirections defenderDirections, AttackMode mode, WarriorManager target)
    {
        if (mode == AttackMode.Sword)
        {
            resultText.text = isDead ? $"{hitType}! <color=red>X</color>" : $"{hitType}!";
        }
        else if (mode == AttackMode.Hammer)
        {
            if (hitType == HitType.Miss)
            {
                resultText.text = isDead ? $"{hitType}! <color=red>X</color>" : $"{hitType}!";
            }
            else
            {
                if (target.ArmorNotRemoved)
                {
                    resultText.text = isDead ? $"Hit! <color=red>X</color>" : $"Hit!";
                }
                else
                {
                    resultText.text = isDead ? $"-1 pip! <color=red>X</color>" : $"-1 pip!";
                }
            }
        }

        string directionCode = "";

        switch (defenderDirections)
        {
            case CombatDirections.Up:
                directionCode = "\u2191";
                break;

            case CombatDirections.Down:
                directionCode = "\u2193";
                break;

            case CombatDirections.Left:
                directionCode = "\u2190";
                break;

            case CombatDirections.Right:
                directionCode = "\u2192";
                break;

            case CombatDirections.Center:
                directionCode = "\u25CF";
                break;
            
            default:
                break;
        }

        directionText.text = directionCode;

        damageText.text = $"{damage:F2}";
    }

    private void ApplyTextColor(HitType hitType)
    {
        switch (hitType)
        {
            case HitType.Miss:
                textColor = Color.red;
                break;
            
            case HitType.Normal:
                textColor = Color.green;
                break;
            
            case HitType.Critical:
                textColor = Color.gold;
                break;

            default:
                break;
        }

        resultText.color = textColor;
    }

    private IEnumerator FadeOutText()
    {
        float duration = fadeDuration;
        elapsedTime = 0f;

        resultCanvasGroup.alpha = 1f;
        damageCanvasGroup.alpha = 1f;

        yield return new WaitForSeconds(1f);

        elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            resultCanvasGroup.alpha = Mathf.Clamp01(1 - (elapsedTime / duration));
            damageCanvasGroup.alpha = Mathf.Clamp01(1 - (elapsedTime / duration));
            yield return null;
        }

        StartCoroutine(FinishEffects());
    }

    private IEnumerator FinishEffects()
    {
        yield return new WaitForSecondsRealtime(finishDelay);

        resultText.gameObject.SetActive(false);
        damageText.gameObject.SetActive(false);

        OnEffectResolved?.Invoke();
    }
}

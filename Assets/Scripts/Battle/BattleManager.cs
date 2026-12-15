using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EncountersManager encountersManager;
    [SerializeField] private HUDManager hudManager;
    [SerializeField] private MobileCameraController2D cameraController;
    [SerializeField] private GameObject warriorPrefab;
    [SerializeField] private OrderRoulette orderRoulette;
    [SerializeField] private BattleHUD battleHUD;
    [SerializeField] private AIWarrior aiWarrior;

    [Header("Position Settings")]
    [SerializeField] private Vector2 bottomStart = new Vector2(950f, -50f);
    [SerializeField] private Vector2 topStart = new Vector2(950f, 50f);
    [SerializeField] private Vector2 leftStart = new Vector2(925f, 50f);
    [SerializeField] private Vector2 rightStart = new Vector2(1075f, 50f);
    [SerializeField] private float padding = 5f;

    [Header("Roulette Settings")]
    [SerializeField] private int n = 2;

    [Header("Combat Settings")]
    [SerializeField] private int criticalLimit = 3;

    [Header("UI Settings")]
    [SerializeField] private float ShowOverviewDelay = 2f;

    private Dictionary<int, List<WarriorManager>> warriors = new Dictionary<int, List<WarriorManager>>();
    private Dictionary<int, string> teamDirections = new Dictionary<int, string>();

    private Queue<WarriorManager> order = new Queue<WarriorManager>();
    private Dictionary<WarriorManager, float> activationTimes = new Dictionary<WarriorManager, float>();
    private Dictionary<WarriorManager, float> baseActivationTimes = new Dictionary<WarriorManager, float>();

    private int currentTurn;

    private AttackMode mode = AttackMode.None;

    public AttackMode Mode => mode;
    public int CriticalLimit => criticalLimit;

    private void Awake()
    {
        if (encountersManager == null)
        {
            encountersManager = FindAnyObjectByType<EncountersManager>();
        }

        if (cameraController == null)
        {
            cameraController = FindAnyObjectByType<MobileCameraController2D>();
        }

        if (hudManager == null)
        {
            hudManager = FindAnyObjectByType<HUDManager>();
        }

        if (orderRoulette == null)
        {
            orderRoulette = FindAnyObjectByType<OrderRoulette>();
        }

        if (battleHUD == null)
        {
            battleHUD = FindAnyObjectByType<BattleHUD>();
        }

        if (aiWarrior == null)
        {
            aiWarrior = FindAnyObjectByType<AIWarrior>();
        }
    }

    public void EnterBattle(Dictionary<int, List<UnitManager>> teams, int turn)
    {
        // TODO: battle logic

        currentTurn = turn;

        cameraController.EnterBattleMode();

        hudManager.HideHUD();

        hudManager.ShowBattleHUD();

        battleHUD.HideAttack();

        battleHUD.HideOverview();

        GenerateWarriors(teams);

        DecideActivationTimes();

        FillQueue(n + 1);

        orderRoulette.StartRoulette(order, n);

        ShowInfo();
    }

    public void DecideTurn()
    {
        if (orderRoulette.ActiveWarrior.TeamId == 0)
        {
            battleHUD.ShowOverview();
        }
        else
        {
            battleHUD.HideOverview();

            aiWarrior.Attack(warriors, orderRoulette.ActiveWarrior);
        }
    }

    public void ShowInfo()
    {
        StartCoroutine(ShowInfoWithDelay());
    }

    private IEnumerator ShowInfoWithDelay()
    {
        battleHUD.ShowInfo();

        if (orderRoulette.ActiveWarrior.TeamId == 0)
        {
            battleHUD.ShowAttackModeMessage();
        }
        else
        {
            battleHUD.ShowDefendMessage();
        }

        yield return new WaitForSecondsRealtime(ShowOverviewDelay);

        battleHUD.HideInfo();

        DecideTurn();
    }

    private void FinishBattle()
    {
        cameraController.ExitBattleMode();

        hudManager.HideBattleHUD();

        hudManager.ShowHUD(currentTurn);

        foreach (int id in warriors.Keys)
        {
            foreach (WarriorManager warrior in warriors[id])
            {
                warrior.ApplyResults();
            }
        }

        DestroyWarriors();
        order.Clear();

        orderRoulette.StopRoulette();

        encountersManager.NextEncounter();
    }

    private void GenerateWarriors(Dictionary<int, List<UnitManager>> teams)
    {
        int count = 0;
        switch (teams.Keys.Count)
        {
            case 1:
                break;
            
            case 2:
                foreach (int id in teams.Keys)
                {
                    if (id == 0)
                    {
                        SpawnAt("bottom", teams[0]);
                        teamDirections[0] = "bottom";
                    }
                    else
                    {
                        SpawnAt("top", teams[id]);
                        teamDirections[id] = "top";
                    }
                }
                break;

            case 3:
                count = 0;
                foreach (int id in teams.Keys)
                {
                    if (id == 0)
                    {
                        SpawnAt("bottom", teams[0]);
                        teamDirections[0] = "bottom";
                    }
                    else if (count == 0)
                    {
                        SpawnAt("left", teams[id]);
                        teamDirections[id] = "left";
                        count++;
                    }
                    else
                    {
                        SpawnAt("right", teams[id]);
                        teamDirections[id] = "right";
                    }
                }
                break;

            case 4:
                count = 0;
                foreach (int id in teams.Keys)
                {
                    if (id == 0)
                    {
                        SpawnAt("bottom", teams[0]);
                        teamDirections[0] = "bottom";
                    }
                    else if (count == 0)
                    {
                        SpawnAt("left", teams[id]);
                        teamDirections[id] = "left";
                        count++;
                    }
                    else if (count == 1)
                    {
                        SpawnAt("right", teams[id]);
                        teamDirections[id] = "right";
                        count++;
                    }
                    else
                    {
                        SpawnAt("top", teams[id]);
                        teamDirections[id] = "top";
                    }
                }
                break;

            default:
                break;
        }
    }

    private void SpawnAt(string direction, List<UnitManager> units)
    {
        Vector3 position;
        warriors[units[0].TeamID] = new List<WarriorManager>();
        switch (direction)
        {
            case "bottom":
                position = new Vector3(bottomStart.x, bottomStart.y, 0f);
                foreach (UnitManager unit in units)
                {
                    GameObject warriorObj = Instantiate(warriorPrefab, position, Quaternion.identity);
                    WarriorManager warrior = warriorObj.GetComponent<WarriorManager>();
                    warrior.Init(unit);
                    warriors[units[0].TeamID].Add(warrior);
                    position.x += padding;
                }
                break;

            case "top":
                position = new Vector3(topStart.x, topStart.y, 0f);
                foreach (UnitManager unit in units)
                {
                    GameObject warriorObj = Instantiate(warriorPrefab, position, Quaternion.identity);
                    WarriorManager warrior = warriorObj.GetComponent<WarriorManager>();
                    warrior.Init(unit);
                    warriors[units[0].TeamID].Add(warrior);
                    position.x += padding;
                }
                break;

            case "left":
                position = new Vector3(leftStart.x, leftStart.y, 0f);
                foreach (UnitManager unit in units)
                {
                    GameObject warriorObj = Instantiate(warriorPrefab, position, Quaternion.identity);
                    WarriorManager warrior = warriorObj.GetComponent<WarriorManager>();
                    warrior.Init(unit);
                    warriors[units[0].TeamID].Add(warrior);
                    position.y -= padding;
                }
                break;

            case "right":
                position = new Vector3(rightStart.x, rightStart.y, 0f);
                foreach (UnitManager unit in units)
                {
                    GameObject warriorObj = Instantiate(warriorPrefab, position, Quaternion.identity);
                    WarriorManager warrior = warriorObj.GetComponent<WarriorManager>();
                    warrior.Init(unit);
                    warriors[units[0].TeamID].Add(warrior);
                    position.y -= padding;
                }
                break;

            default:
                break;
        }
    }

    private void DecideActivationTimes()
    {
        foreach (var pair in warriors)
        {
            foreach (WarriorManager warrior in pair.Value)
            {
                float frequency = 1 + 0.15f * warrior.Agility;

                activationTimes[warrior] = 1 / frequency;
                baseActivationTimes[warrior] = 1 / frequency;
            }
        }
    }

    public void FillQueue(int n)
    {
        float minActivationTime = float.PositiveInfinity;
        WarriorManager nextWarrior;

        for (int i = 0; i < n; i++)
        {
            foreach (WarriorManager warrior in activationTimes.Keys)
            {
                if (warrior.IsDead)
                {
                    continue;
                }

                if (activationTimes[warrior] < minActivationTime)
                {
                    nextWarrior = warrior;
                    minActivationTime = activationTimes[warrior];
                }
            }

            List<WarriorManager> equalWarriors = new List<WarriorManager>();

            foreach (WarriorManager warrior in activationTimes.Keys)
            {
                if (warrior.IsDead)
                {
                    continue;
                }

                if (activationTimes[warrior] == minActivationTime)
                {
                    equalWarriors.Add(warrior);
                }
            }

            int roll = Random.Range(0, equalWarriors.Count);
            nextWarrior = equalWarriors[roll];

            order.Enqueue(nextWarrior);
            activationTimes[nextWarrior] += baseActivationTimes[nextWarrior];
            nextWarrior = null;
            minActivationTime = float.PositiveInfinity;
        }
    }

    public string GetTeamDirection(int id)
    {
        return teamDirections[id];
    }

    public void SetAttackMode(AttackMode attackMode)
    {
        mode = attackMode;
    }

    public bool CheckWinnerState()
    {
        int count = 0;
        bool allDead;
        foreach (int id in warriors.Keys)
        {
            allDead = true;
            foreach (WarriorManager warrior in warriors[id])
            {
                if (!warrior.IsDead)
                {
                    allDead = false;
                }
            }

            if (!allDead)
            {
                count++;
            }
        }

        if (count <= 1)
        {
            FinishBattle();
            return true;
        }

        return false;
    }
    
    private void DestroyWarriors()
    {
        foreach (int id in warriors.Keys)
        {
            for (int i = warriors[id].Count - 1; i >= 0; i--)
            {
                Destroy(warriors[id][i].gameObject);
            }
        }

        warriors.Clear();
        activationTimes.Clear();
        baseActivationTimes.Clear();
    }

    public HitType DecideHitType(CombatDirections attackDirection, CombatDirections defenceDirection)
    {
        HitType hitType = HitType.None;
        if (defenceDirection == CombatDirections.Center)
        {
            hitType = HitType.Normal;
        }
        else if (defenceDirection == attackDirection)
        {
            hitType = HitType.Critical;
        }
        else if ((int)defenceDirection <= 2)
        {
            if ((int)attackDirection > 2)
            {
                hitType = HitType.Normal;
            }
            else
            {
                hitType = HitType.Miss;
            }
        }
        else
        {
            if ((int)attackDirection > 2)
            {
                hitType = HitType.Miss;
            }
            else
            {
                hitType = HitType.Normal;
            }
        }

        return hitType;
    }

    public float CalculateDamage(AttackMode attackMode, int armor, float strength, HitType hitType)
    {
        float rawDamage;
        float armorFactor;
        float damage = 0f;

        switch (attackMode)
        {
            case AttackMode.Sword:
                rawDamage = 7f + 0.7f * strength;
                armorFactor = 1f - 0.16f * armor;
                if (hitType == HitType.Normal)
                {
                    damage = rawDamage * armorFactor;
                    break;
                }
                
                damage = rawDamage * 1.2f * armorFactor;
                break;

            case AttackMode.Hammer:
                rawDamage = 0.4f * (7f + 0.7f * strength);
                armorFactor = 1f - 0.16f * armor;
                damage = rawDamage * armorFactor;
                break;
        }

        return damage;
    }
}
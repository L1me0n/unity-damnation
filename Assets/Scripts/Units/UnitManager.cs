using UnityEngine;
using System;

public class UnitManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattlefieldGenerator battlefieldGenerator;
    [SerializeField] private TurnOrchestrator turnOrchestrator;
    [SerializeField] private ZoneManager zoneManager;
    [SerializeField] private EncountersManager encountersManager;
    [SerializeField] private MatchManager matchManager;

    [Header("Unit Data")]
    [SerializeField] private int unitID;
    [SerializeField] private int teamID;
    [SerializeField] private bool isAlive;
    [SerializeField] private string unitName;
    [SerializeField] private GameObject me;

    [Header("Unit Location")]
    [SerializeField] private BuildingNode currentNode;
    [SerializeField] private BuildingNode previousNode;
    [SerializeField] private BuildingNode targetNode;

    [Header("Unit Resistance")]
    [SerializeField] private float maxResistance = 10;
    [SerializeField] private float currentResistance;

    [Header("Unit Strength")]
    [SerializeField] private int maxStrength;
    [SerializeField] private int currentStrength;

    [Header("Unit Agility")]
    [SerializeField] private int maxAgility;
    [SerializeField] private int currentAgility;

    [Header("Unit Intelligence")]
    [SerializeField] private int maxIntelligence;
    [SerializeField] private int currentIntelligence;

    [Header("Unit Armor")]
    [SerializeField] private int maxArmor = 4;
    [SerializeField] private int currentArmor;

    private AITeam aiTeam;

    public string UnitName => unitName;
    public int UnitID => unitID;
    public int TeamID => teamID;
    public BuildingNode CurrentNode => currentNode;
    public BuildingNode TargetNode => targetNode;
    public GameObject Obj => me;
    public AITeam AiTeam => aiTeam;

    public float MaxResistance => maxResistance;
    public float CurrentResistance => currentResistance;

    public int MaxStrength => maxStrength;
    public int CurrentStrength => currentStrength;

    public int MaxAgility => maxAgility;
    public int CurrentAgility => currentAgility;

    public int MaxIntelligence => maxIntelligence;
    public int CurrentIntelligence => currentIntelligence;

    public int MaxArmor => maxArmor;
    public int CurrentArmor => currentArmor;

    public event Action<UnitManager> OnDeath;

    private void OnEnable()
    {
        turnOrchestrator.UnitZoneDamage += CheckNode;
    }

    private void OnDisable()
    {
        turnOrchestrator.UnitZoneDamage -= CheckNode;
    }

    private void Awake()
    {
        if (battlefieldGenerator == null)
        {
            battlefieldGenerator = FindObjectOfType<BattlefieldGenerator>();
        }

        if (turnOrchestrator == null)
        {
            turnOrchestrator = FindObjectOfType<TurnOrchestrator>();
        }

        if (zoneManager == null)
        {
            zoneManager = FindObjectOfType<ZoneManager>();
        }

        if (encountersManager == null)
        {
            encountersManager = FindObjectOfType<EncountersManager>();
        }

        if (matchManager == null)
        {
            matchManager = FindObjectOfType<MatchManager>();
        } 

        currentResistance = maxResistance;
        currentStrength = maxStrength;
        currentAgility = maxAgility;
        currentIntelligence = maxIntelligence;
        currentArmor = maxArmor;

        isAlive = true;
    }

    public void SetCurrentResistance(float resistance)
    {
        currentResistance = resistance;
        if (currentResistance <= 0)
        {
            Die();
        }
    } 
        
    public void SetCurrentStrength(int strength) => 
        currentStrength = strength;
    public void SetCurrentAgility(int agility) => 
        currentAgility = agility;
    public void SetCurrentIntelligence(int intelligence) => 
        currentIntelligence = intelligence;

    public void SetCurrentArmor(int armor) => 
        currentArmor = armor;

    public void SetObject(GameObject obj)
    {
        me = obj;
    }

    public void SetUnitID(int unitID)
    {
        this.unitID = unitID;
    }

    public void SetTeamID(int teamID)
    {
        this.teamID = teamID;
    }

    public void SetAITeam(AITeam aiTeam)
    {
        this.aiTeam = aiTeam;
    }

    public void SetCurrentNode(BuildingNode node)
    {
        if (previousNode != null)
        {
            previousNode.RemoveOccupant(this);
        }

        currentNode = node;
        previousNode = null;
    }

    public void SetTargetNode(BuildingNode node)
    {
        if (node != null)
        {
            targetNode = node;
        }

        if (teamID != 0)
        {
            return;
        }

        if (node == null)
        {
            return;
        }

        BuildingNodePreview targetNodePreview = battlefieldGenerator.Nodes[targetNode];

        if (currentNode != null)
        {
            BuildingNodePreview currentNodePreview = battlefieldGenerator.Nodes[currentNode];

            currentNodePreview.TempRemove(this);
        }
        
        targetNodePreview.PreviewMove(this);
    }
    public void CancelTargetNode(BuildingNode node)
    {
        targetNode = null;

        BuildingNodePreview targetNodePreview = battlefieldGenerator.Nodes[node];
        BuildingNodePreview currentNodePreview = battlefieldGenerator.Nodes[currentNode];

        targetNodePreview.RemovePreview(this);
        currentNodePreview.MoveUnitHere(this);
    }

    private void ConfirmTargetAfterDeployment(BuildingNode node)
    {
        BuildingNodePreview nodePreview = battlefieldGenerator.Nodes[node];
        nodePreview.HandleDeployment(this);
    }

    public void Move(BuildingNode node = null)
    {
        node = node == null ? targetNode : node;

        BuildingNodePreview targetNodePreview;

        if (teamID != 0)
        {
            MoveAI(node);
            return;
        }

        if (currentNode == null)
        {
            ConfirmTargetAfterDeployment(node);
            targetNodePreview = battlefieldGenerator.Nodes[targetNode];
            targetNodePreview.RemovePreview(this);
            targetNode = null;
            return;    
        }

        if (targetNode == null)
        {
            return;
        }

        BuildingNodePreview currentNodePreview = battlefieldGenerator.Nodes[currentNode];

        currentNodePreview.SetOriginal(false);

        targetNodePreview = battlefieldGenerator.Nodes[targetNode];

        targetNodePreview.RemovePreview(this);
        targetNodePreview.MoveUnitHere(this);

        previousNode = currentNode;
        SetCurrentNode(targetNode);
        targetNode = null;
    }

    private void MoveAI(BuildingNode node = null)
    {
        node = node == null ? targetNode : node;

        if (currentNode == null)
        {
            matchManager.MoveAIUnit(this, aiTeam, node);
            targetNode = null;
            return;
        }

        if (targetNode == null)
        {
            return;
        }

        previousNode = currentNode;

        matchManager.MoveAIUnit(this, aiTeam, targetNode);

        Debug.Log($"AI Team {teamID} moved to a node at col: {targetNode.Column}, row: {targetNode.Row}.");

        targetNode = null;
    }

    private void CheckNode(int turn)
    {
        BuildingNodePreview currentNodePreview = battlefieldGenerator.Nodes[currentNode];

        NodeSafety nodeSafety = currentNodePreview.gameObject.GetComponent<NodeSafety>();

        if (!nodeSafety.IsSafe)
        {
            Debug.Log($"taking {zoneManager.ZoneDamage} damage from team {teamID}");
            SetCurrentResistance(currentResistance-zoneManager.ZoneDamage);
        }
    }

    public void Die()
    {
        if (!isAlive)
        {
            return;
        }
        
        isAlive = false;

        if (currentNode != null)
        {
            BuildingNodePreview currentNodePreview = battlefieldGenerator.Nodes[currentNode];

            currentNodePreview.RemoveUnit(this);
            currentNode.RemoveOccupant(this);
        }

        Debug.Log("Unit is dead");

        OnDeath?.Invoke(this);

        Destroy(gameObject);
    }
}

using UnityEngine;
using System.Collections.Generic;
using System;
using Random = UnityEngine.Random;

public class EncountersManager : MonoBehaviour
{
    public class Encounter
    {
        public Dictionary<int, List<UnitManager>> teams = new Dictionary<int, List<UnitManager>>();
        public BuildingNode node;

        public void Init(UnitManager unit, BuildingNode buildingNode)
        {
            teams[unit.TeamID] = new List<UnitManager>();
            teams[unit.TeamID].Add(unit);

            node = buildingNode;
        }
        
        public void AddInfo(UnitManager unit)
        {
            if (!teams.ContainsKey(unit.TeamID))
            {
                teams[unit.TeamID] = new List<UnitManager>();
                teams[unit.TeamID].Add(unit);
            }
            else
            {
                teams[unit.TeamID].Add(unit);
            }
        }
    }

    [Header("References")]
    [SerializeField] private TurnOrchestrator turnOrchestrator;
    [SerializeField] private MatchManager matchManager;
    [SerializeField] private BattleManager battleManager;

    Queue<Encounter> encounters = new Queue<Encounter>();
    Dictionary<BuildingNode, Encounter> encounterNodes = new Dictionary<BuildingNode, Encounter>();

    private int currentTurn;

    public bool IsQueueEmpty => encounters.Count == 0;

    public event Action<int> OnEncountersResolved;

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

        if (battleManager == null)
        {
            battleManager = FindAnyObjectByType<BattleManager>();
        }
    }

    public void RegisterEncounter(UnitManager unit, BuildingNode node)
    {
        if (encounterNodes.ContainsKey(node))
        {
            Encounter encounter = encounterNodes[node];

            encounter.AddInfo(unit);
        }
        else
        {
            Encounter encounter = new Encounter();

            encounter.Init(
                unit,
                node
            );

            encounters.Enqueue(encounter);
            encounterNodes[node] = encounter;
        }
    }

    public void ResolveEncounters(int turn)
    {
        currentTurn = turn;

        if (encounters.Count <= 0)
        {
            OnEncountersResolved?.Invoke(turn);
            return;
        }

        NextEncounter();
    }

    public void NextEncounter()
    {
        if (encounters.Count <= 0)
        {
            OnEncountersResolved?.Invoke(currentTurn);
            return;
        }

        Encounter currentEncounter = encounters.Dequeue();
        encounterNodes.Remove(currentEncounter.node);
        if (!currentEncounter.teams.ContainsKey(0))
        {
            List<int> teamIds = new List<int>();
            foreach (int id in currentEncounter.teams.Keys)
            {
                teamIds.Add(id);
            }

            int roll = Random.Range(0, teamIds.Count);

            int winnerTeam = teamIds[roll];

            List<int> loserTeams = new List<int>();

            foreach (int team in teamIds)
            {
                if (team == winnerTeam)
                {
                    continue;
                }

                loserTeams.Add(team);
            }

            matchManager.MoveWinner(currentEncounter.node, winnerTeam, loserTeams);

            NextEncounter();
        }
        else
        {
            battleManager.EnterBattle(currentEncounter.teams, currentTurn);
        }
    }
}

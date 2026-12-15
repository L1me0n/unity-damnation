using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class OrderRoulette : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform content;
    [SerializeField] private GameObject orderCardPrefab;
    [SerializeField] private BattleManager battleManager;

    private List<OrderCard> cards = new List<OrderCard>();
    private Queue<WarriorManager> order = new Queue<WarriorManager>();
    private List<WarriorManager> visibleOrder = new List<WarriorManager>();

    private WarriorManager activeWarrior;

    private int n;

    public WarriorManager ActiveWarrior => activeWarrior;

    private void Awake()
    {
        if (battleManager == null)
        {
            battleManager = FindAnyObjectByType<BattleManager>();
        }
    }

    public void StartRoulette(Queue<WarriorManager> warriors, int n)
    {
        order = warriors;

        WarriorManager warrior;

        for (int i = 0; i < 2*n+1; i++)
        {
            this.n = n;

            if (i < n)
            {
                GameObject dummy = Instantiate(orderCardPrefab, content);
                OrderCard dummyCard = dummy.GetComponent<OrderCard>();
                dummyCard.MakeDummy();
                cards.Add(dummyCard);
                continue;
            }

            if (!order.TryDequeue(out warrior))
            {
                throw new System.Exception("Queue is empty!");
            }

            if (i == n)
            {
                activeWarrior = warrior;
            }

            visibleOrder.Add(warrior);

            GameObject cardObj = Instantiate(orderCardPrefab, content);
            OrderCard card = cardObj.GetComponent<OrderCard>();
            card.Init(warrior.Name, warrior.TeamId);
            cards.Add(card);
        }
    }

    public void SpinRoulette()
    {
        CheckRoulette();
        FillRoulette();

        WarriorManager warrior;
        do
        {
            battleManager.FillQueue(1);

            if (!order.TryDequeue(out warrior))
            {
                throw new System.Exception("Queue is empty!");
            }
        }
        while (warrior.IsDead);

        visibleOrder.RemoveAt(0);

        Destroy(cards[0].gameObject);

        cards.RemoveAt(0);

        visibleOrder.Add(warrior);

        activeWarrior = visibleOrder[0];

        GameObject cardObj = Instantiate(orderCardPrefab, content);
        OrderCard card = cardObj.GetComponent<OrderCard>();
        card.Init(warrior.Name, warrior.TeamId);
        cards.Add(card);

        battleManager.ShowInfo();
    }

    private void CheckRoulette()
    {
        for (int i = visibleOrder.Count - 1; i >= 0; i--)
        {
            if (visibleOrder[i].IsDead)
            {
                visibleOrder.RemoveAt(i);
                Destroy(cards[i + n].gameObject);

                cards.RemoveAt(i + n);
            }
        }
    }

    private void FillRoulette()
    {
        WarriorManager warrior;
        while (visibleOrder.Count < n + 1)
        {
            do
            {
                battleManager.FillQueue(1);

                if (!order.TryDequeue(out warrior))
                {
                    throw new System.Exception("Queue is empty!");
                }
            }
            while (warrior.IsDead);

            visibleOrder.Add(warrior);

            GameObject cardObj = Instantiate(orderCardPrefab, content);
            OrderCard card = cardObj.GetComponent<OrderCard>();
            card.Init(warrior.Name, warrior.TeamId);
            cards.Add(card);
        }
    }

    public void StopRoulette()
    {
        for (int i = cards.Count - 1; i >= 0; i--)
        {
           Destroy(cards[i].gameObject);

            cards.RemoveAt(i);
        }

        visibleOrder.Clear();

        order.Clear();

        activeWarrior = null;
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarriorManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image healthFillBar;
    [SerializeField] private MatchManager matchManager;

    private UnitManager me;

    private int warriorId;
    private string warriorName;
    private int teamId;

    private float maxResistance;
    private float resistance;
    private float maxStrength;
    private float strength;
    private float maxAgility;
    private float agility;
    private int maxArmor;
    private int armor;
    private bool isDead = false;
    private bool armorNotRemoved = false;

    private SpriteRenderer head;
    private SpriteRenderer body;
    private SpriteRenderer background;

    public int Id => warriorId;
    public string Name => warriorName;
    public int TeamId => teamId;
    public float Strength => strength;
    public int Armor => armor;
    public float Agility => agility;
    public bool IsDead => isDead;
    public bool ArmorNotRemoved => armorNotRemoved;

    public event Action OnDeath;

    private void Awake()
    {
        if (matchManager == null)
        {
            matchManager = FindAnyObjectByType<MatchManager>();
        }

        background = transform.Find("Background").GetComponent<SpriteRenderer>();
        head = transform.Find("Head").GetComponent<SpriteRenderer>();
        body = transform.Find("Body").GetComponent<SpriteRenderer>();
    }

    public void Init(UnitManager unit)
    {
        this.me = unit;
        this.warriorId = unit.UnitID;
        this.warriorName = unit.UnitName;
        this.teamId = unit.TeamID;
        this.maxResistance = unit.MaxResistance;
        this.resistance = unit.CurrentResistance;
        this.maxStrength = unit.MaxStrength;
        this.strength = unit.CurrentStrength;
        this.maxAgility = unit.MaxAgility;
        this.agility = unit.CurrentAgility;
        this.maxArmor = unit.MaxArmor;
        this.armor = unit.CurrentArmor;

        switch (teamId)
        {
            case 0:
                head.color = matchManager.Team0;
                body.color = matchManager.Team0;
                break;
            
            case 1:
                head.color = matchManager.Team1;
                body.color = matchManager.Team1;
                break;

            case 2:
                head.color = matchManager.Team2;
                body.color = matchManager.Team2;
                break;

            case 3:
                head.color = matchManager.Team3;
                body.color = matchManager.Team3;
                break;
        }

        nameText.text = warriorName;
        background.gameObject.SetActive(false);
        UpdateFillBar();
    }

    public void ApplyDamage(float amount)
    {
        resistance -= amount;

        resistance = Mathf.Max(0f, resistance);

        UpdateFillBar();

        if (resistance <= 0f && !isDead)
        {
            Die();
        }
    }

    public void RemoveArmorPip()
    {
        if (armor == 0)
        {
            armorNotRemoved = true;
            return;
        }

        armor -= 1;

        armor = Math.Max(armor, 0);
    }

    private void UpdateFillBar()
    {
        healthFillBar.fillAmount = resistance / maxResistance;
    }

    public void ApplyResults()
    {
        me.SetCurrentResistance(resistance);
        me.SetCurrentStrength(Mathf.CeilToInt(strength));
        me.SetCurrentAgility(Mathf.CeilToInt(agility));
        me.SetCurrentArmor(armor);
    }

    public void ShowBackground()
    {
        background.gameObject.SetActive(true);
    }

    public void HideBackground()
    {
        background.gameObject.SetActive(false);
    }

    private void Die()
    {
        isDead = true;
        OnDeath?.Invoke();
    }
}

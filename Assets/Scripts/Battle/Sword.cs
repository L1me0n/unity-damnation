using System;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OrderRoulette orderRoulette;
    [SerializeField] private WarriorInteraction warriorInteraction;
    [SerializeField] private MobileCameraController2D cameraController;
    [SerializeField] private BattleHUD battleHUD;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private AIWarrior aiWarrior;
    [SerializeField] private HitEffect hitEffect;

    private WarriorManager target = null;
    private WarriorManager attacker = null;

    private bool isTargetDead = false;

    private AttackState state = AttackState.None;

    private CombatDirections defenceDirection = CombatDirections.None;
    private CombatDirections attackDirection = CombatDirections.None;

    private HitType hitType = HitType.None;

    private float damage;
    private int criticalCounter = 0;

    public event Action<HitType, WarriorManager, float, CombatDirections, AttackMode> OnHitResolved;

    private void OnEnable()
    {
        warriorInteraction.OnWarriorTapped += SetTarget;
        hitEffect.OnEffectResolved += StopAttack;
    }

    private void OnDisable()
    {
        warriorInteraction.OnWarriorTapped -= SetTarget;
        hitEffect.OnEffectResolved -= StopAttack;
    }

    private void Awake()
    {
        if (orderRoulette == null)
        {
            orderRoulette = FindAnyObjectByType<OrderRoulette>();
        }

        if (warriorInteraction == null)
        {
            warriorInteraction = FindAnyObjectByType<WarriorInteraction>();
        }

        if (cameraController == null)
        {
            cameraController = FindAnyObjectByType<MobileCameraController2D>();
        }

        if (battleHUD == null)
        {
            battleHUD = FindAnyObjectByType<BattleHUD>();
        }

        if (battleManager == null)
        {
            battleManager = FindAnyObjectByType<BattleManager>();
        }

        if (aiWarrior == null)
        {
            aiWarrior = FindAnyObjectByType<AIWarrior>();
        }

        if (hitEffect == null)
        {
            hitEffect = FindAnyObjectByType<HitEffect>();
        }
    }

    public void StartAttack()
    {
        if (state != AttackState.None || battleManager.Mode != AttackMode.None)
        {
            return;
        }

        attacker = orderRoulette.ActiveWarrior;

        state = AttackState.ChoosingTarget;

        battleHUD.ShowAttackTargetMessage();

        battleManager.SetAttackMode(AttackMode.Sword);
    }

    public void SetTarget(WarriorManager warrior)
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        if (state != AttackState.ChoosingTarget || warrior.TeamId == 0)
        {
            return;
        }

        target = warrior;

        target.OnDeath += OnTargetDeath;

        battleHUD.HideOverview();

        battleHUD.ShowAttack(AttackMode.Sword, battleManager.GetTeamDirection(warrior.TeamId));

        cameraController.EnterTargetView(warrior);

        state = AttackState.Deciding;
    }

    public void Cancel()
    {
        if (battleManager.Mode != AttackMode.Sword || criticalCounter > 0)
        {
            return;
        }

        if (state == AttackState.Deciding)
        {
            target.OnDeath -= OnTargetDeath;

            target = null;

            isTargetDead = false;

            defenceDirection = CombatDirections.None;
            attackDirection = CombatDirections.None;

            battleHUD.HideAttack();

            battleHUD.ShowInfo();

            battleHUD.ResetCount();

            battleHUD.ShowAttackTargetMessage();

            cameraController.EnterBattleView();

            criticalCounter = 0;

            state = AttackState.ChoosingTarget;
        }
        else if (state == AttackState.ChoosingTarget)
        {
            attacker = null;

            state = AttackState.None;

            battleManager.SetAttackMode(AttackMode.None);

            battleHUD.ShowOverview();
        }
    }

    public void SetAttackDirection(CombatDirections direction)
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        if (state != AttackState.Deciding)
        {
            return;
        }

        attackDirection = direction;

        defenceDirection = aiWarrior.Defend(AttackMode.Sword);

        SetDefenceDirection(defenceDirection);
    }

    public void SetDefenceDirection(CombatDirections direction)
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        if (state != AttackState.Deciding)
        {
            return;
        }

        defenceDirection = direction;

        TryBeginResolving();
    }

    private void TryBeginResolving()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        if (defenceDirection == CombatDirections.None || attackDirection == CombatDirections.None || state == AttackState.Resolving)
        {
            return;
        }

        state = AttackState.Resolving;

        if (defenceDirection == CombatDirections.None || attackDirection == CombatDirections.None)
        {
            return;
        }

        hitType = battleManager.DecideHitType(attackDirection, defenceDirection);

        ResolveHitType();
    }

    private void ResolveHitType()
    {
        switch (hitType)
        {
            case HitType.Miss:
                OnHitResolved?.Invoke(HitType.Miss, target, 0f, defenceDirection, AttackMode.Sword);
                break;

            case HitType.Normal:
                ApplyDamage();
                break;

            case HitType.Critical:
                ApplyDamage();
                break;

            default:
                break;
        }
    }

    private void ApplyDamage()
    {
        damage = battleManager.CalculateDamage(AttackMode.Sword, target.Armor, attacker.Strength, hitType);
        if (hitType == HitType.Normal)
        {
            target.ApplyDamage(damage);
            OnHitResolved?.Invoke(hitType, target, damage, defenceDirection, AttackMode.Sword);
            return;
        }
        
        target.ApplyDamage(damage);
        OnHitResolved?.Invoke(hitType, target, damage, defenceDirection, AttackMode.Sword);
        criticalCounter++;
        battleHUD.ShowCount();
    }

    private void StopAttack()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        if (hitType == HitType.Critical && !(criticalCounter >= battleManager.CriticalLimit) && !isTargetDead)
        {
            state = AttackState.Deciding;
            hitType = HitType.None;
            battleHUD.HideCancel();
            return;
        }

        target.OnDeath -= OnTargetDeath;

        if (isTargetDead)
        {
            target.gameObject.SetActive(false);
        }

        target = null;
        attacker = null;

        isTargetDead = false;

        state = AttackState.None;

        defenceDirection = CombatDirections.None;
        attackDirection = CombatDirections.None;

        hitType = HitType.None;

        criticalCounter = 0;

        battleHUD.HideAttack();

        battleHUD.ResetCount();

        battleHUD.ShowCancel();

        cameraController.EnterBattleView();

        battleManager.SetAttackMode(AttackMode.None);

        bool isWinnerResolved = battleManager.CheckWinnerState();

        if (isWinnerResolved) 
        {
            return;
        }
        
        orderRoulette.SpinRoulette();
    }

    public void Up()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Up);
    }

    public void Down()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Down);
    }

    public void Left()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Left);
    }

    public void Right()
    {
        if (battleManager.Mode != AttackMode.Sword)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Right);
    }

    private void OnTargetDeath()
    {
        isTargetDead = true;
    }
}

using System;
using UnityEngine;

public class Hammer : MonoBehaviour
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

        battleManager.SetAttackMode(AttackMode.Hammer);
    }

    public void SetTarget(WarriorManager warrior)
    {
        if (battleManager.Mode != AttackMode.Hammer)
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

        battleHUD.ShowAttack(AttackMode.Hammer, battleManager.GetTeamDirection(warrior.TeamId));

        cameraController.EnterTargetView(warrior);

        state = AttackState.Deciding;
    }

    public void Cancel()
    {
        if (battleManager.Mode != AttackMode.Hammer)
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

            battleHUD.ShowAttackTargetMessage();

            cameraController.EnterBattleView();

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
        if (battleManager.Mode != AttackMode.Hammer)
        {
            return;
        }

        if (state != AttackState.Deciding)
        {
            return;
        }

        attackDirection = direction;

        defenceDirection = aiWarrior.Defend(AttackMode.Hammer);

        SetDefenceDirection(defenceDirection);
    }

    public void SetDefenceDirection(CombatDirections direction)
    {
        if (battleManager.Mode != AttackMode.Hammer)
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
        if (battleManager.Mode != AttackMode.Hammer)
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

        hitType = DecideHitType(attackDirection, defenceDirection);

        ResolveHitType();
    }

    private HitType DecideHitType(CombatDirections attackDirection, CombatDirections defenceDirection)
    {
        if ((int)attackDirection == (int)defenceDirection)
        {
            return HitType.Normal;
        }
        else
        {
            return HitType.Miss;
        }
    }

    private void ResolveHitType()
    {
        switch (hitType)
        {
            case HitType.Miss:
                OnHitResolved?.Invoke(HitType.Miss, target, 0f, defenceDirection, AttackMode.Hammer);
                break;

            case HitType.Normal:
                ApplyDamage();
                break;

            default:
                break;
        }
    }

    private void ApplyDamage()
    {
        damage = battleManager.CalculateDamage(AttackMode.Hammer, target.Armor, attacker.Strength, hitType);
        target.ApplyDamage(damage);
        target.RemoveArmorPip();
        OnHitResolved?.Invoke(hitType, target, damage, defenceDirection, AttackMode.Hammer);
    }

    private void StopAttack()
    {
        if (battleManager.Mode != AttackMode.Hammer)
        {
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

        battleHUD.HideAttack();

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

    public void Left()
    {
        if (battleManager.Mode != AttackMode.Hammer)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Left);
    }

    public void Right()
    {
        if (battleManager.Mode != AttackMode.Hammer)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Right);
    }

    public void Center()
    {
        if (battleManager.Mode != AttackMode.Hammer)
        {
            return;
        }

        SetAttackDirection(CombatDirections.Center);
    }

    private void OnTargetDeath()
    {
        isTargetDead = true;
    }
}

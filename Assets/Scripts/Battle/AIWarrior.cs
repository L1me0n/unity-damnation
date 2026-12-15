using UnityEngine;
using Random = UnityEngine.Random;
using System.Collections.Generic;
using System;

public class AIWarrior : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattleHUD battleHUD;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private HitEffect hitEffect;
    [SerializeField] private OrderRoulette orderRoulette;

    private bool isAttacking = false;
    private WarriorManager target;
    private WarriorManager attacker;
    private float damage;
    private HitType hitType;
    private bool isTargetDead = false;
    private int criticalCounter = 0;
    private AttackState state = AttackState.None;
    private CombatDirections attackDirection = CombatDirections.None;
    private CombatDirections defenceDirection = CombatDirections.None;

    private AttackMode mode;

    public event Action<HitType, WarriorManager, float, CombatDirections, AttackMode> OnHitResolved;

    private void OnEnable()
    {
        hitEffect.OnEffectResolved += StopAttack;
    }

    private void OnDisable()
    {
        hitEffect.OnEffectResolved -= StopAttack;
    }

    private void Awake()
    {
        if (battleHUD == null)
        {
            battleHUD = FindAnyObjectByType<BattleHUD>();
        }

        if (battleManager == null)
        {
            battleManager = FindAnyObjectByType<BattleManager>();
        }

        if (hitEffect == null)
        {
            hitEffect = FindAnyObjectByType<HitEffect>();
        }

        if (orderRoulette == null)
        {
            orderRoulette = FindAnyObjectByType<OrderRoulette>();
        }
    }

    public CombatDirections Defend(AttackMode mode)
    {
        CombatDirections defenceDirection = CombatDirections.None;
        int roll = -1;
        switch (mode)
        {
            case AttackMode.Sword:
                roll = Random.Range(1, 6);
                defenceDirection = (CombatDirections)roll;
                break;

            case AttackMode.Hammer:
                roll = Random.Range(3, 6);
                defenceDirection = (CombatDirections)roll;
                break;

            default:
                break;
        }

        return defenceDirection;
    }

    public void Attack(Dictionary<int, List<WarriorManager>> warriors, WarriorManager attacker)
    {
        isAttacking = true;
        this.attacker = attacker;
        state = AttackState.ChoosingTarget;
        battleHUD.HideCancel();

        AttackMode attackMode = (AttackMode)Random.Range(1, 3);
        mode = attackMode;

        List<WarriorManager> possibleTargets = new List<WarriorManager>();

        foreach (int id in warriors.Keys)
        {
            if (id == attacker.TeamId)
            {
                continue;
            }

            foreach (WarriorManager warrior in warriors[id])
            {
                if (warrior.IsDead)
                {
                    continue;
                }

                possibleTargets.Add(warrior);    
            }
        }

        // TODO: enhance selection logic: choose lower health enemies
        int roll = Random.Range(0, possibleTargets.Count);

        target = possibleTargets[roll];

        target.ShowBackground();

        target.OnDeath += OnTargetDeath;

        state = AttackState.Deciding;

        bool isPlayer = target.TeamId == 0;

        if (isPlayer)
        {
            battleHUD.ShowDefense(mode);
        }
        else
        {
            SetDefenseDirection(Defend(mode));
        }
    }

    private void SetDefenseDirection(CombatDirections defenceDirection)
    {
        if (!isAttacking)
        {
            return;
        }

        if (state != AttackState.Deciding)
        {
            return;
        }

        this.defenceDirection = defenceDirection;

        int roll = -1;

        switch (mode)
        {
            case AttackMode.Sword:
                roll = Random.Range(1, 5);
                attackDirection = (CombatDirections)roll;
                hitType = battleManager.DecideHitType(attackDirection, defenceDirection);
                state = AttackState.Resolving;
                ResolveHitType(attackDirection);
                break;

            case AttackMode.Hammer:
                roll = Random.Range(3, 6);
                attackDirection = (CombatDirections)roll;
                hitType = DecideHitType(attackDirection, defenceDirection);
                state = AttackState.Resolving;
                ResolveHitType(attackDirection);
                break;
        }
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

    private void ResolveHitType(CombatDirections attackDirection)
    {
        if (!isAttacking)
        {
            return;
        }
        
        if (state != AttackState.Resolving)
        {
            return;
        }

        switch (hitType)
        {
            case HitType.Miss:
                OnHitResolved?.Invoke(hitType, target, 0f, attackDirection, mode);
                break;

            case HitType.Normal:
                ApplyDamage(attackDirection);
                break;

            case HitType.Critical:
                ApplyDamage(attackDirection);
                break;

            default:
                break;
        }
    }

    private void ApplyDamage(CombatDirections attackDirection)
    {
        if (!isAttacking)
        {
            return;
        }

        if (state != AttackState.Resolving)
        {
            return;
        }
        float damage = 0f;

        switch (mode)
        {
            case AttackMode.Sword:
                damage = battleManager.CalculateDamage(AttackMode.Sword, target.Armor, attacker.Strength, hitType);
                if (hitType == HitType.Normal)
                {
                    target.ApplyDamage(damage);
                    OnHitResolved?.Invoke(hitType, target, damage, attackDirection, AttackMode.Sword);
                    return;
                }
                
                target.ApplyDamage(damage);
                OnHitResolved?.Invoke(hitType, target, damage, attackDirection, AttackMode.Sword);
                criticalCounter++;
                battleHUD.ShowCount();
                break;

            case AttackMode.Hammer:
                damage = battleManager.CalculateDamage(AttackMode.Hammer, target.Armor, attacker.Strength, hitType);
                target.ApplyDamage(damage);
                target.RemoveArmorPip();
                OnHitResolved?.Invoke(hitType, target, damage, defenceDirection, AttackMode.Hammer);
                break;
        }
    }

    private void StopAttack()
    {
        if (!isAttacking)
        {
            return;
        }

        if (mode == AttackMode.Sword && hitType == HitType.Critical && !(criticalCounter >= battleManager.CriticalLimit) && !isTargetDead)
        {
            hitType = HitType.None;
            state = AttackState.Deciding;

            if (target.TeamId != 0)
            {
                SetDefenseDirection(Defend(mode));
            }

            return;
        }

        target.OnDeath -= OnTargetDeath;

        if (isTargetDead)
        {
            target.gameObject.SetActive(false);
        }

        isAttacking = false;

        target.HideBackground();

        target = null;
        attacker = null;

        isTargetDead = false;

        state = AttackState.None;

        hitType = HitType.None;

        mode = AttackMode.None;

        attackDirection = CombatDirections.None;
        defenceDirection = CombatDirections.None;

        criticalCounter = 0;

        battleHUD.HideDefense();

        battleHUD.ResetCount();

        battleHUD.ShowCancel();

        battleManager.SetAttackMode(AttackMode.None);

        bool isWinnerResolved = battleManager.CheckWinnerState();

        if (isWinnerResolved) 
        {
            return;
        }
        
        orderRoulette.SpinRoulette();
    }

    public void PlayerUp()
    {
        if (!isAttacking || state != AttackState.Deciding)
        {
            return;
        }

        SetDefenseDirection(CombatDirections.Up);
    }

    public void PlayerDown()
    {
        if (!isAttacking || state != AttackState.Deciding)
        {
            return;
        }

        SetDefenseDirection(CombatDirections.Down);
    }

    public void PlayerLeft()
    {
        if (!isAttacking || state != AttackState.Deciding)
        {
            return;
        }

        SetDefenseDirection(CombatDirections.Left);
    }

    public void PlayerRight()
    {
        if (!isAttacking || state != AttackState.Deciding)
        {
            return;
        }

        SetDefenseDirection(CombatDirections.Right);
    }

    public void PlayerCenter()
    {
        if (!isAttacking || state != AttackState.Deciding)
        {
            return;
        }

        SetDefenseDirection(CombatDirections.Center);
    }

    private void OnTargetDeath()
    {
        isTargetDead = true;
    }
}

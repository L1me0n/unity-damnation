using UnityEngine;
using System;

public class WarriorInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TapOrchestrator tapOrchestrator;
    [SerializeField] private LayerMask warriorLayerMask;
    [SerializeField] private Camera mainCamera;

    public event Action<WarriorManager> OnWarriorTapped;

    private void OnEnable()
    {
        tapOrchestrator.CheckWarriorTap += HandleTap;
    }

    private void OnDisable()
    {
        tapOrchestrator.CheckWarriorTap -= HandleTap;
    }

    private void Awake()
    {
        if (tapOrchestrator == null)
        {
            tapOrchestrator = FindAnyObjectByType<TapOrchestrator>();
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void HandleTap(Vector2 touchPosition)
    {
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(touchPosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition, warriorLayerMask);

        if (hit == null)
        {
            return;
        }

        WarriorManager warriorManager = hit.GetComponent<WarriorManager>();

        if (warriorManager == null)
        {
            return;
        }

        OnWarriorTapped?.Invoke(warriorManager);
    }
}

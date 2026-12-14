using GameCreator.Runtime.Characters;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class CoinPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int points = 1;

    private Renderer[] renderers;
    private bool[] rendererDefaults;
    private Collider[] colliders;
    private bool[] colliderDefaults;
    private bool collected;

    private void Awake()
    {
        CacheComponents();

        if (!GetComponent<Collider>().isTrigger)
        {
            Debug.LogError("CoinPickup requires its Collider to have Is Trigger enabled.", this);
        }
    }

    private void OnEnable()
    {
        if (renderers != null)
        {
            ResetPickup();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        Character character = other.GetComponentInParent<Character>();
        if (character == null || !character.IsPlayer) return;

        RunnerScore score = character.GetComponent<RunnerScore>();
        if (score == null)
        {
            Debug.LogError("Add RunnerScore to the Game Creator player Character before collecting coins.", character);
            return;
        }

        if (points <= 0)
        {
            Debug.LogError("CoinPickup points must be greater than zero.", this);
            return;
        }

        score.CollectCoin(points);
        collected = true;
        SetPickupVisible(false);
    }

    public void ResetPickup()
    {
        if (renderers == null) CacheComponents();

        collected = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            renderers[i].enabled = rendererDefaults[i];
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] == null) continue;

            colliders[i].enabled = colliderDefaults[i];
        }
    }

    private void CacheComponents()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        rendererDefaults = new bool[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            rendererDefaults[i] = renderers[i].enabled;
        }

        colliders = GetComponentsInChildren<Collider>(true);
        colliderDefaults = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++)
        {
            colliderDefaults[i] = colliders[i].enabled;
        }
    }

    private void SetPickupVisible(bool visible)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;

            renderers[i].enabled = visible && rendererDefaults[i];
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] == null) continue;

            colliders[i].enabled = visible && colliderDefaults[i];
        }
    }
}

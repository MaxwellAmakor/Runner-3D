using GameCreator.Runtime.Characters;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class RunnerHazard : MonoBehaviour
{
    private bool sceneReloadRequested;

    private void Awake()
    {
        if (!GetComponent<Collider>().isTrigger)
        {
            Debug.LogError("RunnerHazard requires its Collider to have Is Trigger enabled.", this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (sceneReloadRequested) return;

        Character character = other.GetComponentInParent<Character>();
        if (character == null || !character.IsPlayer) return;

        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex < 0)
        {
            Debug.LogError("The active scene must be included in Build Settings for RunnerHazard to restart it.", this);
            return;
        }

        sceneReloadRequested = true;
        SceneManager.LoadScene(activeScene.buildIndex);
    }
}

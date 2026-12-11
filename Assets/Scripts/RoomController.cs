using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField] private GameObject exit;
    [SerializeField] private BossController boss;
    [SerializeField] private bool advanceWhenCleared;

    private bool cleared;
    public bool IsCleared => cleared;

    private void Start()
    {
        if (exit != null) exit.SetActive(false);
        else Debug.LogWarning($"{name}: RoomController exit is not assigned.");
        const string prefix = "Level ";
        string scene = gameObject.scene.name;
        if (scene.StartsWith(prefix, System.StringComparison.Ordinal)
            && int.TryParse(scene.Substring(prefix.Length), out int stage) && stage >= 1 && stage <= 9)
        {
            var hero = FindFirstObjectByType<HeroHealth>();
            gameObject.AddComponent<ApexArenaLook>().Install(stage, hero, exit, boss);
            gameObject.AddComponent<ApexRunHud>().Install(this, stage, hero, exit, boss);
        }
    }

    private void Update()
    {
        if (cleared || exit == null) return;
        if (boss != null && !boss.IsDefeated) return;
        if (FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length > 0) return;

        cleared = true;
        if (advanceWhenCleared && exit.TryGetComponent(out LevelExit destination))
            StartCoroutine(FinishAfterBeat(destination));
        else
            exit.SetActive(true);
    }

    private IEnumerator FinishAfterBeat(LevelExit destination)
    {
        yield return new WaitForSeconds(0.65f);
        destination.LoadNextScene();
    }
}

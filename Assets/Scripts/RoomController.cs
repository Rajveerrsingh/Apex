using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [SerializeField] private GameObject exit;
    [SerializeField] private BossController boss;
    [SerializeField] private bool advanceWhenCleared;

    private bool cleared;

    private void Start()
    {
        if (exit != null) exit.SetActive(false);
        else Debug.LogWarning($"{name}: RoomController exit is not assigned.");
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

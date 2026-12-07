using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    private bool loading;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) LoadNextScene();
    }

    public void LoadNextScene()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(nextSceneName);
    }
}

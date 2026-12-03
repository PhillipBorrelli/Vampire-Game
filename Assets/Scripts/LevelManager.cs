using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] TMP_Text zombieCounterText;
    [SerializeField] GameObject coffinExit;

    int zombiesRemaining;

    void Start()
    {
        zombiesRemaining = FindObjectsOfType<EnemyHealth>().Length;

        coffinExit.SetActive(false);

        UpdateCounter();
    }

    public void ZombieDefeated()
    {
        zombiesRemaining--;
        UpdateCounter();

        if (zombiesRemaining <= 0)
        {
            coffinExit.SetActive(true);
            zombieCounterText.text = "Level Clear! Find the exit!";
        }
    }

    void UpdateCounter()
    {
        zombieCounterText.text = "Zombies Remaining: " + zombiesRemaining;
    }

    public void LoadLevel1()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
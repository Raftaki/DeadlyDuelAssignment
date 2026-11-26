using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RobotEnemy : MonoBehaviour
{
    public Animator enemyAnimController;
    public int enemyHealth = 100;
    public TextMeshProUGUI enemyHealthText;
    public GameObject gameOverPanel;

    void Start()
    {

    }

    void Update()
    {
        if (enemyHealth <= 0)
        {
            Death();
        }
    }
    public void Death()
    {
        enemyAnimController.SetBool("Death", true);
        gameOverPanel.SetActive(true);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Animator playerAnimController;
    public int playerHealth = 60;
    public RobotEnemy enemy;
    public TextMeshProUGUI playerHealthText;
    public GameObject hitEffect1;
    public GameObject hitEffect2;
    public Image healthBar;

    void Start()
    {

    }

    void Update()
    {

    }

    public void GetAttack1() //deals big damage to the enemy
    {
        playerAnimController.SetTrigger("Attack1");
        enemy.enemyAnimController.SetTrigger("Hurt");
        enemy.enemyHealth -= 20;
        enemy.enemyHealthText.text = "Health: " + enemy.enemyHealth.ToString();
        hitEffect1.SetActive(true);
        healthBar.fillAmount = (float)enemy.enemyHealth / 100f;
    }

    public void GetAttack2() //deals small damage to the enemy but heals the player a little
    {
        playerAnimController.SetTrigger("Attack2");
        enemy.enemyAnimController.SetTrigger("Hurt");
        enemy.enemyHealth -= 10;
        playerHealth += 7;
        enemy.enemyHealthText.text = "Health: " + enemy.enemyHealth.ToString();
        playerHealthText.text = "Health: " + playerHealth.ToString();
        hitEffect2.SetActive(true);
        healthBar.fillAmount = (float)enemy.enemyHealth / 100f;
    }
}

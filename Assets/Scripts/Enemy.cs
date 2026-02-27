using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject kabom;
    [SerializeField] int Hp = 10;
    [SerializeField] int ScoreValue = 10;
    ScoreBoard scoreboard;
    void Start()
    {
        scoreboard = GameObject.Find("ScoreBoard").GetComponent<ScoreBoard>();
    }

    
    void Update()
    {
        
    }

    private void OnParticleCollision(GameObject other)
    {
        Hp--;
        Debug.Log(Hp);
        if (Hp <= 0)
        {
            
            Debug.Log("War never brings peace , it only brings more destruction");
            Destroy(gameObject);
            Instantiate(kabom, transform.position, Quaternion.identity);
            scoreboard.IncreaseScore(ScoreValue);
        }
        

    }

   
}

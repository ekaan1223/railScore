using UnityEngine;

public class ScoreBoard : MonoBehaviour
{
    int score = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseScore(int amount)
    {
        score += amount;
        Debug.Log(score);
    }
}

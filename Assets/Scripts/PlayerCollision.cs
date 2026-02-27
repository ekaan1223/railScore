using UnityEngine;
using UnityEngine.UIElements;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] GameObject kabom; 
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Kamikaze gone but not forgotten " +other.name);
        Destroy(gameObject);
        Instantiate(kabom, transform.position, Quaternion.identity);
    }
}

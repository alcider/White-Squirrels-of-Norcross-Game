using UnityEngine;

public class Secret : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.CompareTag("Player")){
            InvisibleWall.secretsFound += 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

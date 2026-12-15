using UnityEngine;
using UnityEngine.SceneManagement;

public class SendTo : MonoBehaviour
{
    [SerializeField] string SceneToGoTo;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        SceneManager.LoadScene(SceneToGoTo);
    }
}

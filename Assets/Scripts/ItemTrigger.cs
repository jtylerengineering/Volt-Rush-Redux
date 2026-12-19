using UnityEngine;

public class ItemTrigger : MonoBehaviour
{

    [SerializeField]
    private bool activeTrigger = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            activeTrigger = true;
            Debug.Log("player is in range");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

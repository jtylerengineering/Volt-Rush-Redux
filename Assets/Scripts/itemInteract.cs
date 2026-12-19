using UnityEngine;

public  class itemInteract : MonoBehaviour
{
    public string debugPrompt;
    public string shortagePrompt;
    public float junkNeeded = 3.0f;
    public bool needsWrench;
    public bool inRange;
    public void BaseUse()
    {
        
        Interact();
    }
    
    protected virtual void Interact()
    {
        
    }
}

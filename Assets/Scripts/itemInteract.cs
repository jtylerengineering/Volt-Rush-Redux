using UnityEngine;

public abstract class itemInteract : MonoBehaviour
{
    public string debugPrompt;
    public void BaseUse()
    {
        Interact();
    }

    protected virtual void Interact()
    {
        
    }
}

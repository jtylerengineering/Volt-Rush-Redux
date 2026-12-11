using UnityEngine;
using TMPro;

public class VoltUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI prompts;
    void Start()
    {
        
    }

   //Display Item Name/User Prompt
    public void UpdateUI(string promptText)
    {
        prompts.text = promptText;
    }
}

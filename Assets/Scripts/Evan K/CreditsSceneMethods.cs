using UnityEngine;

public class CreditsSceneMethods : MonoBehaviour
{

    
    public void SetMenu(string creditorName)
    {
        GameObject nameMenu = GameObject.Find(creditorName);
        nameMenu.SetActive(true);
    }
}

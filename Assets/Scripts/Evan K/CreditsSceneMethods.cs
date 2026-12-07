using UnityEngine;

public class CreditsSceneMethods : MonoBehaviour
{

    
    public void SetMenu(string creditorName)
    {
        GameObject nameMenu = GmaeObject.Find(creditorName);
        nameMenu.SetActive(true);
    }
}

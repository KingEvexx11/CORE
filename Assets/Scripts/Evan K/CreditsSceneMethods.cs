using UnityEngine;
using UnityEngine.InputSystem;

public class CreditsSceneMethods : MonoBehaviour
{
    public GameObject activeMenu;
    private GameObject nameMenu;

    private void FixedUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame){
            CloseMenu();
        }
    }

    public void SetMenu(string creditorName)
    {
        nameMenu = GameObject.Find(creditorName);
        nameMenu.SetActive(true);
        activeMenu = nameMenu;
        Debug.Log("activeMenu = " + creditorName);
    }

    public void CloseMenu()
    {
        Debug.Log("Active Menu closed");
        if (activeMenu != null)
        {
            activeMenu.SetActive(false);
        }
        else { Debug.Log("No active Menu"); }
    }
}

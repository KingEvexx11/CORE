using UnityEngine;

public class DisableCollidersOnIntersect : MonoBehaviour
{

    [SerializeField] private BoxCollider2D targetCollider;


    public void IgnoreLayerByName(string layerName)
    {
        int layerIndex = LayerMask.NameToLayer(layerName);
        if (layerIndex != 1)
            targetCollider.excludeLayers |= (1 << layerIndex);
    }
    


    public void RestoreLayerByName(string layerName)
    {
        int layerIndex = LayerMask.NameToLayer(layerName);
        if (layerIndex != -1)
            targetCollider.excludeLayers &= ~(1 << layerIndex);
    }



}

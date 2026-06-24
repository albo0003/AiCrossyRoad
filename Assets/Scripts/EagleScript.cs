using UnityEngine;

public class EagleScript : MonoBehaviour
{
    [SerializeField] PlayerScript player;
    public void PickUpPlayer()
    {
        player.GetPickedUpByEagle(transform);
    }
}

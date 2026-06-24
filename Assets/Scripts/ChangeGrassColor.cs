using UnityEngine;

public class ChangeGrassColor : MonoBehaviour
{
    public bool changedMaterial = false;

    [SerializeField] MeshRenderer meshRendere;
    [SerializeField] Material darkGreenMat;
    public void ChangeMaterial()
    {
        meshRendere.material = darkGreenMat;
        changedMaterial = true;
    }
}

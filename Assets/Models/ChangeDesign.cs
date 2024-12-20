using UnityEngine;

public class PlaneColorChanger : MonoBehaviour
{
    public Material[] baseMaterials; // Array of materials for different base colors
    public Material[] designMaterials; // Array of materials for different design colors
    private Renderer planeRenderer;
    private int currentBaseIndex = 0;
    private int currentDesignIndex = 0;

    void Start()
    {
        planeRenderer = GetComponent<Renderer>();
        if (baseMaterials.Length > 0 && designMaterials.Length > 0)
        {
            ApplyMaterials();
        }
    }

    public void ChangeBaseColor()
    {
        if (baseMaterials.Length == 0) return;

        // Cycle through the base materials
        currentBaseIndex = (currentBaseIndex + 1) % baseMaterials.Length;
        ApplyMaterials();
    }

    public void ChangeDesignColor()
    {
        if (designMaterials.Length == 0) return;

        // Cycle through the design materials
        currentDesignIndex = (currentDesignIndex + 1) % designMaterials.Length;
        ApplyMaterials();
    }

    private void ApplyMaterials()
    {
        // Assuming the plane has two materials: base and design
        Material[] materials = planeRenderer.materials;
        materials[0] = baseMaterials[currentBaseIndex];
        materials[1] = designMaterials[currentDesignIndex];
        planeRenderer.materials = materials;
    }
}

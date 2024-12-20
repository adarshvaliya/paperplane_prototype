using UnityEngine;
using UnityEngine.UI;

public class PlaneSelectionUI : MonoBehaviour
{
    public PlaneColorChanger planeColorChanger; // Reference to the PlaneColorChanger script

    public Button changeBaseColorButton;
    public Button changeDesignColorButton;

    void Start()
    {
        // Assign button click events
        changeBaseColorButton.onClick.AddListener(planeColorChanger.ChangeBaseColor);
        changeDesignColorButton.onClick.AddListener(planeColorChanger.ChangeDesignColor);
    }
} 
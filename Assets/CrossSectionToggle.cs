using UnityEngine;
using UnityEngine.UI;
using TMPro;  // remove this line if you're not using TextMeshPro

public class CrossSectionToggle : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject normalModel;       // drag "akif hopper 5" here
    public GameObject crossSectionModel; // drag "cut akif hopper 5" here

    private bool showingCrossSection = false;

    public void Toggle()
    {
        showingCrossSection = !showingCrossSection;

        normalModel.SetActive(!showingCrossSection);
        crossSectionModel.SetActive(showingCrossSection);
    }
}
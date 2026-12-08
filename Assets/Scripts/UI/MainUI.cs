using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainUI : BaseBehaviour
{
    [Header("Top Panel")]
    [SerializeField] TMP_Text WaveText;
    [SerializeField] Slider WaveProgressSlider;
    [SerializeField] Button FFButton;
    [SerializeField] Button PauseButton;

    [Header("Side Panel")]
    [SerializeField] GameObject templateFacilityButton;
    [SerializeField] GameObject templateRow;
    [SerializeField] Transform FacilityParent;

    [SerializeField] TMP_Text WoodText;
    [SerializeField] TMP_Text FoodText;
    [SerializeField] TMP_Text EnergyText;
    [SerializeField] TMP_Text UnitText;
    [SerializeField] TMP_Text ScoreText;
    [SerializeField] TMP_Text EnemySlainText;

    [SerializeField] Button MoveButton;
    [SerializeField] Button DemolishButton;
    [SerializeField] Button RepairButton;
    [SerializeField] Button ResearchButton;

    [Header("Misc.")]
    [SerializeField] Button CreditButton;

    void Start()
    {

    }

    void Update()
    {

    }
}

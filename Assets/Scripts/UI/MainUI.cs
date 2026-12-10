using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MainUI : BaseBehaviour
{
    [Header("Top Panel")]
    [SerializeField] TMP_Text WaveText;
    [SerializeField] Slider WaveProgressSlider;
    [SerializeField] Button FFButton;
    TMP_Text ffText;
    [SerializeField] Button PauseButton;
    TMP_Text pauseText;

    [Header("Side Panel")]
    [SerializeField] FacilityInfo[] facilityInfos;
    [SerializeField] GameObject templateFacilityButton;
    [SerializeField] Transform FacilityParent;
    List<GameObject> generated = new List<GameObject>();
    Dictionary<string, Button> buttonlist = new Dictionary<string, Button>();
    Dictionary<string, TMP_Text> textlist = new Dictionary<string, TMP_Text>();

    [SerializeField] TMP_Text InfoText;

    [SerializeField] Button ResearchButton;
    [SerializeField] GameObject ResearchPanel;

    [Header("Misc.")]
    [SerializeField] Button CreditButton;
    [SerializeField] GameObject CreditPanel;

    void Start()
    {
        SetupFacilityButton();
        SetupTopPanel();

        ffText = FFButton.GetComponentInChildren<TMP_Text>();
        pauseText = PauseButton.GetComponentInChildren<TMP_Text>();

        GameController.OnUpgradeSelected += OnUpgradeSelected;
        GameController.OnUnitUpdated += OnUnitUpdated;
    }

    void Update()
    {
        WaveText.text = $"Wave #{GameController.Instance.CurrentWave + 1}";
        var f = $"<color=red><size=24>\U0001f356</size></color>{GameController.Instance.Food}";
        var e = $"<color=yellow><size=24>\u26A1</size></color>{GameController.Instance.Energy}";
        var w = $"<color=#9A5D00><size=24>\U0001FAB5</size></color>{GameController.Instance.Wood}";
        var r = $"<color=lightblue><size=24>\U0001F52C</size></color>{GameController.Instance.ResearchPoint}";
        // var u = $"Units: {GameController.Instance.UnitCount} / {GameController.Instance.UnitCountMax}";
        InfoText.text = $"<align=flush>{f} {e} {w}</align><br>{r}<br>Score: {GameController.Instance.Score}<br>Enemy Slain: {GameController.Instance.EnemySlain}";
        WaveProgressSlider.value = Math.Max(0.025f, (float)AiController.Instance.currentWaveDefeatedCount / (float)AiController.Instance.currentWaveSpawnedCount);
        pauseText.text = GameController.Instance.IsPaused ? "Unpause" : "Pause";
        ffText.text = $"{GameController.Instance.GameSpeed}x";
        UpdateButtons();
    }

    void OnDestroy()
    {
        GameController.OnUpgradeSelected -= OnUpgradeSelected;
        GameController.OnUnitUpdated -= OnUnitUpdated;
    }

    void SetupFacilityButton()
    {
        foreach (var i in facilityInfos)
        {
            if (i.RequireKey != "") continue;
            MakeFacilityButton(i);
        }
    }

    void SetupTopPanel()
    {
        WaveProgressSlider.interactable = false;
        PauseButton.onClick.RemoveAllListeners();
        PauseButton.onClick.AddListener(() =>
        {
            GameController.Instance.HandlePause();
        });
        FFButton.onClick.RemoveAllListeners();
        FFButton.onClick.AddListener(() =>
        {
            GameController.Instance.HandleFF();
        });
        CreditButton.onClick.RemoveAllListeners();
        CreditButton.onClick.AddListener(() =>
        {
            if (CreditPanel.activeSelf) CreditPanel.SetActive(false);
            else CreditPanel.SetActive(true);
        });
        ResearchButton.onClick.RemoveAllListeners();
        ResearchButton.onClick.AddListener(() =>
        {
            if (ResearchPanel.activeSelf) ResearchPanel.SetActive(false);
            else ResearchPanel.SetActive(true);
        });
    }

    void OnUpgradeSelected(string upgradeKey)
    {
        foreach (var i in facilityInfos)
        {
            if (upgradeKey == i.RequireKey)
            {
                MakeFacilityButton(i);
                break;
            }
        }
    }

    void RefreshFacilityUI(Facility facility)
    {
        if (facility == null) return;

        var facilityType = facility.GetType();
        var name = facility.GetName();
        var c = GameController.Instance.Units.Count(x => x != null && facilityType.IsInstanceOfType(x));
        var m = GameSystem.MaxUnitCount(facility);

        if (textlist.TryGetValue(name, out var t))
        {
            t.text = $"{name} ({c}/{m})";
        }
    }

    void OnUnitUpdated(Facility oldFacility, Facility newFacility)
    {
        RefreshFacilityUI(oldFacility);
        RefreshFacilityUI(newFacility);
    }

    void UpdateButtons()
    {
        foreach (var k in buttonlist.Keys)
        {
            var target = facilityInfos.First((x) => x.FacilityName == k);
            buttonlist[k].interactable = GameSystem.HaveEnoughFund(target);

            int currentCount = GameController.Instance.Units.Count(x => x.GetName() == k);
            int maxCount = GameSystem.MaxUnitCount(target.facility);
            buttonlist[k].interactable = currentCount < maxCount;
        }
    }

    void MakeFacilityButton(FacilityInfo facilityInfo)
    {
        var g = Instantiate(templateFacilityButton, FacilityParent);
        g.SetActive(true);
        generated.Add(g);
        var b = g.GetComponent<Button>();
        var i = g.transform.GetChild(0).GetComponent<Image>();
        var t = g.transform.GetChild(1).GetComponent<TMP_Text>();
        var t2 = g.transform.GetChild(2).GetComponent<TMP_Text>();

        b.onClick.RemoveAllListeners();
        void action()
        {
            if (GameSystem.HaveEnoughFund(facilityInfo))
                if (FacilityController.Instance.CurrentFacility != facilityInfo)
                    FacilityController.Instance.SetFacility(facilityInfo);
                else
                    FacilityController.Instance.SetFacility(null);
        }
        b.onClick.AddListener(action);
        buttonlist.Add(facilityInfo.facility.GetName(), b);
        textlist.Add(facilityInfo.facility.GetName(), t);

        i.sprite = facilityInfo.FacilityIcon;
        var f = (facilityInfo.Food > 0) ? $"<color=red><size=24>\U0001f356</size></color>{facilityInfo.Food}" : "";
        var e = (facilityInfo.Energy > 0) ? $"<color=yellow><size=24>\u26A1</size></color>{facilityInfo.Energy}" : "";
        var w = (facilityInfo.Wood > 0) ? $"<color=#9A5D00><size=24>\U0001FAB5</size></color>{facilityInfo.Wood}" : "";
        var type = facilityInfo.facility.GetType();
        var c = GameController.Instance.Units.Count > 0 ? GameController.Instance.Units.Count(x => type.IsInstanceOfType(x)) : 0;
        var m = GameSystem.MaxUnitCount(facilityInfo.facility);
        var n = $"{facilityInfo.facility.GetName()} ({c}/{m})";
        string s = (facilityInfo.Food > 0 || facilityInfo.Energy > 0 || facilityInfo.Wood > 0) ? $"<align=flush>" + f + e + w + "</align>" : $"Free";
        t.text = n;
        t2.text = s;
    }
}

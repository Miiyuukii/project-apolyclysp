using System;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResearchUI : BaseBehaviour
{
    [SerializeField] GameObject template;
    [SerializeField] Transform parent;

    void Start()
    {
        SetupPanel();
    }

    void SetupPanel()
    {
        Type targetType = typeof(UpgradeID);

        BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        FieldInfo[] staticFields = targetType.GetFields(flags);

        foreach (FieldInfo field in staticFields)
        {
            object value = field.GetValue(null);
            string n = GetName(value.ToString());
            string d = GetDescription(value.ToString());

            var g = Instantiate(template, parent);
            g.SetActive(true);
            var go = g;
            var t1 = g.transform.GetChild(0).GetComponent<TMP_Text>();
            var t2 = g.transform.GetChild(1).GetComponent<TMP_Text>();
            var b = g.GetComponent<Button>();

            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() =>
            {
                if (GameController.Instance.ResearchPoint > 0)
                {
                    GameController.Instance.AddUpgrade(value.ToString());
                    GameController.Instance.ResearchPoint--;
                    Destroy(go);
                }
                else
                {
                    // show messagebox (Not enough research point.)
                }
            });

            t1.text = n;
            t2.text = d;
        }
    }

    string GetName(string key)
    {
        return key switch
        {
            UpgradeID.BARN => "Barn",
            UpgradeID.BARRIER => "Barrier",
            UpgradeID.BETTER_APPLIANCE => "Better Appliance",
            UpgradeID.CHEMICAL_FARM => "Chemical Farm",
            UpgradeID.DURABLE_BARRIER => "Durable Barrier",
            UpgradeID.ENERGY_EFF => "Energy Efficiency",
            UpgradeID.IMP_AMMUNITION => "Improved Ammunition",
            UpgradeID.IMP_DEMOLITION => "Improved Demolition",
            UpgradeID.PROTECTOR => "Protector",
            UpgradeID.SOLAR_POWER => "Solar Power",
            UpgradeID.TRAINING_CAMP => "Training Camp",
            UpgradeID.WORKFLOWS_OVERHAUL => "Workflows Overhaul",
            _ => "",
        };
    }

    string GetDescription(string key)
    {
        return key switch
        {
            UpgradeID.BARN => "Unlock Barn",
            UpgradeID.BARRIER => "Unlock Barrier",
            UpgradeID.BETTER_APPLIANCE => "Improve Cook Camp output by 1",
            UpgradeID.CHEMICAL_FARM => "Increase output from Farmland, Treeyard by 1",
            UpgradeID.DURABLE_BARRIER => "Improve Barrier durability by 25 hp",
            UpgradeID.ENERGY_EFF => "Increase energy gain from Generator by 1",
            UpgradeID.IMP_AMMUNITION => "Increase gun damage by 15",
            UpgradeID.IMP_DEMOLITION => "Increase return cost from demolish a facility by 25%",
            UpgradeID.PROTECTOR => "Unlock Facility Wall",
            UpgradeID.SOLAR_POWER => "Increase Generator limit by 1",
            UpgradeID.TRAINING_CAMP => "Unlock Training Camp",
            UpgradeID.WORKFLOWS_OVERHAUL => "Reduce research time by 10%",
            _ => "",
        };
    }
}

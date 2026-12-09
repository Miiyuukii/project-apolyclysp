using UnityEngine;

[CreateAssetMenu(fileName = "FacilityInfo", menuName = "Scriptable Objects/FacilityInfo")]
public class FacilityInfo : ScriptableObject
{
    public string FacilityName;
    public Sprite FacilityIcon;
    public int Wood = 0;
    public int Energy = 0;
    public int Food = 0;

    public Facility facility;

    public string RequireKey;
}

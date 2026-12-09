using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Tile : BaseBehaviour
{
    private Facility _currentUnit;

    public Facility CurrentUnit
    {
        get => _currentUnit;
        set
        {
            if (EqualityComparer<Facility>.Default.Equals(_currentUnit, value))
                return;

            Facility previous = _currentUnit;
            _currentUnit = value;
            OnFacilityChanged?.Invoke(GetTileID(), previous, _currentUnit);
        }
    }
    public static Action<string, Facility, Facility> OnFacilityChanged;

    public string GetTileID() => transform.parent.name + gameObject.name;
    public Vector2 GetTilePosition() => transform.position;

    BoxCollider2D col;
    GameObject facilityInstance;

    void Start()
    {
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;

        OnFacilityChanged += UpdateUnit;
    }

    void UpdateUnit(string tileId, Facility oldFacility, Facility newFacility)
    {
        if (this.GetTileID() != tileId) return;
        if (newFacility == null)
        {
            if (facilityInstance != null)
            {
                Destroy(facilityInstance);
                return;
            }
        }
        facilityInstance = newFacility.gameObject;
        facilityInstance.transform.localPosition = Vector3.zero;
        facilityInstance.transform.localScale = new Vector3(2f, 2f, 2f);
        facilityInstance.SetActive(true);
    }

    void OnDestroy()
    {
        OnFacilityChanged -= UpdateUnit;
    }
}

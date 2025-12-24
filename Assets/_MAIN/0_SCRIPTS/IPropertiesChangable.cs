using UnityEngine;

public interface IPropertiesChangable
{
    string PartName { get; }
    Material[] AvailableMaterials { get; }
    Vector3[] SizePresets { get; }
    Vector3 LocalScale { get; }
    float Smoothness { get; }
    Color GetColor { get; }
    Material CurrentMaterial { get; set; }
    public bool HasConstantMaterial { get; set; }
    bool IsFree { get;}
    GameObject PartPrefab();

    void VisualSelect(bool on);
    void Select(bool on);

    void SetMaterial(Material mat);
    void SetColor(Color col);
    void SetFreePositioning(bool isFree);
    void SetSmoothness(float value);
    void SetSize(float value);

    void DeletePart();
    void DuplicateThisObject();

}

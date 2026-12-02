using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class province
{
    public int id;
    public string name;
    public Color32 color;
    public string colorHex;

    public enum provinceTypes
    {
        Isle,
        Bailiwick,
        Lands,
        FreeCity,
        Republic,
        Lordship,
        Barony,
        Viscounty,
        County,
        Margraviate,
        Landgraviate,
        PrincelyCounty,
        FreeCounty,
        CountyPalatine,
        Duchy,
        GrandDuchy,
        Archduchy,
        Principality,
        Kingdom,
        Empire,
        Abbey,
        Bishopric,
        PrinceBishopric,
        PrinceArchbishopric
    }
    public provinceTypes provinceType;

    public int x;
    public int y;

    public int population;
    public int ownerProvinceId;
    public List<int> ownedProvinceIds = new List<int>();

    public List<int> ownedPixels = new List<int>();
}
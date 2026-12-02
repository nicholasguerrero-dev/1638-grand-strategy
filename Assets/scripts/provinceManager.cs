using UnityEngine;
using System.Collections.Generic;
using System.IO;

[DefaultExecutionOrder(50)]
public class provinceManager : MonoBehaviour
{
    public string provinceFileName = "province_data.json";

    public provinceDatabase database;
    public Dictionary<int, province> provincesById = new Dictionary<int, province>();
    public Dictionary<Color32, province> provincesByColor = new Dictionary<Color32, province>();

    private void Awake()
    {
        initializeProvinceDictionaries();
    }

    public void initializeProvinceDictionaries()
    {
        string path = Path.Combine(Application.dataPath, provinceFileName);

        if (!File.Exists(path))
        {
            Debug.LogError("Province data file not found!");
            return;
        }

        database = JsonUtility.FromJson<provinceDatabase>(File.ReadAllText(path));

        provincesById.Clear();
        provincesByColor.Clear();

        foreach (province province in database.provinces)
        {
            provincesById.Add(province.id, province);
            provincesByColor.Add(province.color, province);

            if (province.ownedProvinceIds == null)
                province.ownedProvinceIds = new List<int>();
        }

        Debug.Log("Loaded ownership data for " + provincesById.Count + " provinces.");
    }

    public province getProvinceByColor(Color32 color)
    {
        provincesByColor.TryGetValue(color, out province province);
        return province;
    }

    public province getProvinceById(int id)
    {
        provincesById.TryGetValue(id, out province province);
        return province;
    }

    public province getHighestOwner(province province)
    {
        if (province == null)
            return null;

        HashSet<int> visited = new HashSet<int>();

        province current = province;

        while (current.ownerProvinceId != -1)
        {
            if (!visited.Add(current.id))
            {
                Debug.LogError(
                    "Circular ownership detected at province " +
                    current.id
                );
                return null;
            }

            province owner = getProvinceById(
                current.ownerProvinceId
            );

            if (owner == null)
            {
                Debug.LogError(
                    "Missing owner for province " +
                    current.id
                );
                return null;
            }

            current = owner;
        }

        return current;
    }

    public bool transferProvince(province province, province newOwner)
    {
        if (province == null || newOwner == null)
            return false;

        if (province.id == newOwner.id)
            return false;

        // Prevent ownership cycles.
        province current = newOwner;
        HashSet<int> visited = new HashSet<int>();

        while (current != null)
        {
            if (!visited.Add(current.id))
                return false;

            if (current.id == province.id)
            {
                Debug.LogWarning(
                    "Cannot transfer a province to its descendant."
                );
                return false;
            }

            if (current.ownerProvinceId == -1)
                break;

            current = getProvinceById(current.ownerProvinceId);

            if (current == null)
                return false;
        }

        // Remove from previous owner's subordinate list.
        if (province.ownerProvinceId != -1)
        {
            province oldOwner = getProvinceById(
                province.ownerProvinceId
            );

            if (oldOwner != null)
            {
                oldOwner.ownedProvinceIds.Remove(province.id);
            }
        }

        // Assign the new immediate owner.
        province.ownerProvinceId = newOwner.id;

        if (!newOwner.ownedProvinceIds.Contains(province.id))
        {
            newOwner.ownedProvinceIds.Add(province.id);
        }

        saveProvinces();

        Debug.Log(
            province.name + " transferred to " +
            newOwner.name
        );

        return true;
    }

    public void saveProvinceToJSON(province selectedProvince)
    {
        string path = Path.Combine(Application.dataPath, provinceFileName);

        if (!File.Exists(path))
        {
            Debug.LogError("Province file not found!");
            return;
        }

        provinceDatabase database = JsonUtility.FromJson<provinceDatabase>(File.ReadAllText(path)); //read the json file

        province province = database.provinces.Find(province => province.id == selectedProvince.id); //find the province in the database by its id

        if (province == null)
        {
            Debug.LogError("Province not found in database!");
            return;
        }

        // update the saved province
        province.name = selectedProvince.name;
        province.provinceType = selectedProvince.provinceType;

        File.WriteAllText(path, JsonUtility.ToJson(database, true)); //write changes to the json file

        Debug.Log("Province updated: " + province.name);
    }

    public void saveProvinces()
    {
        if (database == null) return;

        string path = Path.Combine(Application.dataPath, provinceFileName);

        File.WriteAllText(path, JsonUtility.ToJson(database, true));
    }
}

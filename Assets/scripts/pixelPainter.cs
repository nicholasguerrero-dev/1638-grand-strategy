using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class pixelPainter : MonoBehaviour
{
    public Camera mainCamera;

    public provinceManager provinceManager;
    public interfaceHandler interfaceHandler;

    public GameObject politicalMapObject;
    public Texture2D terrainTexture;
    private Texture2D politicalTexture;
    public Texture2D ProvinceTexture => politicalTexture;
    public bool StateCreationActive {get; set;}

    public Color32 paintColor;
    public Color32 oceanColor;

    public string provinceFileName = "province_data.json";

    private bool creatingProvince = false;
    private bool editingProvince = false;

    private province selectedProvince;

    private void Start()
    {
        Renderer politicalRenderer = politicalMapObject.GetComponent<Renderer>();

        Texture2D originalTexture = politicalRenderer.material.mainTexture as Texture2D;

        politicalTexture = Instantiate(originalTexture);

        politicalRenderer.material.mainTexture = politicalTexture;

        if (politicalTexture == null)
        {
            Debug.LogError("Political map does not have a Texture2D assigned!");
            return;
        }

        politicalTexture.filterMode = FilterMode.Point;
        politicalTexture.wrapMode = TextureWrapMode.Clamp;

        Color materialColor = politicalRenderer.material.color;
        materialColor.a = 1f;
        politicalRenderer.material.color = materialColor;
    }

    public void handleProvinceEditing()
    {
        if (interfaceHandler.createButton.text == "Create") //painting pixels enabled
        {
            interfaceHandler.createButton.text = "Finish";
            creatingProvince = true;

            paintColor = new Color32((byte)Random.Range(1, 256), (byte)Random.Range(1, 256), (byte)Random.Range(1, 256), 255);
        } else if (interfaceHandler.createButton.text == "Finish") //painting pixels disabled and entering data
        {
            interfaceHandler.editorMenu.visible = true;
            interfaceHandler.createButton.text = "Submit";
            creatingProvince = false;
        } else if (interfaceHandler.createButton.text == "Submit") //submit data
        {
            if (editingProvince)
            {
                selectedProvince.name = interfaceHandler.nameField.value;
                selectedProvince.provinceType = (province.provinceTypes)interfaceHandler.provinceTypeEnum.value;
                
                provinceManager.saveProvinceToJSON(selectedProvince);
            }
            else
            {
                submitProvince();
            }

            interfaceHandler.showMessage(selectedProvince.provinceType + " of " + selectedProvince.name, 5);

            interfaceHandler.nameField.value = "";
            interfaceHandler.editorMenu.visible = false;
            interfaceHandler.createButton.text = "Create";
            editingProvince = false;
        } else if (interfaceHandler.createButton.text == "Edit")
        {
            interfaceHandler.editorMenu.visible = true;
            interfaceHandler.createButton.text = "Submit";
            editingProvince = true;
        }
    }

    private void submitProvince()
    {
        if (provinceManager.provincesByColor.ContainsKey(paintColor))
        {
            province newProvince = new province
            {
                color = paintColor,
                name = interfaceHandler.nameField.value,
                provinceType = (province.provinceTypes)interfaceHandler.provinceTypeEnum.value
            };

            provinceManager.provincesByColor.Add(paintColor, newProvince);
        }
    }

    private bool isOcean(int x, int y)
    {
        return terrainTexture.GetPixel(x, y) == oceanColor;
    }

    private void SelectProvince(int x, int y)
    {
        if (creatingProvince == true)
            return;

        if (isOcean(x, y))
            return;

        Color32 clickedColor = politicalTexture.GetPixel(x, y);

        if (provinceManager.provincesByColor.TryGetValue(clickedColor, out province selectedProvince))
        {
            this.selectedProvince = selectedProvince;
            interfaceHandler.createButton.text = "Edit";

            interfaceHandler.showMessage(selectedProvince.provinceType + " of " + selectedProvince.name, 5);
        }
    }

    private void PaintPixel(int x, int y)
    {
        if (isOcean(x, y))
            return;

        politicalTexture.SetPixel(x, y, paintColor);
        politicalTexture.Apply();
    }

    private bool TryGetMapPixel(out int x, out int y)
    {
        x = 0;
        y = 0;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return false;

        if (hit.collider.gameObject != politicalMapObject)
            return false;

        x = Mathf.Clamp(Mathf.FloorToInt(hit.textureCoord.x * politicalTexture.width), 0, politicalTexture.width - 1);
        y = Mathf.Clamp(Mathf.FloorToInt(hit.textureCoord.y * politicalTexture.height), 0, politicalTexture.height - 1);

        return true;
    }
    

    [ContextMenu("Generate Province File")]
    public void GenerateProvinceFile()
    {
        string path = Path.Combine(Application.dataPath, provinceFileName);

        provinceDatabase database = provinceManager.database;

        if (File.Exists(path))
        {
            string existingJson = File.ReadAllText(path);
            database = JsonUtility.FromJson<provinceDatabase>(existingJson);
        }

        Texture2D map = politicalMapObject.GetComponent<Renderer>().sharedMaterial.mainTexture as Texture2D;

        // Find all unique colors
        HashSet<Color32> colors = new HashSet<Color32>();

        foreach (Color32 pixel in map.GetPixels32())
        {
            if (pixel.a == 0)
                continue;

            colors.Add(pixel);
        }

        // Create a province for each color
        int nextId = 0;

        foreach (province province in database.provinces)
        {
            if (province.id >= nextId)
            {
                nextId = province.id + 1;
            }
        }

        foreach (Color32 color in colors)
        {
            province existingProvince = database.provinces.Find(
                p => p.color.Equals(color)
            );

            if (existingProvince != null)
            {
                continue;
            }

            province province = new province
            {
                id = nextId,
                name = "province_" + nextId,
                color = color,
                colorHex = ColorUtility.ToHtmlStringRGB(color),
                provinceType = province.provinceTypes.Lands,
                population = 0,

                ownerProvinceId = -1,
                ownedProvinceIds = new List<int>()
            };

            database.provinces.Add(province);

            nextId++;
        }

        // Save the file
        string json = JsonUtility.ToJson(database, true);

        File.WriteAllText(path, json);

        Debug.Log("Generated " + database.provinces.Count + " provinces.");

        #if UNITY_EDITOR
            UnityEditor.AssetDatabase.Refresh();
        #endif
    }

    private void Update()
    {
        if (StateCreationActive || interfaceHandler.isMouseOverUI()) return;

        bool painting = creatingProvince && Input.GetMouseButton(0);
        bool selecting = !creatingProvince && Input.GetMouseButtonDown(0);

        if (!painting && !selecting) return;
        if (!TryGetMapPixel(out int x, out int y)) return;

        if (painting)
            PaintPixel(x, y);
        else
            SelectProvince(x, y);
    }
}
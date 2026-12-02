using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[DefaultExecutionOrder(100)]
public class StatePainter : MonoBehaviour
{
    public pixelPainter pixelPainter;
    public provinceManager provinceManager;
    public interfaceHandler interfaceHandler;
    public GameObject stateMapObject;

    private Texture2D stateTexture;

    private bool creatingState = false;
    private bool sourceSelected = false;

    private province selectedState;

    private Color32[] provincePixels;
    private Color32[] statePixels;

    private Dictionary<Color32, List<int>> pixelLookup = new Dictionary<Color32, List<int>>();

    private void Start()
    {
        pixelPainter.StateCreationActive = false;

        initializeStateTexture();
        buildPixelLookup();
        generateStates();
    }

    private void initializeStateTexture()
    {
        Texture2D provinceTexture = pixelPainter.ProvinceTexture;

        stateTexture = new Texture2D(
            provinceTexture.width,
            provinceTexture.height,
            TextureFormat.RGBA32,
            false
        )
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        provincePixels = provinceTexture.GetPixels32();
        statePixels = new Color32[provincePixels.Length];

        stateTexture.SetPixels32(statePixels);
        stateTexture.Apply();

        Renderer stateRenderer = stateMapObject.GetComponent<Renderer>();

        stateRenderer.material.mainTexture = stateTexture;
    }

    private void buildPixelLookup()
    {
        pixelLookup.Clear();

        for (int i = 0; i < provincePixels.Length; i++)
        {
            Color32 color = provincePixels[i];

            if (color.a == 0)
                continue;

            if (!pixelLookup.TryGetValue(
                color, out List<int> indices))
            {
                indices = new List<int>();
                pixelLookup.Add(color, indices);
            }

            indices.Add(i);
        }

        Debug.Log("Province pixel lookup generated.");
    }

    private void generateStates()
    {
        System.Array.Clear(statePixels, 0, statePixels.Length);

        foreach (KeyValuePair<Color32, List<int>> entry in pixelLookup)
        {
            province province = provinceManager.getProvinceByColor(entry.Key);

            if (province == null)
                continue;

            province highestOwner = provinceManager.getHighestOwner(province);

            if (highestOwner == null)
                continue;

            // Independent provinces remain transparent
            // unless they own other provinces.
            bool belongsToState = province.ownerProvinceId != -1 || highestOwner.ownedProvinceIds.Count > 0;

            if (!belongsToState)
                continue;

            foreach (int index in entry.Value)
            {
                statePixels[index] = highestOwner.color;
            }
        }

        stateTexture.SetPixels32(statePixels);
        stateTexture.Apply();

        Debug.Log("State map rebuilt from ownership data.");
    }

    public void toggleStateCreation()
    {
        creatingState = !creatingState;

        pixelPainter.StateCreationActive = creatingState;

        sourceSelected = false;
        selectedState = null;

        interfaceHandler.stateButton.text = creatingState ? "Submit" : "Create";
    }

    private void Update()
    {
        if (!creatingState)
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        if (interfaceHandler.isMouseOverUI())
            return;

        if (!tryGetClickedProvince(out Color32 clickedColor))
            return;

        province clickedProvince = provinceManager.getProvinceByColor(clickedColor);

        if (clickedProvince == null)
            return;

        // First click: select the highest owner.
        if (!sourceSelected)
        {
            selectedState = provinceManager.getHighestOwner(clickedProvince);

            if (selectedState == null)
                return;

            sourceSelected = true;

            // Immediately paint the selected source state.
            paintStateHierarchy(selectedState);

            stateTexture.SetPixels32(statePixels);
            stateTexture.Apply();

            Debug.Log("Selected state: " + selectedState.name);
            return;
        }

        // Don't change provinces already belonging
        // to the selected state.
        province currentHighestOwner = provinceManager.getHighestOwner(clickedProvince);

        if (currentHighestOwner == null)
            return;

        if (currentHighestOwner.id == selectedState.id)
            return;

        // Annex the clicked province and preserve
        // any subordinate provinces it already owns.
        if (provinceManager.transferProvince(
            clickedProvince, selectedState))
        {
            paintStateHierarchy(clickedProvince);

            stateTexture.SetPixels32(statePixels);
            stateTexture.Apply();

            Debug.Log(clickedProvince.name + " annexed by " + selectedState.name);
        }
    }

    private void paintStateHierarchy(province root)
    {
        HashSet<int> visited = new HashSet<int>();

        Stack<province> stack = new Stack<province>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            province current = stack.Pop();

            if (!visited.Add(current.id))
                continue;

            if (pixelLookup.TryGetValue(current.color, out List<int> indices))
            {
                foreach (int index in indices)
                {
                    statePixels[index] = selectedState.color;
                }
            }

            if (current.ownedProvinceIds == null)
                continue;

            foreach (int childId in current.ownedProvinceIds)
            {
                province child = provinceManager.getProvinceById(childId);

                if (child != null)
                    stack.Push(child);
            }
        }
    }

    private bool tryGetClickedProvince(out Color32 provinceColor)
    {
        provinceColor = default;

        Ray ray = pixelPainter.mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return false;

        if (hit.collider.gameObject != pixelPainter.politicalMapObject)
            return false;

        Texture2D provinceTexture = pixelPainter.ProvinceTexture;

        int x = Mathf.Clamp(
            Mathf.FloorToInt(hit.textureCoord.x * provinceTexture.width),
            0,
            provinceTexture.width - 1
        );

        int y = Mathf.Clamp(
            Mathf.FloorToInt(hit.textureCoord.y * provinceTexture.height),
            0,
            provinceTexture.height - 1
        );

        if (pixelPainter.terrainTexture.GetPixel(x, y) == pixelPainter.oceanColor)
            return false;

        provinceColor = provinceTexture.GetPixel(x, y);

        return provinceColor.a != 0;
    }

    private void OnDestroy()
    {
        if (pixelPainter != null)
            pixelPainter.StateCreationActive = false;

        if (stateTexture != null)
            Destroy(stateTexture);
    }
}
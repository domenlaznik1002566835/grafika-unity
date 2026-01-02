using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class MultiImageTracker : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager imageManager;
    [SerializeField] private GameObject[] prefabsToSpawn;

    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    private bool isTeaPoured = false;
    private bool isSugarAdded = false;

    private Vector3 teapotLidClosedPos = new Vector3(-0.1530557f, 1.925f, -0.8278592f);
    private Vector3 teapotLidClosedRot = new Vector3(-89.895f, 0, 0);

    private Vector3 boxTopOpenPos = new Vector3(-1.690463f, 0.8798369f, 0);
    private Vector3 boxTopOpenRot = new Vector3(-40.962f, -90, -90);
    private Vector3 boxTopClosedPos = new Vector3(-1.696f, 0.856f, 0);
    private Vector3 boxTopClosedRot = new Vector3(-89.508f, -90, -90);

    void Start()
    {
        foreach (GameObject prefab in prefabsToSpawn)
        {
            if (prefab == null) continue;
            GameObject newObj = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            newObj.name = prefab.name;
            newObj.SetActive(false);
            if (!spawnedObjects.ContainsKey(newObj.name)) spawnedObjects.Add(newObj.name, newObj);
        }
    }

    void OnEnable()
    {
        if (imageManager != null) imageManager.trackedImagesChanged += OnChanged;
    }

    void OnDisable()
    {
        if (imageManager != null) imageManager.trackedImagesChanged -= OnChanged;
    }

    void OnChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        foreach (var trackedImage in eventArgs.added) UpdateObj(trackedImage);
        foreach (var trackedImage in eventArgs.updated) UpdateObj(trackedImage);
    }

    void UpdateObj(ARTrackedImage trackedImage)
    {
        string name = trackedImage.referenceImage.name;
        if (spawnedObjects.TryGetValue(name, out GameObject go))
        {
            if (trackedImage.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
            {
                go.transform.position = trackedImage.transform.position;
                go.transform.rotation = trackedImage.transform.rotation;
                go.SetActive(true);
            }
            else
            {
                go.SetActive(false);
            }
        }
    }

    void Update()
    {
        CheckInteractions();
    }

    void CheckInteractions()
    {
        GameObject teapot = GetActiveObject("Teapot");
        GameObject teabox = GetActiveObject("Teabox");
        GameObject cup = GetActiveObject("Teacup");
        GameObject sugar = GetActiveObject("Sugar");
        GameObject plate = GetActiveObject("Plate");

        float distLimit = 0.30f;

        if (teapot != null && teabox != null)
        {
            Transform boxTop = teabox.transform.Find("TeaboxTop");
            if (boxTop != null)
            {
                float dist = Vector3.Distance(teapot.transform.position, teabox.transform.position);
                if (dist < distLimit)
                {
                    boxTop.localPosition = boxTopOpenPos;
                    boxTop.localEulerAngles = boxTopOpenRot;
                }
                else
                {
                    boxTop.localPosition = boxTopClosedPos;
                    boxTop.localEulerAngles = boxTopClosedRot;
                }
            }
        }

        if (teapot != null && teabox != null && cup != null)
        {
            if (Vector3.Distance(teapot.transform.position, cup.transform.position) < distLimit)
            {
                Transform liquid = cup.transform.Find("TeaLiquid");
                Transform steam = cup.transform.Find("Steam");

                if (liquid != null) liquid.gameObject.SetActive(true);
                if (steam != null) steam.gameObject.SetActive(true);

                isTeaPoured = true;
            }
        }

        if (cup != null && sugar != null && isTeaPoured)
        {
            if (Vector3.Distance(cup.transform.position, sugar.transform.position) < distLimit)
            {
                Transform steam = cup.transform.Find("Steam");
                if (steam != null) steam.gameObject.SetActive(false);

                if (!isSugarAdded)
                {
                    Transform cube = sugar.transform.Find("SugarCube");
                    if (cube != null) cube.gameObject.SetActive(false);
                    isSugarAdded = true;
                }
            }
        }

        if (cup != null && plate != null && isSugarAdded)
        {
            if (Vector3.Distance(cup.transform.position, plate.transform.position) < distLimit)
            {
                Transform textObj = plate.transform.Find("WinText");
                if (textObj != null) textObj.gameObject.SetActive(true);
            }
        }
    }

    GameObject GetActiveObject(string name)
    {
        if (spawnedObjects.ContainsKey(name) && spawnedObjects[name].activeSelf)
            return spawnedObjects[name];
        return null;
    }
}
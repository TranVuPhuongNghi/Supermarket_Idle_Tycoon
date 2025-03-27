using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloorCam : MonoBehaviour
{
    public static FloorCam instance;
    private PhysicsRaycaster m_Raycaster;
    public float offsetY;

    public List<Transform> floorTransforms = new List<Transform>();
    public Transform currentFloor;
    public TextMeshProUGUI floorText;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Raycaster = GetComponent<PhysicsRaycaster>();
        currentFloor = floorTransforms[0];
        UpdateTransform();
    }

    void UpdateTransform()
    {
        Vector3 newPosition = currentFloor.position;
        newPosition.y += offsetY;
        newPosition.x = transform.position.x;
        newPosition.z = transform.position.z;
        transform.position = newPosition;
        UpdateFloorVisual();
    }

    public void UpdateFloorVisual()
    {
        int currentIndex = floorTransforms.IndexOf(currentFloor);
        m_Raycaster.eventMask = LayerMask.GetMask($"Floor{currentIndex + 1}");
        if(currentIndex == 0) floorText.text = "GF";
        else floorText.text = currentIndex.ToString() + "F";

        foreach (Transform t in floorTransforms)
        {
            int index = floorTransforms.IndexOf(t);

            foreach (Renderer r in t.GetComponentsInChildren<Renderer>())
            {
                r.enabled = (t == currentFloor) || (currentIndex > index);
            }

            Canvas canvas = t.GetComponentInChildren<Canvas>(true); 
            if (canvas != null)
            {
                canvas.enabled = (t == currentFloor) || (currentIndex > index);
            }
        }
    }


    public void UpFloor()
    {
        int index = floorTransforms.IndexOf(currentFloor);
        if (index >= floorTransforms.Count - 1) return;
        currentFloor = floorTransforms[index + 1];
        UpdateTransform();
    }

    public void DownFloor()
    {
        int index = floorTransforms.IndexOf(currentFloor);
        if (index <= 0) return;
        currentFloor = floorTransforms[index - 1];
        UpdateTransform();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

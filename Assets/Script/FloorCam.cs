using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloorCam : MonoBehaviour
{
    public static FloorCam instance;
    private Camera cam;
    private PhysicsRaycaster m_Raycaster;
    public float offsetY;

    public List<Transform> floorTransforms = new List<Transform>();
    public Transform currentFloor;
    public TextMeshProUGUI floorText;

    public float zoomSpeed = 5f; // Tốc độ zoom
    public float currentFOV;
    public float minFOV = 20; // Giới hạn gần nhất
    public float maxFOV = 60;  // Giới hạn xa nhất

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Raycaster = GetComponent<PhysicsRaycaster>();
        cam = GetComponent<Camera>();
        currentFloor = floorTransforms[0];
        currentFOV = minFOV;
        cam.fieldOfView = currentFOV;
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

        int mask = 1;

        foreach (Transform t in floorTransforms)
        {
            int index = floorTransforms.IndexOf(t);
            Canvas canvas = t.GetComponentInChildren<Canvas>(true); 
            if (canvas != null)
            {
                canvas.enabled = (t == currentFloor) || (currentIndex > index);
            }
        }

        for (int i = 1; i <= currentIndex + 1; i++)
        {
            mask |= (1 << LayerMask.NameToLayer($"Floor{i}"));

        }

        cam.cullingMask = mask;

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
        float scroll = Input.GetAxis("Mouse ScrollWheel"); // Lấy giá trị lăn chuột
        if (scroll != 0)
        {
            currentFOV -= scroll * zoomSpeed;
            // Giới hạn khoảng cách
            currentFOV = Mathf.Clamp(currentFOV, minFOV, maxFOV);
            cam.fieldOfView = currentFOV;
        }
    }
}

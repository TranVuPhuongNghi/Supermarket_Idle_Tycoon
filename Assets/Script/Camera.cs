using UnityEngine;
using UnityEngine.EventSystems;

public class Camera : MonoBehaviour
{
    public static Camera instance;
    private PhysicsRaycaster m_Raycaster;
    public float offsetY;

    public Transform currentFollowObject;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Raycaster = GetComponent<PhysicsRaycaster>();
        UpdateTransform();
    }

    public void SetFollowObject(Transform followObject)
    {
        currentFollowObject = followObject;
    }

    void UpdateTransform()
    {
        Vector3 newPosition = currentFollowObject.position;
        newPosition.y += offsetY;
        newPosition.x = transform.position.x;
        newPosition.z = transform.position.z;
        transform.position = newPosition;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

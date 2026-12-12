using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] private Transform targetCamera;
    [SerializeField] private bool lockYAxisOnly = false;

    private void Awake()
    {
        if (targetCamera == null && Camera.main != null)
            targetCamera = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        if (lockYAxisOnly)
        {
            Vector3 lookPos = targetCamera.position;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            transform.rotation = targetCamera.rotation;
        }
    }
}
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private Transform pivot;
    [SerializeField] private Player player;
    [SerializeField] private PlayerInputComponent inputCmp;
    [SerializeField] private Vector2 cameraBounds;

    private void FixedUpdate()
    {
        if (player.GetEntityData() == null) { return; }

        var look = inputCmp.GetLookDirection();
        float lookSensitivity = (player.GetEntityData() as PlayerData).CameraSensitivity;
        float turnX = look.x * lookSensitivity * Time.fixedDeltaTime;
        float turnY = look.y * lookSensitivity * Time.fixedDeltaTime;

        var lookDirection = new Vector3(turnY, turnX, 0f);

        Vector3 newPlayerRotation = player.transform.localEulerAngles;
        newPlayerRotation.y += turnX;
        player.transform.localRotation = Quaternion.AngleAxis(newPlayerRotation.y, Vector3.up);

        Vector3 newCameraRotation = pivot.transform.localEulerAngles;
        newCameraRotation.x = Mathf.Clamp(newCameraRotation.x - turnY, cameraBounds.x, cameraBounds.y);
        pivot.transform.localRotation = Quaternion.AngleAxis(newCameraRotation.x, Vector3.right);
    }
}

//using UnityEngine;

//public class ManualLook : MonoBehaviour
//{
//    public Transform cameraPivot;
//    public float sensitivity = 100f;
//    Vector2 look;

//    public void OnLook(InputAction.CallbackContext ctx)
//    {
//        look = ctx.ReadValue<Vector2>();
//    }

//    void Update()
//    {
//        transform.Rotate(Vector3.up * look.x * sensitivity * Time.deltaTime);
//        cameraPivot.Rotate(Vector3.left * look.y * sensitivity * Time.deltaTime);
//    }
//}

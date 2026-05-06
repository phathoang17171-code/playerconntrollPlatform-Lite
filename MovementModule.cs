using UnityEngine;
using YourName.PlayerSystem.Core;

public class MovementModule : MonoBehaviour, IPlayerModule
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    
    public void Initialize() { /* Khởi tạo Rigidbody... */ }

    public void HandleUpdate()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * moveInput * moveSpeed * Time.deltaTime);
    }
}
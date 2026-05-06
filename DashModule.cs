public class DashModule : MonoBehaviour, IPlayerModule
{
    public  float dashForce = 15f;
    public  float cooldown = 1f;

    public void Initialize() { }

    public void HandleUpdate()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            PerformDash();
        }
    }

    private void PerformDash()
    {
        Debug.Log("Dash executed via Modular System.");
    }
}
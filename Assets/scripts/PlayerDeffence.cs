using UnityEngine;

public class PlayerDefense : MonoBehaviour
{
    [Header("Defense")]
    public KeyCode defendKey = KeyCode.Q;

    [Header("Animation")]
    public Animator animator;
    public string defendTrigger = "Defend";

    [Header("Debug")]
    public bool showDebugLogs = true;

    private bool defenseWindowOpen;
    private bool defendedThisWindow;

    public bool DefenseWindowOpen => defenseWindowOpen;
    public bool DefendedThisWindow => defendedThisWindow;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (!defenseWindowOpen)
            return;

        if (Input.GetKeyDown(defendKey))
        {
            defendedThisWindow = true;

            if (showDebugLogs)
                Debug.Log("Defense success");

            if (animator != null && !string.IsNullOrEmpty(defendTrigger))
                animator.SetTrigger(defendTrigger);
        }
    }

    public void OpenDefenseWindow()
    {
        defenseWindowOpen = true;
        defendedThisWindow = false;

        if (showDebugLogs)
            Debug.Log("Defense window opened");
    }

    public void CloseDefenseWindow()
    {
        defenseWindowOpen = false;

        if (showDebugLogs)
            Debug.Log("Defense window closed");
    }

    public bool ConsumeDefenseResult()
    {
        bool result = defendedThisWindow;
        defendedThisWindow = false;
        defenseWindowOpen = false;
        return result;
    }
}
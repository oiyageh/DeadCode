
using UnityEngine;

public class DDRDebugHotkey : MonoBehaviour
{
    public DDRManager ddrManager;

    void Update()
    {
        // Press Left Shift + Tab to start DDR.
        if (Input.GetKey(KeyCode.LeftShift) &&
            Input.GetKeyDown(KeyCode.Tab))
        {
            if (ddrManager != null)
            {
                ddrManager.ActivateDDR();
                Debug.Log("DDR activated using debug hotkey!");
            }
            else
            {
                Debug.LogError("DDRManager is not assigned!");
            }
        }
    }
}

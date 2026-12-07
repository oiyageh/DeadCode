using UnityEngine;
using Yarn.Unity;

public class LockandUnlockCam : MonoBehaviour
{
    public GameObject cinecamera; 

    //unlock camera yarn command
    [YarnCommand("UnlockCamera")]
    public void UnlockCamera()
    {
        cinecamera.SetActive(true);
    }
    //end of unlock camera yarn command

    //lock camera yarn command
    [YarnCommand("LockCamera")]
    public void LockCamera()
    {
        cinecamera.SetActive(false);
    }
    //end of lock camera yarn command

}

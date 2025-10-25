using UnityEngine;

public class DoNotDes : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
}

using UnityEngine;

public class GroundType : MonoBehaviour
{
    [SerializeField] float forcesScale = 1f;
    [SerializeField] float speedScale = 1f;
    
    public float ForcesScale => forcesScale;
    public float SpeedScale => speedScale;
}

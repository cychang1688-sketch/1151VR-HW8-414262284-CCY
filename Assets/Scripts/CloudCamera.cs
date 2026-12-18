using UnityEngine;

public sealed class CloudCamera : MonoBehaviour
{
    [SerializeField] Transform player;
    public void Configure(Transform target) => player=target;
    void LateUpdate()
    {
        if(player!=null)
            transform.position=new Vector3(0,Mathf.Max(2.1f,player.position.y+1.6f),-10);
    }
}

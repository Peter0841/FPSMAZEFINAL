using UnityEngine;

public class MinimapFollow : MonoBehaviour
{

    public Transform player;
    public Vector3 offset = new Vector3(0, 10f, 0);
    public float height = 10f;

    void Update()
    {
        transform.position = new Vector3(player.position.x, player.position.y + height, player.position.z);
        transform.rotation = Quaternion.Euler(90f, player.eulerAngles.y, 0f);
    }
}
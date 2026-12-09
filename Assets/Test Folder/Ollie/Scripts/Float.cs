using UnityEngine;

public class Float : MonoBehaviour
{
    public float speed = 2.0f;//how fast
    public float height = 0.5f;//up and down
    private Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float newY = startPos.y + Mathf.Sin(Time.time + speed) * height;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}

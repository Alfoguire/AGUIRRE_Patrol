using UnityEngine;

public class SlidingWall : MonoBehaviour
{
    public float slideDistance = 6f;
    public float slideSpeed = 2f;

    private Vector3 startPos;
    private Vector3 leftPos;
    private Vector3 rightPos;
    private bool goingRight = true;

    void Start()
    {
        startPos = transform.position;
        leftPos = startPos + Vector3.left * slideDistance;
        rightPos = startPos + Vector3.right * slideDistance;
    }

    void Update()
    {
        Vector3 target = goingRight ? rightPos : leftPos;
        transform.position = Vector3.MoveTowards(transform.position, target, slideSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
            goingRight = !goingRight;
    }
}
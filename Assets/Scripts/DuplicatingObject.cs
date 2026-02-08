using UnityEngine;

public class DuplicatingObject : MonoBehaviour
{
    [SerializeField]
    Transform leftSide;
    [SerializeField]
    Transform rightSide;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        //if the trigger on the left transform is touching the other object
        if (leftSide.GetComponent<Collider2D>().IsTouching(collision))
        {
            Instantiate(Resources.Load("RedCircle"), //make a new instance of this object
            rightSide.transform.position + Vector3.right, //at this position
            Quaternion.identity); //no rotation
        }

        //if the trigger on the right transform is touching the other object
        if (rightSide.GetComponent<Collider2D>().IsTouching(collision)) ;
        {
            Instantiate(Resources.Load("RedCircle"), //make a new instance of this object
            leftSide.transform.position + Vector3.left, //at this position
            Quaternion.identity); //no rotation
        }

        //important, or else the create objects could make new objects in an infinite loop
        //no triggers will exist on this object after first collision on either side.
        Destroy(leftSide.gameObject);
        Destroy(rightSide.gameObject);


    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

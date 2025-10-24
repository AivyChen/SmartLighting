using UnityEngine;

public class character_Ctrl : MonoBehaviour
{
    private Animator animator; // 动画
    public int characterState; // 任务状态，记录姿势：0站立、1坐下、2平躺

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        animator.speed = Random.Range(0.8f, 1.0f);
        characterState = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (animator)
        {
        //----WALK----
            if (Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.LeftShift))
            {
                characterState = 0;
                if (animator.GetInteger("move") != 1)
                {
                    animator.SetFloat("speed", 1);
                    animator.SetInteger("move", 1);
                }
            }
            else if (Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.LeftShift))
            {
                characterState = 0;
                if (animator.GetInteger("move") != 1)
                {
                    animator.SetFloat("speed", -1);
                    animator.SetInteger("move", 1);
                }
            }
        //----RUN-----
            else if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.LeftShift))
            {
                characterState = 0;
                if (animator.GetInteger("move") != 2)
                    animator.SetInteger("move", 2);
            }
        //----IDLE----
            else
            {
                characterState = 0;
                if (animator.GetInteger("move") != 0)
                {
                    animator.SetInteger("move", 0);
                    animator.SetFloat("speed", 1);
                }
            }
        //---TURN LEFT-----
            if (Input.GetKey(KeyCode.A))
            {
                transform.Rotate(Vector3.up, -120f * Time.deltaTime);
                if (animator.GetInteger("head_turn") != 1)
                    animator.SetInteger("head_turn", 1);
        //---TURN RIGHT-----
            }
            else if (Input.GetKey(KeyCode.D))
            {
                transform.Rotate(Vector3.up, 120f * Time.deltaTime);
                if (animator.GetInteger("head_turn") != 2)
                    animator.SetInteger("head_turn", 2);
            }
            else
            {
                if (animator.GetInteger("head_turn") != 0)
                    animator.SetInteger("head_turn", 0);
            }
        //---FORWARD FALL
            if (Input.GetKeyDown(KeyCode.Alpha1) && !animator.GetCurrentAnimatorStateInfo(0).IsName("forward_fall"))
            {
                characterState = 2;
                animator.SetTrigger("forward_fall");
            }
          
        //---BACKWARD FALL
            if (Input.GetKeyDown(KeyCode.Alpha2) && !animator.GetCurrentAnimatorStateInfo(0).IsName("backward_fall"))
            {
                characterState = 2;
                animator.SetTrigger("backward_fall");
            }
        //---SITTING
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                characterState = 1;
                animator.SetTrigger("sitting");
            }
        //---SITTING+hand_up
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                characterState = 1;
                animator.SetTrigger("sitting_hand_up");
            }

        //---HAPPY DANCE
            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                characterState = 0;
                animator.SetTrigger("happy_dance");
            }

        //---HAPPY DANCE_2
            if (Input.GetKeyDown(KeyCode.Alpha6))
            {
                characterState = 0;
                animator.SetTrigger("happy_dance_2");
            }

        //---JUMP
            if (Input.GetKeyDown(KeyCode.Alpha7))
            {
                characterState = 0;
                animator.SetTrigger("jump");
            }
         //---HANDS ON HEAD
            if (Input.GetKeyDown(KeyCode.Alpha8))
            {
                characterState = 0;
                animator.SetTrigger("hands_on_head");
            }
         //---HANDS ON HEAD
            if (Input.GetKeyDown(KeyCode.Alpha9))
            {
                characterState = 2;
                animator.SetTrigger("lying");
            }

         //---HANDS ON HEAD
            if (Input.GetKeyDown(KeyCode.Alpha0))
            {
                characterState = 2;
                animator.SetTrigger("on_all_fours");
            }

            if (animator.GetCurrentAnimatorStateInfo(0).IsName("idle"))
            {
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            }
            //RESET Y position
            if (transform.localPosition.y > 0)
                transform.localPosition = Vector3.Slerp(transform.localPosition,
                    new Vector3(transform.localPosition.x, 0, transform.localPosition.z), 0.5f * Time.deltaTime);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    private Rigidbody2D playerRigid;
    private Animator playerAnimator;

    public Transform finaPoint;

    private bool isGround = false;
    private bool isWall = false;
    private bool staySmoothieShop = false;
    private bool isHuman = false;

    public bool useSmoothie = false;
    public bool haveSmootie = false;
    public bool playerJumping = false;
    private bool isWallSliding;
    public bool playerStart = false;
    private bool autoMove = false;

    private float facingDirection = 1;
    private int jumpCount;
    public int Smoothie = 0;
    private int wallSide;
    private bool isFinished = false;
    public SceneFade sceneFade;

    [SerializeField] private float playerSpeed;
    [SerializeField] private float playerJumpHeight;
    [SerializeField] private float playerWallSlideSpeed;
    [SerializeField] private float playerDelay;
    [SerializeField] private float jumpBuffer = 0f;
    [SerializeField] private float bufferTime = 0.2f;
    [SerializeField] private int maxJump = 2;
    [SerializeField] private Vector2 wallJumpDirection;
    [SerializeField] private float finalDelay;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip smootieSound;

    void Start()
    {
        playerRigid = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();

        playerStart = false;
        StartCoroutine(PlayerDelay());
    }

    void Update()
{
    // ถ้ากด Space Bar ให้กระโดด
    if (Input.GetKeyDown(KeyCode.Space))
    {
        jumpBuffer = bufferTime;
    }
    else
    {
        jumpBuffer -= Time.deltaTime;
    }

    // ถ้าอยู่บนกำแพงให้สไลด์ลงกำแพงเรื่อยๆ
    if (isWall && !isGround && playerRigid.velocity.y < 0)
    {
        wallSlide();
    }
    else
    {
        isWallSliding = false;
    }

    // รีเซ็ตการกระโดดเมื่อแตะพื้นและกำแพง
    if (isGround && isWall)
    {
        jumpCount = maxJump;
    }

    // กันค่า Smoothie เกิน 1 
    if (Smoothie > 1)
    {
        Smoothie = 1;
    }

    receiveSmootie();
    giveSmootie();
    playerAnimator.SetBool("Idle2", haveSmootie);

    // เช็คสถานะการมี Smoothie อยู่ในตัว
    if (Smoothie == 1)
        haveSmootie = true;
    else if (Smoothie <= 0)
        haveSmootie = false;

    playerAnimator.SetBool("Climp1", isWall && !haveSmootie);
    playerAnimator.SetBool("Climp2", isWall && haveSmootie);
    playerAnimator.SetBool("isWallSliding", isWallSliding);
    playerAnimator.SetBool("isGround", isGround);
    playerAnimator.SetFloat("yVelocity", playerRigid.velocity.y);

    // เดินอัตโนมัติเมื่อถึง Final Point
    if (autoMove)
    {
        Vector2 direction = (finaPoint.position - transform.position).normalized;
        playerRigid.velocity = new Vector2(direction.x * playerSpeed, playerRigid.velocity.y);
        return;
    }

    // ถ้ายังไม่เริ่มหรือเกมจบแล้ว ไม่สามารถควบคุมตัวละครได้
    if (!playerStart || isFinished) return;
        playerRun();
    }

    void FixedUpdate()
    {
        // ถ้าเกมจบแล้วให้หยุด
        if (isFinished) return;

        // ระบบ Jump Buffer
        if (jumpBuffer > 0 && jumpCount > 0)
        {   
            // ถ้าอยู่บนกำแพงให้สามารถกดกระโดดบนกำแพงได้ และรีเซ็ตค่า Buffer
            if (isWall && !isGround)
            {
                wallJump();
            }
            else
            {
                playerJump();
            }

            jumpBuffer = 0;
        }
    }

    // ฟังก์ชันระบบเดิน
    private void playerRun()
    {
        // ถ้าเกาะกำแพงจะไม่สามารถเดินได้
        if (isWall && !isGround) return;

        float horizontal = Input.GetAxis("Horizontal");
        playerRigid.velocity = new Vector2(horizontal * playerSpeed, playerRigid.velocity.y);

        // ถ้าไม่มี Smoothie ในตัวให้เล่นแอนิเมชันการวิ่งของแบบที่ 1
        if (Smoothie == 0 && haveSmootie == false)
        {
            playerAnimator.SetFloat("Run1", Mathf.Abs(horizontal));
            playerAnimator.SetFloat("Run2", 0);
        }
        // ถ้ามี Smoothie ในตัวให้เล่นแอนิเมชันการวิ่งของแบบที่ 2
        else if (Smoothie == 1 && haveSmootie == true)
        {
            playerAnimator.SetFloat("Run2", Mathf.Abs(horizontal));
            playerAnimator.SetFloat("Run1", 0);
        }

        // เก็บทิศทาง
        if (horizontal > 0) facingDirection = 1;
        else if (horizontal < 0) facingDirection = -1;

        // กลับด้าน Sprite
        if (horizontal > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (horizontal < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    // ฟังก์ชันระบบกระโดด
    private void playerJump()
    {
        playerRigid.velocity = new Vector2(playerRigid.velocity.x, playerJumpHeight);
        jumpCount--;
        audioSource.PlayOneShot(jumpSound);

        // แอนิเมชันกระโดดตอนมี Smoothie
        if (haveSmootie)
        {
            playerAnimator.ResetTrigger("Jump2");
            playerAnimator.SetTrigger("Jump2");
        }
        else //แอนิเมชันกระโดดตอนไม่มี Smoothie
        {
            playerAnimator.ResetTrigger("Jump");
            playerAnimator.SetTrigger("Jump");
        }
    }


    // ฟังก์ชันกระโดดเมื่ออยู่บนกำแพง
    private void wallJump()
    {
        isWall = false;
        isWallSliding = false;
        Vector2 direction = new Vector2(wallJumpDirection.x * wallSide, wallJumpDirection.y);
        audioSource.PlayOneShot(jumpSound);
        playerRigid.velocity = Vector2.zero;
        playerRigid.AddForce(direction, ForceMode2D.Impulse);
        jumpCount = 1;
    }

    // ฟังก์ชันสไลด์ลงจากกำแพง
    private void wallSlide()
    {
        if (isWall && !isGround)
        {
            isWallSliding = true;

            playerRigid.velocity = new Vector2(
                playerRigid.velocity.x,
                Mathf.Clamp(playerRigid.velocity.y, -playerWallSlideSpeed, float.MaxValue)
            );
        }
        else
        {
            isWallSliding = false;
        }

        transform.localScale = new Vector3(wallSide, 1, 1);
    }

    // ฟังก์ชันรับน้ำผลไม้ปั่นจากร้านน้ำปั่น
    private void receiveSmootie()
    {
        if (staySmoothieShop && Input.GetKeyDown(KeyCode.F))
        {
            audioSource.PlayOneShot(smootieSound);
            Smoothie = 1;
            Debug.Log("Smoothie = " + Smoothie);
        }
    }

    // ฟังก์ชันให้น้ำผลไม้ปั่นกับ NPC
    private void giveSmootie()
    {
        if (isHuman && Smoothie == 1 && Input.GetKeyDown(KeyCode.F))
        {
            audioSource.PlayOneShot(smootieSound);
            Smoothie = 0;
            useSmoothie = true;
            Debug.Log("Smoothie = " + Smoothie);
        }
    }

    // ฟังก์ชันตรวจจับการชนของ player กับ GameObject
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGround = true;
            jumpCount = maxJump;
        }

        if (other.gameObject.CompareTag("Wall"))
        {
            isWall = true;
            jumpCount = maxJump;

            foreach (ContactPoint2D contact in other.contacts)
            {
                if (contact.normal.x > 0)
                    wallSide = 1;
                else if (contact.normal.x < 0)
                    wallSide = -1;
            }
        }
    }

    // ฟังก์ชันตรวจจับเมื่อ player กับ GameObject ไม่ได้ชนกัน
    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGround = false;
        }

        if (other.gameObject.CompareTag("Wall"))
        {
            isWall = false;

            playerAnimator.SetBool("Climp1", false);

            if (haveSmootie)
            {
                playerAnimator.SetBool("Climp2", false);
            }
        }
    }

    // ฟังก์ชันตรวจจับการชนของ Player กับ GameObject ที่เป็น Trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("SmoothieShop"))
        {
            staySmoothieShop = true;
        }

        if (other.gameObject.CompareTag("Human"))
        {
            isHuman = true;
        }

        if (other.gameObject.CompareTag("FinalPoint"))
        {
            autoMove = true;
            isFinished = true;
        }

        if (other.gameObject.CompareTag("FinalWayPoint"))
        {
            autoMove = false;
    isFinished = true;

    playerRigid.velocity = Vector2.zero;
    playerRigid.constraints = RigidbodyConstraints2D.FreezeAll;

    playerAnimator.ResetTrigger("Jump");
    playerAnimator.ResetTrigger("Jump2");

    playerAnimator.SetFloat("Run1", 0);
    playerAnimator.SetFloat("Run2", 0);
    playerAnimator.SetFloat("yVelocity", 0);

    playerAnimator.SetBool("isGround", true);
    playerAnimator.SetBool("isWallSliding", false);

    StartCoroutine(FinalDelay());
        }
    }

    // ฟังก์ชันตรวจจับ Player เมื่อไม่ชน GameObject
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("SmoothieShop"))
        {
            staySmoothieShop = false;
        }

        if (other.gameObject.CompareTag("Human"))
        {
            isHuman = false;
        }
    }

    // ฟังก์ชันการทำงานตอนชนกำแพง
    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Wall"))
        {
            foreach (ContactPoint2D contact in other.contacts)
            {
                if (contact.normal.x > 0)
                    wallSide = 1;
                else if (contact.normal.x < 0)
                    wallSide = -1;
            }
        }
    }

    // ฟังก์ชันหน่วงเวลาให้ Player ก่อนเริ่มเกม
    IEnumerator PlayerDelay()
    {
        yield return new WaitForSeconds(playerDelay);
        playerStart = true;
    }

    // ฟังก์ชันหน่วงเวลาก่อนเปลี่ยนเป็นคัตซีนสุดท้าย
    IEnumerator FinalDelay()
    {
        yield return new WaitForSeconds(finalDelay);
        sceneFade.ChangeScene("Final");
    }
    }
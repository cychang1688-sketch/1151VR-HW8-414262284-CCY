using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Animator))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 4.5f;
    [SerializeField] float jumpImpulse = 12.3f;
    [SerializeField] AudioSource sound;
    Rigidbody2D body;
    Animator animator;
    CircleCollider2D hit;
    AudioClip jumpTone;
    float input;
    float touchInput;
    bool jumpRequested;
    bool finished;
    float highest;
    float soundCooldown;
    public bool Demo { get; set; }
    public bool Grounded { get; private set; }
    public int Jumps { get; private set; }
    public bool Finished => finished;
    readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];
    ContactFilter2D platformFilter;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        hit = GetComponent<CircleCollider2D>();
        platformFilter = new ContactFilter2D();
        platformFilter.SetLayerMask(1 << 8);
        platformFilter.useTriggers = false;
        jumpTone = MakeTone();
    }

    void Update()
    {
        if (finished)
            return;
        if (!Demo)
        {
            input = Mathf.Abs(touchInput) > .01f ? touchInput : Input.GetAxisRaw("Horizontal");
            if (Input.GetKeyDown(KeyCode.Space))
                jumpRequested = true;
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene("GameScene");
        }
        if (Mathf.Abs(input) > .05f)
            transform.localScale = new Vector3(Mathf.Sign(input), 1, 1);
        animator.SetBool("Moving", Mathf.Abs(input) > .05f && Grounded);
        soundCooldown -= Time.deltaTime;
        highest = Mathf.Max(highest, transform.position.y);
        if (transform.position.y < Mathf.Max(-3.5f, highest - 6f))
        {
            if (Demo)
                Debug.LogError("HW8_DEMO_FALL");
            SceneManager.LoadScene("GameScene");
        }
    }

    void FixedUpdate()
    {
        if (finished)
            return;
        Grounded = body.linearVelocity.y <= .08f
            && hit.Cast(Vector2.down, platformFilter, groundHits, .075f) > 0;
        body.linearVelocity = new Vector2(Mathf.Clamp(input,-1,1)*speed, body.linearVelocity.y);
        if (jumpRequested && Grounded)
        {
            body.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
            Jumps++;
            Grounded = false;
            if (soundCooldown <= 0)
            {
                sound.PlayOneShot(jumpTone);
                soundCooldown = .12f;
            }
            if (Demo) Debug.Log($"HW8_JUMP: {Jumps}, y={transform.position.y:F2}");
        }
        jumpRequested = false;
    }

    public void SetDemoInput(float horizontal, bool jump)
    {
        input = Mathf.Clamp(horizontal,-1,1);
        jumpRequested |= jump;
    }

    public void SetTouch(float direction) => touchInput = direction;
    public void RequestJump() => jumpRequested = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (finished || !other.CompareTag("Finish"))
            return;
        finished = true;
        Debug.Log($"HW8_CLEAR: jumps={Jumps}, height={transform.position.y:F2}");
        SceneManager.LoadScene("ClearScene");
    }

    static AudioClip MakeTone()
    {
        const int rate = 22050;
        var data = new float[5513];
        float angle = 0;
        for (int i=0;i<data.Length;i++)
        {
            float t=(float)i/data.Length;
            angle+=Mathf.Lerp(430,780,t)*2*Mathf.PI/rate;
            data[i]=Mathf.Sin(angle)*Mathf.Min(t*35,1)*(1-t)*.15f;
        }
        var clip=AudioClip.Create("Cloud Jump",data.Length,1,rate,false);
        clip.SetData(data,0);
        return clip;
    }
}

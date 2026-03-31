using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // reference ke bisa lompat, apakah lagi lompat, apakah udah mati
    public bool canJump, isJump, isDead;

    // reference ke rigidbody sama collidernya
    private Rigidbody rb;
    private CapsuleCollider collider;

    // target loncatnya sama target glassnya
    public Transform targetJump;
    public Glass targetJumpGlass;

    // sekarang lagi di glass yang mana
    public int currentGlass;

    // reference ke animatornya
    public Animator animator;

    // ragdollnya
    public Transform ragdollHips;
    // playerbody sama ragdollbody
    public GameObject realBody, ragdollBody;

    // reference camerafollownya
    public CameraFollow camFollow;

    // reference ke audio nya
    public AudioClip jumpSFX, fallSFX, screamSFX, glassBreakSFX;
    // reference ke audio sourcenya
    public AudioSource audioSource;

    // reference ke tulisan youwin nya
    public GameObject youWinText;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<CapsuleCollider>();
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // kalau pencek a atau left arrow maka kekiri
        // sebaliknya kekanan
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) PressJump(false);
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) PressJump(true);

        Jump();
    }

    // lompat
    private void PressJump(bool jumpToRight)
    {
        if (!canJump || isJump) return; // kalau lagi lompat atau gabisa lompat maka skip

        // lagi lompat maka gabisa lompat lagi
        canJump = false;

        // start coroutinenya
        StartCoroutine(PressJumpCoroutine(jumpToRight));
        IEnumerator PressJumpCoroutine(bool jumpToRight)
        {
            // play animasi jumpnya
            animator.SetTrigger("Jump");

            yield return new WaitForSeconds(0.5f);

            // play audio jump
            audioSource.PlayOneShot(jumpSFX);

            // lagi lompat
            isJump = true;

            rb.velocity = Vector3.up * 8;

            // kalau udah nyampe di akhir maka
            if (currentGlass >= BridgeManager.instance.totalRow)
            {
                // udah menang, nyalain tulisannya
                youWinText.SetActive(true);

                // targetnya adalah goalnya
                targetJump = BridgeManager.instance.goalTransform;

                yield break; // keluar dari coroutinenya
            }

            // kalau dia memutuskan tuk lompat kekanan, maka
            if (jumpToRight)
            {
                //ambil targetnya yaitu yang dikanan
                targetJump = BridgeManager.instance.glasses[currentGlass, 1].transform;
            }
            else
            {
                //ambil targetnya yaitu yang dikiri
                targetJump = BridgeManager.instance.glasses[currentGlass, 0].transform;
            }

            // setelah itu ambil script glass
            targetJumpGlass = targetJump.GetComponent<Glass>();

            // setelah lompat maka nambah current glassnya
            currentGlass++;
        }
    }

    private void Jump()
    {
        // beneran ngejump nya
        // kalau nggak jump, maka skip
        if (!isJump) return;

        // bikin biar playernya menuju ke targetnya
        transform.position = Vector3.MoveTowards(transform.position, targetJump.position, 5 * Time.deltaTime);

        // kalau udah nyampe alias jaraknya udah kurang dari 1
        if (Vector3.Distance(transform.position, targetJump.position) < 1)
        {
            // udah lompat, maka balik ke idle lagi
            animator.SetTrigger("Idle");

            // cek apakah kacanya pecah apa kaga
            CheckGlass();
        }
    }

    private void CheckGlass()
    {
        // kalau pecah maka
        if (targetJumpGlass.isBrokenGlass)
        {
            // kacane pecah dan player teriak
            audioSource.PlayOneShot(glassBreakSFX);
            audioSource.PlayOneShot(screamSFX);

            isJump = false;
            canJump = false;
            Debug.LogWarning("kaca pecah coy");

            // jatoh
            animator.SetTrigger("Fall");

            targetJumpGlass.BreakGlass();

            // ubah tinggi dari collidernya biar player kita bisa berbaring ketika jatoh
            collider.height = 1f;
        }
        else
        {
            // udah gak lompat dan bisa lompat lagi
            isJump = false;
            canJump = true;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Floor"))
        {
            Death();
        }
    }

    private void Death()
    {
        // pas player nya jatuh nyentuh lantai
        audioSource.PlayOneShot(fallSFX);

        // pas mati matikan tubuh asli, nyalakan ragdoll
        realBody.SetActive(false);
        ragdollBody.SetActive(true);

        // arahkan kameranya tuk melihat ragdollnya
        camFollow.playerTarget = ragdollHips;

        // panggil coroutinenya
        StartCoroutine(RestartGame());

        // bikin coroutine untuk restart gamenya
        IEnumerator RestartGame()
        {
            yield return new WaitForSeconds(3);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

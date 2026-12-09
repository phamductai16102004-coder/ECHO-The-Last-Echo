
using UnityEngine;
using System.Collections;

public class HintObject : MonoBehaviour
{
    [Header("References")]
    public GameObject hintText;
    public ActivationVisual activationVisual;

    [Header("Hint Settings")]
    public float displayDuration = 5f;

    [Header("Runtime Status")]
    public bool isRevealed;

    private Coroutine hideCoroutine;

    void Awake()
    {
        if (activationVisual == null)
        {
            activationVisual =
                GetComponent<ActivationVisual>();
        }

        if (hintText != null)
        {
            hintText.SetActive(false);
        }

        isRevealed = false;
    }

    void Start()
    {
        HideHint();
    }

    public void RevealHint()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        isRevealed = true;

        // Hien thi noi dung goi y
        if (hintText != null)
        {
            hintText.SetActive(true);
        }

        // Chuyen den sang mau goc
        if (activationVisual != null)
        {
            activationVisual.Activate();
        }

        hideCoroutine =
            StartCoroutine(HideAfterDelay());

        Debug.Log("HINT REVEALED!");
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(
            displayDuration
        );

        HideHint();

        hideCoroutine = null;
    }

    public void HideHint()
    {
        isRevealed = false;

        // An noi dung goi y
        if (hintText != null)
        {
            hintText.SetActive(false);
        }

        // Chuyen den ve trang den
        if (activationVisual != null)
        {
            activationVisual.Deactivate();
        }
    }

    void OnDisable()
    {
        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
            hideCoroutine = null;
        }

        HideHint();
    }
}

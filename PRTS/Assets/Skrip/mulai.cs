using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
public class Mulai : MonoBehaviour
{
    public main main;
    public Animator Logo;
    public TextMeshProUGUI text;
    private Animator textanim;
    public GameObject PRTS;
    public Image bg;
    bool isStarted;
    public GameObject loading;
    private Animator loadinganim;
    public TextMeshProUGUI initialize;
    private bool init;
    private GameObject initial;
    public AudioSource player;
    public AudioClip[] dataaudio;
    private GameObject background;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textanim = text.GetComponent<Animator>();
        loadinganim = loading.GetComponent<Animator>();
        initial = initialize.GameObject();
        background = bg.GameObject();
    }

    // Update is called once per frame
    void Update()
    {
        if (main.start && !isStarted)
        {
            isStarted = true;
            Logo.SetBool("IsStart", true);
            textanim.SetBool("IsStart", true);
            StartCoroutine(des());
        }
    }

    IEnumerator des()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(text);
        loading.SetActive(true);
        initial.SetActive(true);
        StartCoroutine(animatetext());
        yield return new WaitForSeconds(1.5f);
        init = true;
        loadinganim.SetTrigger("Load");
        yield return new WaitForSeconds(0.7f);
        Destroy(initialize);
        Destroy(loading);
        StartCoroutine(bgfall());
        PRTS.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        player.resource = dataaudio[0];
        player.Play();
        background.SetActive(false);
    }

    IEnumerator animatetext()
    {
        while (!init)
        {
            initialize.SetText("Initializing");
            yield return new WaitForSeconds(0.3f);
            initialize.SetText("Initializing.");
            yield return new WaitForSeconds(0.3f);
            initialize.SetText("Initializing..");
            yield return new WaitForSeconds(0.3f);
            initialize.SetText("Initializing...");
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator bgfall()
    {
        while (bg.fillAmount > 0)
        {
            bg.fillAmount -= Time.deltaTime * 2f;
            yield return null;
        }
    }
}

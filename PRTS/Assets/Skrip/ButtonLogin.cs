using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ButtonLogin : MonoBehaviour
{
    public GameObject bg;
    public Animator logo;
    public Animator PRTS;

    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void login()
    {
        String user = usernameInput.text;
        String pass = passwordInput.text;

        Debug.Log(user);
        Debug.Log(pass);

        if (user == "Tyas Alvita Mulyani" && pass == "I Love Her")
        {
            StartCoroutine(process(2));
        }
        else if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(pass))
        {
            StartCoroutine(process(1));
        }

        user = null;
        pass = null;
    }

    IEnumerator process(int index)
    {
        bg.SetActive(true);
        StartCoroutine(bgup());
        yield return new WaitForSeconds(0.5f);
        logo.SetTrigger("exit");
        PRTS.SetTrigger("end");
        yield return new WaitForSeconds(2.5f);
        SceneManager.LoadScene(index);
    }

    IEnumerator bgup()
    {
        Image background = bg.GetComponent<Image>();
        while (background.fillAmount < 1)
        {
            background.fillAmount += Time.deltaTime * 2f;
            yield return null;
        }
    }
}

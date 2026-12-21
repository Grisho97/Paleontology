using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class StartScreenContntroller : GameStage
{
    [SerializeField]
    Button startGameButton;
    [SerializeField]
    bool anableWaitMode;
    [SerializeField]
    GameObject startScreen;
    IEnumerator DelayedDisapereance()
    {
        yield return new WaitForSeconds(0.75f);
        startScreen.SetActive(false);
    }
    IEnumerator AnableStartScreen()
    {
        yield return new WaitForSeconds(10f);
        startScreen.SetActive(true);
    }
    public void DisableStartScreen()
    {
        if(anableWaitMode)
        StartCoroutine(AnableStartScreen());
    }
    void Awake()
    {
        startGameButton.onClick.AddListener(() => Finish());
    }

    void Update()
    {
        
    }

    public override void Exit()
    {
        startScreen.GetComponent<Animator>().SetTrigger("Off");
        StartCoroutine(DelayedDisapereance());
    }

    public override void Enter()
    {
        startScreen.SetActive(true);
        startScreen.GetComponent<Animator>().SetTrigger("On");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControllerTabs : MonoBehaviour
{
    public Image[] tabButtons;
    public GameObject[] tabs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void ActivateTab(int tabNo)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
          tabs[tabNo].SetActive(true); 
        }
    }
    public void CloseTab(int tabNo)
    {
        if (tabNo >= 0 && tabNo < tabs.Length)
        {
            tabs[tabNo].SetActive(false);
        }
    }

    public void OnAndOffTab(int tabNo)
    {
        if (tabNo >= 0 && tabNo < tabs.Length)
        {
            bool currentState = tabs[tabNo].activeSelf;
            tabs[tabNo].SetActive(!currentState);
        }
    }
}

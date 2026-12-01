using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.UI;


[Serializable]
public class NextList
{
    public string name;
    public GameObject[] EmailList;
    public GameObject[] RequestList;
    public GameObject[] ArticleList;
}

public class NextRequest : MonoBehaviour
{
    public static NextRequest instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    [SerializeField] private List<NextList> targetList = new List<NextList>();

    public int RequestCompleted;
    public int previousIndex;


    public void StartGame()
    {
        StartCoroutine(CheckEmails(0, 2));
    }

    public void ChecktoSendEmails(int index, float waitTime)
    {
        if (index < 0||index >= targetList.Count || targetList[index] == null ) return;
        previousIndex = index;
        StartCoroutine(CheckEmails(index, waitTime));
    }

    public void CompletedRequests(int index, float waitTime)
    {
        if (index < 0 || index >= targetList.Count)
        {
            Debug.LogError("invalid index");
            return;
        }

        RequestCompleted++;
        Debug.Log(index + ":" + waitTime);
        Debug.Log(targetList[previousIndex].RequestList.Length + "requestCount");
        if (targetList[previousIndex].RequestList.Length <= RequestCompleted)
        {
            Debug.Log("All requests completed");
            RequestCompleted = 0;
            StartCoroutine(CheckEmails(index, waitTime));
        }
    }

    private IEnumerator CheckEmails(int index, float waitTime)
    {
        if (targetList == null || index < 0 || index >= targetList.Count || targetList[index] == null) yield break;

        yield return new WaitForSeconds(waitTime);
        
        foreach (GameObject item in targetList[index].ArticleList)
        {
            item.SetActive(true);

            var button = item.GetComponent<Button>();
            if (!button.interactable)
            {
                button.interactable = true;
            }
        }

        yield return StartCoroutine(ActivateItem(targetList[index].RequestList));
        yield return StartCoroutine(ActivateItem(targetList[index].EmailList));
    }

    private IEnumerator ActivateItem(IEnumerable<GameObject> items)
    {
        foreach (GameObject item in items)
        {
            if (item == null) continue;
            item.SetActive(true);
            AudioManager.OnAudioCallEvent?.Invoke("button1");
            Notice.OnNotificationUpdateAction?.Invoke(+1);
            yield return new WaitForSeconds(1);
        }
    }

    public void IncreaseCountOfRequestsDone()
    {
        Debug.Log("IncreaseCountOfRequestsDone");
    }
}
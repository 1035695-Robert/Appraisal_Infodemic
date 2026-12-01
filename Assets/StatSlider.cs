using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;


public static class Stats
{
    public static int correct;
    public static int incorrect;
    public static int totalRequests;

    public static int Correct
    {
        get => correct;
        set => correct = value;
    }

    public static int Incorrect
    {
        get => incorrect;
        set => incorrect = value;
    }

    public static int TotalRequests
    {
        get => totalRequests;
        set => totalRequests = value;
    }

    public static void CheckAnswers(string requestState)
    {
        totalRequests++;
        switch (requestState)
        {
            case "Correct":
                Correct++;
                break;
            case "Incorrect":
                Incorrect++;
                break;
        }
        StatSlider.OnUpdateStats?.Invoke();
        
    }
}

public class StatSlider : MonoBehaviour
{

    public static Action OnUpdateStats;
    public Slider correctSlider;
    public Slider IncorrectSlider;


    private void OnEnable()
    {
        OnUpdateStats += SetStats;
        SetStats();
    }

    public void SetStats()
    {
        Debug.Log("set statistics");

        if (Stats.totalRequests == 0) return;
        correctSlider.maxValue = Stats.totalRequests;
        correctSlider.value = Stats.correct;
        
        IncorrectSlider.maxValue = Stats.TotalRequests;
        IncorrectSlider.value = Stats.incorrect;
    }

    private void OnDisable()
    {
        OnUpdateStats -= SetStats;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class LevelManager : MonoBehaviour
{
    [SerializeField, Tooltip("The start/finish line.")]
    private Collider startLineCollider;
    [SerializeField, Tooltip("The list of checkpoints.")]
    private GameObject[] checkPointList;
    private int _gameState = -1;
    private int _checkPointNum;

    private float _startTime;
    private bool _isPlaying;
    [SerializeField] private TMP_Text timerText;


    void Awake()
    {
        _checkPointNum = checkPointList.Length;
        foreach (GameObject checkPoint in checkPointList)
            checkPoint.SetActive(false);
    }

    private void Update()
    {
        if (_isPlaying)
        {
            UpdateTimer();
        }
    }


    public void LoadCheckPoint()
    {
        if (_gameState == _checkPointNum)
        {
            Debug.Log("Finish!");
            startLineCollider.enabled = false;
            _isPlaying = false;
            return;
        }

        Debug.Log($"Game State: {_gameState}");
        if (_gameState == -1)
        {
            startLineCollider.enabled = false;
            _startTime = Time.time;
            _isPlaying = true;
        }
        else
            checkPointList[_gameState].SetActive(false);

        _gameState++;

        if (_gameState == _checkPointNum)
            startLineCollider.enabled = true;
        else
            checkPointList[_gameState].SetActive(true);
    }

    void UpdateTimer()
    {
        float currentTime = Time.time - _startTime;
        currentTime = Mathf.Max(0, currentTime);
        int minute = (int)(currentTime / 60);
        float second = currentTime % 60;
        timerText.text = $"{minute}:{second:00.00}";
    }

}


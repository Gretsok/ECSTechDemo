using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BootMenuManager : MonoBehaviour
{
    [SerializeField]
    private Button _monoBehaviourButton;

    [SerializeField] 
    private Button _burstOnlyButton;

    [SerializeField] 
    private Button _fullEcsButton;

    private void Awake()
    {
        _monoBehaviourButton.onClick.AddListener(HandleMonoBehaviourButtonClicked);
        _burstOnlyButton.onClick.AddListener(HandleBurstOnlyButtonClicked);
        _fullEcsButton.onClick.AddListener(HandleFullEcsButtonClicked);
    }

    private void HandleMonoBehaviourButtonClicked()
    {
        SceneManager.LoadSceneAsync("MonoBehaviourDemoScene");
    }

    private void HandleBurstOnlyButtonClicked()
    {
        SceneManager.LoadSceneAsync("BurstOnlyDemoScene");
    }

    private void HandleFullEcsButtonClicked()
    {
        SceneManager.LoadSceneAsync("FullEcsDemoScene");
    }
}


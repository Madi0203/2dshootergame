using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ShowSettings : MonoBehaviour
{
    public GameObject SettingsCanvas;
    public GameObject SelectedButton;
    public GameObject DefaultButton;

    public void ShowSettingsCanvas()
    {
        SettingsCanvas.SetActive(true);
        EventSystem.current.SetSelectedGameObject(SelectedButton);
    }

    public void HideSettingsCanvas()
    {
        SettingsCanvas.SetActive(false);
        EventSystem.current.SetSelectedGameObject(DefaultButton);
    }
}

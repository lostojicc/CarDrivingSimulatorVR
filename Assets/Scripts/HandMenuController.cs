using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandMenuController : MonoBehaviour
{
    [SerializeField] private Button exitButton;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private TextMeshProUGUI areYouSureText;

    void Start()
    {
        exitButton.onClick.AddListener(HandleExitClick);      
        yesButton.onClick.AddListener(HandleYesClick);
        noButton.onClick.AddListener(HandleNoClick);
    }

    private void HandleExitClick() {
        exitButton.gameObject.SetActive(false);
        yesButton.gameObject.SetActive(true);
        noButton.gameObject.SetActive(true);
        areYouSureText.gameObject.SetActive(true);
    }

    private void HandleNoClick() {
        exitButton.gameObject.SetActive(true);
        yesButton.gameObject.SetActive(false);
        noButton.gameObject.SetActive(false);
        areYouSureText.gameObject.SetActive(false);
    }

    private void HandleYesClick() {
        AppManager.Instance.Exit();
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class ResultPanel : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private string nextSceneName;

    public void Show()
    {
        panel.gameObject.SetActive(true);
        panel.DOAnchorPosY(0, 0.3f).From(new Vector2(0, -300));
    }

    public void LoadNextLevel()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}

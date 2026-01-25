using UnityEngine;

public class _GameManager : MonoBehaviour
{
    [SerializeField] private LevelValidator validator;
    [SerializeField] private ResultPanel resultPanel;
    [SerializeField] private DragHandler[] dragHandlers;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip swapClip;
    [SerializeField] private AudioClip winClip;

    public void OnMoveFinished(bool didSwap)
    {
        if (didSwap)
            audioSource.PlayOneShot(swapClip);

        if (validator.IsSolved())
        {
            foreach (var d in dragHandlers)
                d.DisableDrag();

            audioSource.PlayOneShot(winClip);
            resultPanel.Show();
        }
    }
}

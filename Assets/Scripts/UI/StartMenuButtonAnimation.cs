using DG.Tweening;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Linq;

public class StartMenuButtonAnimation : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private List<CanvasGroup> buttons;
    private bool _onClick = false;

    private void Update()
    {
        if (PlayerInputController.Instance.IsAnyButtonPressed && !_onClick)
        {
            image.DOFade(1f, 1f).
                SetEase(Ease.Linear).
                OnComplete(() => StartButtonTween());
            _onClick = true;
        }
    }

    private void StartButtonTween()
    {
        Sequence sequence = DOTween.Sequence();

        foreach (var button in buttons)
        { 
            sequence.Append(button.DOFade(1f, 0.5f));
            sequence.Join(button.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0), 0.5f));
        }

        sequence.AppendInterval(0.5f);
        sequence.Play();
    }
}

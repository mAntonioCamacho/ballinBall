using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TransitionManager : MonoBehaviour
{
    #region Camera Fade Variables
        [SerializeField] private Image _fadeScreenImage;
        [SerializeField] private GameObject _imageObject;
    #endregion

    public static event Action DisableInput;
    public static event Action EnableInput;
    private bool _isTransitioning = false;

    private void OnEnable()
    {
        CheckpointManager.StartTransition += FadeToBlack;
    }


    private void OnDisable()
    {
        CheckpointManager.StartTransition -= FadeToBlack;
    }


    public void FadeToBlack(Action callback)
    {
        if(_isTransitioning)
            return;
        DisableInput?.Invoke();
        StartCoroutine(FadeScreenToBlack(callback));
    }

    #region Camera Fade Logic
        IEnumerator FadeScreenToBlack(Action callback)
        {
            _isTransitioning = true;
            StartCoroutine(FadeIn());
            yield return new WaitForSeconds(2.5f);
            callback();
            yield return null;
            StartCoroutine(FadeOut());
        }


        public IEnumerator FadeOut(float fadeDuration = 1)
        {
            float fadeTimer = 0;
            Color c = _fadeScreenImage.color;
            while(fadeTimer < fadeDuration)
            {
                yield return null;
                fadeTimer += .008f;
                c.a = 1.0f - Mathf.Clamp01(fadeTimer/fadeDuration);
                _fadeScreenImage.color = c;
            }
            _imageObject.SetActive(false);
            _isTransitioning = false;
            EnableInput?.Invoke();
        }


        public IEnumerator FadeIn(float fadeDuration = 1)
        {
            _imageObject.SetActive(true);
            float fadeTimer = 0;
            Color c = _fadeScreenImage.color;
            while(fadeTimer < fadeDuration)
            {
                yield return null;
                fadeTimer += .008f;
                c.a = Mathf.Clamp01(fadeTimer/fadeDuration);
                _fadeScreenImage.color = c;
            }
            
        }
    #endregion
}

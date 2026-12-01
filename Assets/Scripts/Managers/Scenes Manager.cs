using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public static ScenesManager Instance;

    #region Transition events
    public StartupLevelManager onStartOfLevel;
    public TransitionManager transitionManager;
    #endregion
    private AsyncOperation nextLevelOp;
    // counter for all scenes : will probably be changed to make adjustments - right now it loads the 'second' scene in the build
    // but if we have a main menu that takes index 0, then it will have to change otherwise we load into first level again 
    // when player already beat it --- or we can call ChangeToNextLevel from main menu but we'll see
    private int _sceneIndex = 1;
    // Start is called before the first frame update
    void Awake()
    {
        if(Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
    }
    
    public void ChangeToNextLevel()
    {
        StartCoroutine(ChangeBetweenScenes());
    }

    private IEnumerator ChangeBetweenScenes()
    {
        // fade in the black screen image (do it for 2 secs or floats? pretty sure seconds)
        yield return transitionManager.FadeIn(1f);
        // start to load the level
        nextLevelOp = SceneManager.LoadSceneAsync(_sceneIndex++, LoadSceneMode.Single);
        nextLevelOp.allowSceneActivation = false;
        // allow scene to load in 90% in and wait
        yield return new WaitUntil(() => nextLevelOp.progress >= .09f);
        // go to next level
        nextLevelOp.allowSceneActivation = true;
        yield return new WaitUntil(() => nextLevelOp.isDone);
        yield return null;
        // set position
        onStartOfLevel.SetBeginningPosition();
        yield return transitionManager.FadeOut(3f);
        // should be at the spot?
    }

    private IEnumerator LoadTheFirstLevel()
    {
        yield return transitionManager.FadeIn(2f);
        AsyncOperation firstLevelOp = SceneManager.LoadSceneAsync(1, LoadSceneMode.Single);
        firstLevelOp.allowSceneActivation = false;

        yield return new WaitUntil(() => firstLevelOp.progress >= .09f);

        firstLevelOp.allowSceneActivation = true;
        yield return null;
        onStartOfLevel.SetBeginningPosition();
        yield return transitionManager.FadeOut(2f);

    }
}

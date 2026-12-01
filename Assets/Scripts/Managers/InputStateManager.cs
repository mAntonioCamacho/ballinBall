using UnityEngine;

public class InputStateManager : MonoBehaviour
{
    [SerializeField] PlayerInput inputScript;
    [SerializeField] TransitionManager inputTransitionScript;
    [SerializeField] PauseMenuManager inputPauseScript;


    void Awake()
    {
        PauseMenuManager.DisableInputs += DisableInput;
        PauseMenuManager.DisableInputs += DisableTransitionInput;
        PauseMenuManager.EnableInputs += EnableInput;
        PauseMenuManager.EnableInputs += EnableTransitionInput;

        TransitionManager.DisableInput += DisableInput;
        TransitionManager.DisableInput += DisablePauseInput;
        TransitionManager.EnableInput += EnableInput;
        TransitionManager.EnableInput += EnablePauseInput;
    }


    private void OnDisable()
    {
        PauseMenuManager.DisableInputs -= DisableInput;
        PauseMenuManager.DisableInputs -= DisableTransitionInput;
        PauseMenuManager.EnableInputs -= EnableInput;
        PauseMenuManager.EnableInputs -= EnableTransitionInput;

        TransitionManager.DisableInput -= DisableInput;
        TransitionManager.DisableInput -= DisablePauseInput;
        TransitionManager.EnableInput -= EnableInput;
        TransitionManager.EnableInput -= EnablePauseInput;
    }


    #region Player Input Enable/Disable
    private void EnableInput()
        {
            inputScript.enabled = true;
        }
        private void DisableInput()
        {
            inputScript.enabled = false;
        }


    #endregion

    
    #region Transition Input Enable/Disable
        private void EnableTransitionInput()
        {
            inputTransitionScript.enabled = true;
        }
        private void DisableTransitionInput()
        {
            inputTransitionScript.enabled = false;
        }


    #endregion


    #region Pause Input Enable/Disable
        private void EnablePauseInput()
        {
            inputPauseScript.enabled = true;
        }
        private void DisablePauseInput()
        {
            inputPauseScript.enabled = false;
        }


    #endregion


}

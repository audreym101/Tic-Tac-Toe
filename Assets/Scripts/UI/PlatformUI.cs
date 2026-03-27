using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles platform-specific UI visibility using Unity conditional compilation.
/// - Quit button hidden on WebGL (can't quit a browser tab)
/// - Mobile hint shown only on Android
/// </summary>
public class PlatformUI : MonoBehaviour
{
    public GameObject quitButton;      // Hide on WebGL
    public GameObject mobileHint;      // Show only on Android

    void Start()
    {
#if UNITY_WEBGL
        if (quitButton != null) quitButton.SetActive(false);
#endif

#if UNITY_ANDROID
        if (mobileHint != null) mobileHint.SetActive(true);
#else
        if (mobileHint != null) mobileHint.SetActive(false);
#endif
    }

    public void QuitGame()
    {
#if !UNITY_WEBGL
        Application.Quit();
#endif
    }
}

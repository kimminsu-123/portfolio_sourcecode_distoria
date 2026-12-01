using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace ProjectAAA.Intro
{
    public class VideoIntroScene : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private string nextSceneName = "IntroScene";

        private bool _isLoading;

        private void Start()
        {
            videoPlayer.Play();
        }

        private void Update()
        {
            if (_isLoading)
            {
                return;
            }
            
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _isLoading = true;
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}

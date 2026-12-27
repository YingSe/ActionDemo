
    using System.Collections;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class AdditiveMainSceneLoader : MonoBehaviour
    {
        [SerializeField]private string sceneName="MainScene";

        private IEnumerator Start()
        {
            yield return SceneManager.LoadSceneAsync(sceneName,LoadSceneMode.Additive); //叠加模式
        }
    }

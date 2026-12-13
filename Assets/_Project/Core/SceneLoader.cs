using UnityEngine.SceneManagement;

namespace AmbivalentSolipsism.Core
{
    public sealed class SceneLoader
    {
        public void Load(string sceneName)
        {
            if (!string.IsNullOrEmpty(sceneName)) SceneManager.LoadScene(sceneName);
        }

        public AsyncOperationPlaceholder LoadAsync(string sceneName)
        {
            return new AsyncOperationPlaceholder(SceneManager.LoadSceneAsync(sceneName));
        }

        public sealed class AsyncOperationPlaceholder
        {
            public readonly UnityEngine.AsyncOperation Operation;
            public AsyncOperationPlaceholder(UnityEngine.AsyncOperation operation) { Operation = operation; }
            public bool IsDone { get { return Operation == null || Operation.isDone; } }
        }
    }
}

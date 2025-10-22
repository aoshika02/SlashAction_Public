using UnityEngine;
using UniRx;
using UnityEngine.SceneManagement;

public class RetartButton : MonoBehaviour
{
    void Start()
    {
        InputManager.Instance.OnTapped.Subscribe(x =>
        {
            if (x == null) return;
            if (x == gameObject)
            {
                SceneManager.LoadSceneAsync(0);
            }
        }).AddTo(this);
    }


}

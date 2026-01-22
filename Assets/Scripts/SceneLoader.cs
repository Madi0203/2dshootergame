using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Название сцены для загрузки (можно задать в инспекторе)
    public string sceneToLoad;

    public void LoadScene()
    {
        // Загружаем указанную сцену
        SceneManager.LoadScene(sceneToLoad);
    }

    // Или альтернативный метод с прямым указанием названия
    public void LoadGameScene()
    {
        SceneManager.LoadScene("Game");
    }
}
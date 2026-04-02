using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    // Tên của scene vẽ 3D bạn đã cung cấp trong EditorBuildSettings
    private string drawingScene = "SampleScene"; 

    public void StartLesson(int lessonIndex)
    {
        // Lưu lại bài học người dùng chọn (tùy chọn mở rộng)
        PlayerPrefs.SetInt("SelectedLesson", lessonIndex);
        
        // Chuyển sang scene vẽ
        SceneManager.LoadScene(drawingScene);
    }

    public void QuitApp()
    {
        Application.Quit();
    }
}
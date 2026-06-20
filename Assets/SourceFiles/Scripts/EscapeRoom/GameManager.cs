using UnityEngine;

namespace EscapeRoom
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private InteractionHUD hud;
        [SerializeField] private bool pauseOnWin = true;

        public void Win()
        {
            if (hud != null) hud.ShowWin();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (pauseOnWin) Time.timeScale = 0f;
        }
    }
}

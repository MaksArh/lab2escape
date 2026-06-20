using UnityEngine;

namespace EscapeRoom
{
    // Win state: show the win panel and free the cursor. Wire DoorLock.onOpened
    // to Win().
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

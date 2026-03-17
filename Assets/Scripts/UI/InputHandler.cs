using UnityEngine;
using RandomTD.Managers;

namespace RandomTD.UI
{
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] Camera mainCamera;

        void Start()
        {
            if (mainCamera == null) mainCamera = Camera.main;
        }

        void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentScreen != ScreenState.Game) return;
            HandleKeyboard();
        }

        void HandleKeyboard()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                GameManager.Instance.OnSummon();

            if (Input.GetKeyDown(KeyCode.P))
                GameManager.Instance.OnTogglePause();

            if (Input.GetKeyDown(KeyCode.A))
                GameManager.Instance.OnToggleAutoSummon();

            if (Input.GetKeyDown(KeyCode.S))
                GameManager.Instance.OnSell();

            if (Input.GetKeyDown(KeyCode.U))
                GameManager.Instance.OnLevelUp();

            if (Input.GetKeyDown(KeyCode.Q))
                GameManager.Instance.OnUpgradeSummonProb();

            if (Input.GetKeyDown(KeyCode.Tab))
                GameManager.Instance.OnSkipWave();

            if (Input.GetKeyDown(KeyCode.Alpha1))
                GameManager.Instance.OnSetSpeed(1f);
            if (Input.GetKeyDown(KeyCode.Alpha2))
                GameManager.Instance.OnSetSpeed(2f);
            if (Input.GetKeyDown(KeyCode.Alpha3))
                GameManager.Instance.OnSetSpeed(3f);

            if (Input.GetKeyDown(KeyCode.R))
                GameManager.Instance.RestartGame();
        }
    }
}

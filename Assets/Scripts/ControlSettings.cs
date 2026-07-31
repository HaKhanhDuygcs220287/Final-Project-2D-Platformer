using UnityEngine;
using TMPro;

public class ControlSettings : MonoBehaviour
{
    public static ControlSettings Instance;

    [Header("Default Keys")]
    public KeyCode defaultLeft = KeyCode.A;
    public KeyCode defaultRight = KeyCode.D;
    public KeyCode defaultJump = KeyCode.Space;

    [Header("Current Keys")]
    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;

    [Header("UI")]
    public GameObject settingsPanel;
    public GameObject mainMenuPanel;     // <<< THÊM
    public TMP_Text leftKeyText;
    public TMP_Text rightKeyText;
    public TMP_Text jumpKeyText;
    public TMP_Text listenText;

    private string waitingForAction = "";
    private bool isListening = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Ensure this component is on a root GameObject before DontDestroyOnLoad
            if (transform.parent != null)
            {
                Debug.Log("[ControlSettings] Detaching from parent to persist across scenes.");
                transform.SetParent(null);
            }

            DontDestroyOnLoad(gameObject);
            Debug.Log("[ControlSettings] Persisting ControlSettings across scenes.");
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        LoadKeys();
    }

    private void Start()
    {
        UpdateUI();

        if (listenText != null)
            listenText.gameObject.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    private void Update()
    {
        if (!isListening)
            return;

        if (Input.anyKeyDown)
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    // Ignore mouse buttons and joystick buttons when rebinding
                    if (key == KeyCode.Escape)
                        return;

                    if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
                        continue;

                    if (key.ToString().StartsWith("Joystick"))
                        continue;

                    SetKey(waitingForAction, key);

                    isListening = false;

                    if (listenText != null)
                        listenText.gameObject.SetActive(false);

                    UpdateUI();
                    SaveKeys();

                    Debug.Log($"[ControlSettings] Rebound {waitingForAction} -> {key}");

                    break;
                }
            }
        }
    }

    //=========================
    // OPEN SETTINGS
    //=========================
    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
    }

    //=========================
    // CLOSE SETTINGS
    //=========================
    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        isListening = false;

        if (listenText != null)
            listenText.gameObject.SetActive(false);
        // Ensure keys are saved when closing settings UI
        SaveKeys();
        Debug.Log("[ControlSettings] Settings closed - keys saved.");
    }

    public void RebindLeft()
    {
        StartListening("Left");
    }

    public void RebindRight()
    {
        StartListening("Right");
    }

    public void RebindJump()
    {
        StartListening("Jump");
    }

    public void ResetDefaults()
    {
        leftKey = defaultLeft;
        rightKey = defaultRight;
        jumpKey = defaultJump;

        SaveKeys();
        UpdateUI();
    }

    private void StartListening(string action)
    {
        waitingForAction = action;
        isListening = true;

        if (listenText != null)
        {
            listenText.gameObject.SetActive(true);
            listenText.text = "Press a key...";
        }
    }

    private void SetKey(string action, KeyCode key)
    {
        switch (action)
        {
            case "Left":
                leftKey = key;
                break;

            case "Right":
                rightKey = key;
                break;

            case "Jump":
                jumpKey = key;
                break;
        }
    }

    private void UpdateUI()
    {
        if (leftKeyText != null)
            leftKeyText.text = leftKey.ToString();

        if (rightKeyText != null)
            rightKeyText.text = rightKey.ToString();

        if (jumpKeyText != null)
            jumpKeyText.text = jumpKey.ToString();
    }

    private void SaveKeys()
    {
        PlayerPrefs.SetInt("LeftKey", (int)leftKey);
        PlayerPrefs.SetInt("RightKey", (int)rightKey);
        PlayerPrefs.SetInt("JumpKey", (int)jumpKey);
        PlayerPrefs.Save();
        Debug.Log($"[ControlSettings] Saved keys Left={leftKey} Right={rightKey} Jump={jumpKey}");
    }

    private void LoadKeys()
    {
        leftKey = (KeyCode)PlayerPrefs.GetInt("LeftKey", (int)defaultLeft);
        rightKey = (KeyCode)PlayerPrefs.GetInt("RightKey", (int)defaultRight);
        jumpKey = (KeyCode)PlayerPrefs.GetInt("JumpKey", (int)defaultJump);
        Debug.Log($"[ControlSettings] Loaded keys Left={leftKey} Right={rightKey} Jump={jumpKey}");
    }

    //=========================
    // PLAYER INPUT
    //=========================
    public float GetHorizontalInput()
    {
        float move = 0;

        if (Input.GetKey(leftKey))
            move--;

        if (Input.GetKey(rightKey))
            move++;

        return move;
    }

    public bool JumpPressed()
    {
        return Input.GetKeyDown(jumpKey);
    }

    public bool JumpHeld()
    {
        return Input.GetKey(jumpKey);
    }

    // Static fallbacks so gameplay works even if the settings UI hasn't been opened.
    public static float GetDefaultHorizontal()
    {
        float move = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move--;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move++;
        return move;
    }

    public static bool GetDefaultJumpPressed()
    {
        return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow);
    }

    public static bool GetDefaultJumpHeld()
    {
        return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow);
    }

    // Fallbacks that read the saved bindings from PlayerPrefs (used when Instance == null)
    public static KeyCode GetSavedLeftKey()
    {
        return (KeyCode)PlayerPrefs.GetInt("LeftKey", (int)KeyCode.A);
    }

    public static KeyCode GetSavedRightKey()
    {
        return (KeyCode)PlayerPrefs.GetInt("RightKey", (int)KeyCode.D);
    }

    public static KeyCode GetSavedJumpKey()
    {
        return (KeyCode)PlayerPrefs.GetInt("JumpKey", (int)KeyCode.Space);
    }

    public static float GetHorizontalFromPrefs()
    {
        float move = 0f;
        KeyCode left = GetSavedLeftKey();
        KeyCode right = GetSavedRightKey();
        if (Input.GetKey(left)) move--;
        if (Input.GetKey(right)) move++;
        return move;
    }

    public static bool GetJumpPressedFromPrefs()
    {
        return Input.GetKeyDown(GetSavedJumpKey());
    }

    public static bool GetJumpHeldFromPrefs()
    {
        return Input.GetKey(GetSavedJumpKey());
    }
}
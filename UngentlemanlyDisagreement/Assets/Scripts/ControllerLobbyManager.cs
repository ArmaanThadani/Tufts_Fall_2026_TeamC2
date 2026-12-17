using UnityEngine;
using TMPro;

public class ControllerLobbyManager : MonoBehaviour
{
    [Header("Lobby UI")]
    [SerializeField] private TMP_Text[] playerLabels;

    [Header("Join Taunts")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] tauntClips;
    [SerializeField, Range(0f, 1f)]
    private float tauntVolume = 1f;


    int maxPlayers = 4;
    int currentPlayers = 0;

    private void Awake()
    {
        GameSession.ResetLobby();
        RefreshLobby();
    }

    private void Update()
    {
        string[] controllers = Input.GetJoystickNames();

        for (int slot = 1; slot <= maxPlayers; slot++)
        {
            if (currentPlayers == maxPlayers ) {
                return;
            }

            
            /*
            if (slot > controllers.Length ||
                string.IsNullOrEmpty(controllers[slot - 1]))
                continue;
            */

            if (GameSession.IsJoined(slot))
                continue;

            for (int button = 0; button < 20; button++)
            {
                KeyCode key = (KeyCode)(
                    (int)KeyCode.Joystick1Button0 +
                    (slot - 1) * 20 + button
                );

                if (Input.GetKeyDown(key))
                {
                    if (GameSession.TryJoinController(slot))
                    {
                        PlayRandomTaunt();
                        RefreshLobby();

                        currentPlayers++;
                    }

                    break;
                }
            }

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) 
                || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D)
            ) {
                if (GameSession.TryJoinController(-1))
                {
                    PlayRandomTaunt();
                    RefreshLobby();

                    currentPlayers++;

                    Debug.Log("Joined WASD Player!");
                }
                
            } else if (Input.GetKeyDown(KeyCode.UpArrow) || 
                Input.GetKeyDown(KeyCode.DownArrow) || 
                Input.GetKeyDown(KeyCode.LeftArrow) || 
                Input.GetKeyDown(KeyCode.RightArrow)
            ) {
                if (GameSession.TryJoinController(-2))
                {
                    PlayRandomTaunt();
                    RefreshLobby();

                    currentPlayers++;

                    Debug.Log("Joined ArrowKey Player!");
                }
            }
        }
    }

    private void PlayRandomTaunt()
    {
        if (audioSource == null ||
            tauntClips == null ||
            tauntClips.Length == 0)
            return;

        AudioClip clip = tauntClips[
            Random.Range(0, tauntClips.Length)
        ];

        if (clip != null)
        {
            audioSource.PlayOneShot(clip, tauntVolume);
        }
    }

    private void RefreshLobby()
    {
        for (int i = 0; i < playerLabels.Length; i++)
        {
            if (i < GameSession.JoinedControllerSlots.Count)
            {
                int slot =
                    GameSession.JoinedControllerSlots[i];

                playerLabels[i].text =
                    "Player " + (i + 1) +
                    " - Controller " + slot;
            }
            else
            {
                playerLabels[i].text =
                    "Player " + (i + 1) +
                    " - Press any button to join";
            }
        }
    }
}
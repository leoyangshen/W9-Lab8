/* using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
} */

using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;
using System.Linq; // Needed for the .Select and .ToArray methods

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerNamesText = null;

    void Start()
    {
        DisplayPlayerNames();
    }

    private void DisplayPlayerNames()
    {
        // Check if we are connected to Photon and in a room
        if (!PhotonNetwork.InRoom)
        {
            playerNamesText.text = "Error: Not in a room.";
            return;
        }

        // Get the list of all players currently in the room
        Player[] players = PhotonNetwork.PlayerList;

        // Extract the NickName from each Player object and format them
        string[] names = players.Select(p => p.NickName).ToArray();

        // Join the names into a single string with a separator (e.g., "Player1 vs Player2")
        string namesDisplay = string.Join(" vs ", names);

        // Display the names in the TextMeshPro UI
        playerNamesText.text = "Match between: " + namesDisplay;

        // Optional: Log the names for debugging
        Debug.Log("Players in the match: " + namesDisplay);
    }
}

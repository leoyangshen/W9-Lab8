using System.Collections;
using System.Collections.Generic;
using TMPro;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameInput : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField = null;
    [SerializeField] private Button continuneButton = null;
    private const string PlayerPrefsNameKey = "PlayerName";

    // Start is called before the first frame update
    void Start()
    {
        SetUpInputField();
        continuneButton.interactable = false;
    }
    private void SetUpInputField()
    {
        if (!PlayerPrefs.HasKey(PlayerPrefsNameKey)) { return; }
        string defaultName = PlayerPrefs.GetString(PlayerPrefsNameKey);
        nameInputField.text = defaultName;
        SetPlayerName(default);
    }
    public void SetPlayerName(string name)
    {
        // continuneButton.interactable = !string.IsNullOrEmpty(name);
         if (nameInputField.text != "")
           continuneButton.interactable = true;
         else
           continuneButton.interactable = false;
    }
    public void SavePlayerName()
    {
        string playerName =nameInputField.text;
        PhotonNetwork.NickName = playerName;
        PlayerPrefs.SetString(PlayerPrefsNameKey, playerName);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}

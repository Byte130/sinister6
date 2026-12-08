using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class PlayerData
{
    public int GamepadIndex { get; set; }
    public int SpawnIndex { get; set; }
    public int MaskIndex { get; set; }
    public bool TeamValue { get; set; }
    public GameObject PlayerObject { get; set; }
}

public class playerManager : MonoBehaviour
{
    public static playerManager Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    [SerializeField] private GameObject playerPrefabBlue;
    [SerializeField] private GameObject playerPrefabRed;
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private GameObject[] cosmeticMasks;
    [SerializeField] private int spawns = 0;
    [SerializeField] private int maxPlayers = 4;
    public List<PlayerData> playerDataList = new List<PlayerData>();
    public List<GameObject> players = new List<GameObject>();
    private GameObject[] playersArray;

    private Dictionary<Gamepad, PlayerData> gamepadToPlayerData = new Dictionary<Gamepad, PlayerData>();
    private bool[] spawnPointOccupied;

    public bool canSwapMask = true;
    private List<GameObject> maskPrefabs = new List<GameObject>();
    private int currentMaskIndex = 0;

    void Start()
    {
        spawnPointOccupied = new bool[spawnPoint.Length];
    }

    void Update()
    {
        if (Gamepad.all.Count == 0)
            return;
        
        foreach (var gamePad in Gamepad.all)
        {
            if (gamePad == null)
                continue;
            
            // Spawn player on start button press
            if (gamePad.startButton.wasPressedThisFrame && !gamepadToPlayerData.ContainsKey(gamePad) && spawns < maxPlayers)
            {
                SpawnPlayer(gamePad);
            }
            
            // Cycle masks if player is spawned
            if (gamepadToPlayerData.ContainsKey(gamePad) && cosmeticMasks.Length > 0)
            {
                if (gamePad.dpad.left.wasPressedThisFrame)
                {
                    CycleMask(gamePad, -1);
                }
                else if (gamePad.dpad.right.wasPressedThisFrame)
                {
                    CycleMask(gamePad, 1);
                }
            }
        }
    }

    private void SpawnPlayer(Gamepad gamePad)
    {
        if (spawnPoint.Length == 0) return;
        
        List<int> availableSpawnIndices = new List<int>();
        for (int i = 0; i < spawnPointOccupied.Length; i++)
        {
            if (!spawnPointOccupied[i])
            {
                availableSpawnIndices.Add(i);
            }
        }
        
        if (availableSpawnIndices.Count == 0) return;
        
        int availableSpawnIndex = availableSpawnIndices[Random.Range(0, availableSpawnIndices.Count)];
        
        Transform spawnLocation = spawnPoint[availableSpawnIndex];
        
        StartCoroutine(PromptTeamSelectionAndSpawn(gamePad, availableSpawnIndex, spawnLocation));
    }

    private IEnumerator PromptTeamSelectionAndSpawn(Gamepad gamePad, int spawnIndex, Transform spawnLocation)
    {
        // Determine team based on spawn point
        bool teamValue = spawnIndex % 2 == 0;
        
        GameObject playerPrefab = teamValue ? playerPrefabBlue : playerPrefabRed;
        GameObject newPlayer = Instantiate(playerPrefab, spawnLocation.position, Quaternion.identity);
        
        var playerMovement = newPlayer.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.TeamSelect(teamValue);
        }
        
        var playerInput = newPlayer.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.SwitchCurrentControlScheme("Gamepad", gamePad);
            playerInput.camera = Camera.main;
        }
        
        int gamepadIndex = -1;
        for (int i = 0; i < Gamepad.all.Count; i++)
        {
            if (Gamepad.all[i] == gamePad)
            {
                gamepadIndex = i;
                break;
            }
        }

        PlayerData newPlayerData = new PlayerData
        {
            GamepadIndex = gamepadIndex,
            SpawnIndex = spawnIndex,
            MaskIndex = 0,
            TeamValue = teamValue,
            PlayerObject = newPlayer
        };
        
        gamepadToPlayerData[gamePad] = newPlayerData;
        playerDataList.Add(newPlayerData);
        spawnPointOccupied[spawnIndex] = true;
        spawns++;
        players.Add(newPlayer);
        UpdatePlayersArray();
        if (cosmeticMasks.Length > 0)
        {
            EquipMask(newPlayer, cosmeticMasks[0]);
        }
        
        yield break;
    }

    private IEnumerator GetTeamSelection(Gamepad gamePad, System.Action<bool> onTeamSelected)
    {
        // TODO: Display team selection UI
        // Wait for player to select team (true or false)
        // Call onTeamSelected with the selected team value
        yield return null;
    }

    private void CycleMask(Gamepad gamePad, int direction)
    {
        if (canSwapMask == true)
        {
            if (gamepadToPlayerData.ContainsKey(gamePad)) {

            PlayerData playerData = gamepadToPlayerData[gamePad];
            int newMaskIndex = (playerData.MaskIndex + direction + cosmeticMasks.Length) % cosmeticMasks.Length;
            playerData.MaskIndex = newMaskIndex;
            EquipMask(playerData.PlayerObject, cosmeticMasks[newMaskIndex]);
            }
        }
    }

    private void EquipMask(GameObject player, GameObject maskPrefab)
    {
        Debug.Log($"Equipping mask {maskPrefab.name} to player {player.name}");
        Transform maskSlot = player.transform.Find("No_Mask_Character_Base_Model_Finish/MaskSlot");
        if (maskSlot != null)
        {
            foreach (Transform child in maskSlot)
            {
                Destroy(child.gameObject);
            }
            GameObject newMask = Instantiate(maskPrefab, maskSlot);
            newMask.transform.localPosition = Vector3.zero;
            newMask.transform.localRotation = Quaternion.identity;
        }
    }

    public void givePlayers()
    {
        spawn2 playerspawner = FindFirstObjectByType<spawn2>();
        playerspawner.getplayers(players);
    }

    public void OnPlayerLeft(Gamepad gamePad)
    {
        if (gamepadToPlayerData.ContainsKey(gamePad))
        {
            PlayerData playerData = gamepadToPlayerData[gamePad];
            spawnPointOccupied[playerData.SpawnIndex] = false;
            playerDataList.Remove(playerData);
            gamepadToPlayerData.Remove(gamePad);
            players.Remove(playerData.PlayerObject);
            spawns--;
        }
    }

    public GameObject[] GetPlayersArray()
    {
        return playersArray;
    }

    public void GiveSpawnPoints(List<GameObject> locations)
    {
        spawnPoint = new Transform[locations.Count];
        for (int i = 0; i < locations.Count; i++)
        {
            spawnPoint[i] = locations[i].transform;
        }
    }

    private void UpdatePlayersArray()
    {
        playersArray = players.ToArray();
    }
    public void ResetPlayerData()
    {
        foreach (var playerData in playerDataList)
        {
            if (playerData.PlayerObject != null)
            {
                Destroy(playerData.PlayerObject);
            }
        }
        playerDataList.Clear();
        gamepadToPlayerData.Clear();
        spawnPointOccupied = new bool[spawnPoint.Length];
        spawns = 0;
        players.Clear();
        UpdatePlayersArray();
    }
    public void dontAllowMask()
    {
        canSwapMask = false;
    }
    public void allowMask()
    {
        canSwapMask = true;
    } 
    
}
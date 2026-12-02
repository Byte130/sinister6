using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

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
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private GameObject[] cosmeticMasks;
    [SerializeField] private int spawns=0;
    [SerializeField] private int maxPlayers = 4;
    public List<GameObject> players = new List<GameObject>();
    private GameObject[] playersArray;

    private Dictionary<Gamepad, GameObject> gamepadToPlayer = new Dictionary<Gamepad, GameObject>();
    private Dictionary<Gamepad, int> gamepadToSpawnIndex = new Dictionary<Gamepad, int>();
    private Dictionary<Gamepad, int> gamepadToMaskIndex = new Dictionary<Gamepad, int>();
    private bool[] spawnPointOccupied;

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
            if (gamePad != null && gamePad.startButton.wasPressedThisFrame && !gamepadToPlayer.ContainsKey(gamePad) && spawns < maxPlayers)
            {
                SpawnPlayer(gamePad);
            }
            
            if (gamePad != null && gamepadToPlayer.ContainsKey(gamePad) && cosmeticMasks.Length > 0)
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
        
        GameObject newPlayer = Instantiate(playerPrefab, spawnLocation.position, Quaternion.identity);
        
        var playerInput = newPlayer.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            playerInput.SwitchCurrentControlScheme("Gamepad", gamePad);
            playerInput.camera = Camera.main;
            spawns++;
            players.Add(newPlayer);
        }
        
        bool teamValue = availableSpawnIndex >= 2;
        var playerMovement = newPlayer.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.TeamSelect(teamValue);
        }
        
        gamepadToPlayer[gamePad] = newPlayer;
        gamepadToSpawnIndex[gamePad] = availableSpawnIndex;
        gamepadToMaskIndex[gamePad] = 0;
        spawnPointOccupied[availableSpawnIndex] = true;
        
        if (cosmeticMasks.Length > 0)
        {
            EquipMask(newPlayer, cosmeticMasks[0]);
        }
    }

    private void CycleMask(Gamepad gamePad, int direction)
    {
        if (!gamepadToMaskIndex.ContainsKey(gamePad)) return;
        
        int currentMaskIndex = gamepadToMaskIndex[gamePad];
        int newMaskIndex = (currentMaskIndex + direction + cosmeticMasks.Length) % cosmeticMasks.Length;
        gamepadToMaskIndex[gamePad] = newMaskIndex;
        
        GameObject player = gamepadToPlayer[gamePad];
        EquipMask(player, cosmeticMasks[newMaskIndex]);
    }

    private void EquipMask(GameObject player, GameObject maskPrefab)
    {
        Transform maskSlot = player.transform.Find("MaskSlot");
        if (maskSlot != null)
        {
            foreach (Transform child in maskSlot)
            {
                Destroy(child.gameObject);
            }
            Instantiate(maskPrefab, maskSlot);
        }
    }
    public void givePlayers()
    {
        spawn2 playerspawner= FindFirstObjectByType<spawn2>();
        playerspawner.getplayers(players);
    }


    public void OnPlayerJoined()
    {
        Debug.Log("Player Joined");
        spawns++;
    }

    public void OnPlayerLeft(Gamepad gamePad)
    {
        Debug.Log("Player Left");
        if (gamepadToSpawnIndex.ContainsKey(gamePad))
        {
            spawnPointOccupied[gamepadToSpawnIndex[gamePad]] = false;
            gamepadToSpawnIndex.Remove(gamePad);
        }
        gamepadToMaskIndex.Remove(gamePad);
        gamepadToPlayer.Remove(gamePad);
        spawns--;
    }

    private void UpdatePlayersArray()
    {
        playersArray = players.ToArray();
    }
}
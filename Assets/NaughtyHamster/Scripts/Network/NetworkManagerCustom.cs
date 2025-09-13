using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

namespace NaughtyHamster
{
    /// <summary>
    /// Custom implementation of the most Photon callback handlers for network workflows. This script is
    /// responsible for connecting to Photon's Cloud, spawning players and handling disconnects.
    /// </summary>
	public class NetworkManagerCustom : MonoBehaviourPunCallbacks
    {
        //reference to this script instance
        private static NetworkManagerCustom instance;

        /// <summary>
        /// Scene index that gets loaded when disconnecting from a game.
        /// </summary>
        public int offlineSceneIndex = 0;

        /// <summary>
        /// Scene index that gets loaded after a connection has been established.
        /// Will get overridden by random matching scene, when using GameMode filtering.
        /// </summary>
        public int onlineSceneIndex = 1;

        /// <summary>
        /// Maximum amount of players per room.
        /// </summary>
        public int maxPlayers = 4;

        /// <summary>
        /// References to the available player prefabs located in a Resources folder.
        /// </summary>
        public GameObject[] playerPrefabs;

        /// <summary>
        /// Event fired when a connection to the matchmaker service failed.
        /// </summary>
        public static event Action connectionFailedEvent;


        //initialize network view
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (instance != this)
            {
                Destroy(gameObject);
                return;
            }

            //adding a view to this gameobject with a unique viewID
            //this is to avoid having the same ID in a scene
            PhotonView view = gameObject.AddComponent<PhotonView>();
            view.ViewID = 999;
        }


        /// <summary>
        /// Returns a reference to this script instance.
        /// </summary>
        public static NetworkManagerCustom GetInstance()
        {
            return instance;
        }


        /// <summary>
        /// Starts initializing and connecting to a game. Depends on the selected network mode.
        /// Sets the current player name prior to connecting to the servers.
        /// </summary>
        public static void StartMatch(NetworkMode mode)
        {
            PhotonNetwork.AutomaticallySyncScene = true;
            PhotonNetwork.NickName = PlayerPrefs.GetString(PrefsKeys.playerName);

            switch (mode)
            {
                //connects to a cloud game available on the Photon servers
                case NetworkMode.Online:
                    PhotonNetwork.ConnectUsingSettings();
                    break;

            }
        }


        /// <summary>
        /// Called if a connect call to the Photon server failed before or after the connection was established.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnDisconnected(DisconnectCause cause)
        {
            Debug.Log("Player Disconnected");
            if (connectionFailedEvent != null)
                connectionFailedEvent();

            

            //do not switch scenes automatically when the game over screen is being shown already
            if (GameManager.GetInstance() != null && GameManager.GetInstance().ui_game.gameOverMenu.activeInHierarchy)
                return;

            ////switch from the online to the offline scene after connection is closed
            //if (SceneManager.GetActiveScene().buildIndex != offlineSceneIndex)
            //    SceneManager.LoadScene(offlineSceneIndex);
        }


        /// <summary>
        /// Called after the connection to the master is established.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnConnectedToMaster()
        {
            // PhotonNetwork.AutomaticallySyncScene = true;

            //set my own name and try joining a game
            PhotonNetwork.NickName = PlayerPrefs.GetString(PrefsKeys.playerName);

            //use this to define per-mode matchmaking selections instead of joining random rooms (also see OnPhotonRandomJoinFailed() method)
            //https://doc.photonengine.com/en-us/realtime/current/reference/matchmaking-and-lobby#not_so_random_matchmaking
            Hashtable expectedCustomRoomProperties = new Hashtable() { { "mode", (byte)PlayerPrefs.GetInt(PrefsKeys.gameMode) } };


            //for truly random matchmaking you would use this call without properties
            //PhotonNetwork.JoinRandomRoom();
            PhotonNetwork.JoinRandomRoom(expectedCustomRoomProperties, (byte)this.maxPlayers);
        }


        /// <summary>
        /// Called when a joining a random room failed.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnJoinRandomFailed(short returnCode, string message)
        {
            Debug.Log("Photon did not find any matches on the Master Client we are connected to. Creating our own room...");

            //joining failed so try to create our own room
            RoomOptions roomOptions = new RoomOptions();

            //same as in OnCennectedToMaster() method above, here we are setting room properties for matchmaking
            //comment out for fully random matchmaking
            roomOptions.CustomRoomPropertiesForLobby = new string[] { "mode" };
            roomOptions.CustomRoomProperties = new Hashtable() { { "mode", (byte)PlayerPrefs.GetInt(PrefsKeys.gameMode) } };

            roomOptions.MaxPlayers = (byte)this.maxPlayers;
            roomOptions.CleanupCacheOnLeave = false;
            roomOptions.BroadcastPropsChangeToAll = false;
            PhotonNetwork.CreateRoom(null, roomOptions, null);
        }


        /// <summary>
        /// Called when a creating a room failed. 
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnCreateRoomFailed(short returnCode, string message)
        {
            if (connectionFailedEvent != null)
                connectionFailedEvent();
        }


        /// <summary>
        /// Called when this client created a room and entered it.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnCreatedRoom()
        {
            //the initial team size of the game for the server creating a new room.
            //unfortunately this cannot be set via the GameManager because it does not exist at that point
            short initialArrayLength;
            //get the selected game mode out of PlayerPrefs
            GameMode activeGameMode = ((GameMode)PlayerPrefs.GetInt(PrefsKeys.gameMode));

            //set the initial room array size initialization based on game mode
            switch(activeGameMode)
            {
                //case GameMode.CTF:
                //    initialArrayLength = 2;
                //    break;
                default:
                    initialArrayLength = 4; // total of 4 teams
                    break;
            }

            //we created a room so we have to set the initial room properties for this room,
            //such as populating the team fill and score arrays
            Hashtable roomProps = new Hashtable();
            roomProps.Add(RoomExtensions.status, "");
            roomProps.Add(RoomExtensions.size, new int[initialArrayLength]);
            roomProps.Add(RoomExtensions.totalPlayer, 0);
            roomProps.Add(RoomExtensions.round, 0);
            roomProps.Add(RoomExtensions.calorieRecord, new int[initialArrayLength]);
            roomProps.Add(RoomExtensions.roleRecord, new int[initialArrayLength]);
            roomProps.Add(RoomExtensions.suspectRecord, new int[initialArrayLength]);
            roomProps.Add(RoomExtensions.names, "");
            roomProps.Add(RoomExtensions.cheek, new Dictionary<int, string>());
            roomProps.Add(RoomExtensions.updateCounter, 0);
            //roomProps.Add(RoomExtensions.isReady, new bool[initialArrayLength]);
            PhotonNetwork.CurrentRoom.SetCustomProperties(roomProps);

            //load the online scene randomly out of all available scenes for the selected game mode
            //we are checking for a naming convention here, if a scene starts with the game mode abbreviation
            List<int> matchingScenes = new List<int>();
            for(int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string[] scenePath = SceneUtility.GetScenePathByBuildIndex(i).Split('/');
                if (scenePath[scenePath.Length - 1].StartsWith(activeGameMode.ToString()))
                {
                    matchingScenes.Add(i);
                }
            }
			
			//check that your scene begins with the game mode abbreviation
			if(matchingScenes.Count == 0)
            {
                Debug.LogWarning("No Scene for selected Game Mode found in Build Settings!");
                return;
            }

            //get random scene out of available scenes and assign it as the online scene
            onlineSceneIndex = matchingScenes[UnityEngine.Random.Range(0, matchingScenes.Count)];
            //then load it
            PhotonNetwork.LoadLevel(onlineSceneIndex);
        }


        /// <summary>
        /// Called on entering a lobby on the Master Server.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnJoinedLobby()
        {
            //when connecting to the master, try joining a room
            PhotonNetwork.JoinRandomRoom();
        }


        /// <summary>
        /// Called when entering a room (by creating or joining it).
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnJoinedRoom()
        {
            //we've joined a finished room, disconnect immediately
            //if (GameManager.GetInstance() != null && GameManager.GetInstance().IsGameOver())
            //if (PhotonNetwork.CurrentRoom.GetStatus() == "started")
            //{
            //    Debug.Log("Room is finished. Disconnecting..");
            //    PhotonNetwork.Disconnect();
            //    return;
            //}

            if (!PhotonNetwork.IsMasterClient)
                return;

            //add ourselves to the game. This is only called for the master client
            //because other clients will trigger the OnPhotonPlayerConnected callback directly
            StartCoroutine(WaitForSceneChange());
        }


        //this wait routine is needed on offline mode for waiting on completed scene change,
        //because in offline mode Photon does not pause network messages. But it doesn't hurt
        //leaving this in for all other network modes too
        IEnumerator WaitForSceneChange()
        {
            while (SceneManager.GetActiveScene().buildIndex != onlineSceneIndex)
            {
                yield return null;
            }

            //we connected ourselves
            OnPlayerEnteredRoom(PhotonNetwork.LocalPlayer);
        }


        /// <summary>
        /// Called when a remote player entered the room. 
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnPlayerEnteredRoom(Photon.Realtime.Player player)
        {
            //only let the master client handle this connection
            if (!PhotonNetwork.IsMasterClient)
                return;

            //get the next team index which the player should belong to
            //assign it to the player and update player properties
            int teamIndex = GameManager.GetInstance().GetTeamFill();

            if (teamIndex > -1)
            {
                PhotonNetwork.CurrentRoom.AddSize(teamIndex, +1);
                PhotonNetwork.CurrentRoom.AddTotalPlayer(1);
                player.SetTeam(teamIndex);

                PhotonNetwork.CurrentRoom.UpdateCalorieRecord(teamIndex, +50);
                PhotonNetwork.CurrentRoom.UpdateRoleRecord(teamIndex, 0);
                PhotonNetwork.CurrentRoom.UpdateSuspectRecord(teamIndex, 0);
                PhotonNetwork.CurrentRoom.AddToCheek(teamIndex, "");

                //Debug.Log("Adding Players to Room");

                //also player properties are not cleared when disconnecting and connecting
                //automatically, so we have to set all existing properties to null
                //these default values will get overriden by correct data soon
                player.Clear();

                //the master client sends an instruction to this player for adding him to the game
                this.photonView.RPC("AddPlayer", player);

                if (PhotonNetwork.CurrentRoom.GetTotalPlayer() >= 1)
                {
                    //Debug.Log("A player just got in.");
                    PhotonNetwork.CurrentRoom.SetNames(player.NickName + ",");
                    photonView.RPC("BeginGame", RpcTarget.AllViaServer);
                }
            } 
        }


        //received from the master client, for this player, after successfully joining a game
		[PunRPC]
		void AddPlayer()
		{
            //get our selected player prefab index
			int prefabId = int.Parse(Encryptor.Decrypt(PlayerPrefs.GetString(PrefsKeys.activeModel)));
            
            //get the spawn position where our player prefab should be instantiated at, depending on the team assigned
            //if we cannot get a position, spawn it in the center of that team area - otherwise use the calculated position
			Transform startPos = GameManager.GetInstance().teams[PhotonNetwork.LocalPlayer.GetTeam()].spawn;
			if (startPos != null) PhotonNetwork.Instantiate(playerPrefabs[prefabId].name, startPos.position, startPos.rotation, 0);
			else PhotonNetwork.Instantiate(playerPrefabs[prefabId].name, Vector3.zero, Quaternion.identity, 0);
		}

        [PunRPC]
        void BeginGame()
        {
            GameManager.GetInstance().RunGameFlow();
        }

        /// <summary>
        /// Called when a remote player left the room.
        /// See the official Photon docs for more details.
        /// </summary>
        public override void OnPlayerLeftRoom(Photon.Realtime.Player player)
        {
            //only let the master client handle this connection
            if (!PhotonNetwork.IsMasterClient)
				return;

            //get player-controlled game object from disconnected player
            GameObject targetPlayer = GetPlayerGameObject(player);

            //clean up instances after processing leaving player
            PhotonNetwork.DestroyPlayerObjects(player);

            //decrease the team fill for the team of the leaving player and update room properties
            PhotonNetwork.CurrentRoom.AddSize(player.GetTeam(), -1);
            PhotonNetwork.CurrentRoom.AddSize(player.GetTeam(), -1);
        }

        public override void OnMasterClientSwitched(Photon.Realtime.Player newMasterClient)
        {
            base.OnMasterClientSwitched(newMasterClient);
        }

        /// <summary>
        /// Finds the remotely controlled Player game object of a specific player,
        /// by iterating over all Player components and searching for the matching creator.
        /// </summary>
        public GameObject GetPlayerGameObject(Photon.Realtime.Player player)
        {
            GameObject[] rootObjs = SceneManager.GetActiveScene().GetRootGameObjects();
            List<Player> playerList = new List<Player>();

            //get all Player components from root objects
            for (int i = 0; i < rootObjs.Length; i++)
            {
                Player p = rootObjs[i].GetComponentInChildren<Player>(true);
                if (p != null) playerList.Add(p);
            }

            //find the game object where the creator matches this specific player ID
            for (int i = 0; i < playerList.Count; i++)
            {
                if (playerList[i].photonView.CreatorActorNr == player.ActorNumber)
                {
                    return playerList[i].gameObject;
                }
            }

            return null;
        }
    }


    /// <summary>
    /// Network Mode selection for preferred network type.
    /// </summary>
    public enum NetworkMode
    {
        Online = 0,
        LAN = 1,
        Offline = 2
    }


    /// <summary>
    /// This class extends Photon's Room object by custom properties.
    /// Provides several methods for setting and getting variables out of them.
    /// </summary>
    public static class RoomExtensions
    {
        public const string status = "status";

        /// <summary>
        /// The key for accessing team fill per team out of the room properties.
        /// </summary>
        public const string size = "size";

        /// <summary>
        /// The key for accessing name of the team.
        /// </summary>
        public const string names = "names";

        /// <summary>
        /// The key for accessing total player in game.
        /// </summary>
        public const string totalPlayer = "totalPlayer";

        /// <summary>
        /// The key for accessing game round.
        /// </summary>
        public const string round = "round";

        /// <summary>
        /// The key for accessing player scores per team out of the room properties.
        /// </summary>
        public const string calorieRecord = "calorieRecord";

        /// <summary>
        /// The key for accessing record of player's role.
        /// </summary>
        public const string roleRecord = "roleRecord";

        /// <summary>
        /// The key for accessing record of suspects
        /// </summary>
        public const string suspectRecord = "suspectRecord";

        /// <summary>
        /// The key for accessing record of suspects
        /// </summary>
        public const string cheek = "cheek";
        public const string updateCounter = "updateCounter";

        /// <summary>
        /// Returns the networked game status
        /// </summary>
        public static string GetStatus(this Room room)
        {
            return (string)room.CustomProperties[status];
        }

        /// <summary>
        /// Update game status
        /// </summary>
        public static string SetStatus(this Room room, string value)
        {
            string currentStatus = room.GetStatus();
            currentStatus = value;

            room.SetCustomProperties(new Hashtable() { { status, currentStatus } });
            return currentStatus;
        }

        /// <summary>
        /// Returns the networked team fill for all teams out of properties.
        /// </summary>
        public static int[] GetSize(this Room room)
        {
            return (int[])room.CustomProperties[size];
        }

        /// <summary>
        /// Increases the team fill for a team by one when a new player joined the game.
        /// This is also being used on player disconnect by using a negative value.
        /// </summary>
        public static int[] AddSize(this Room room, int teamIndex, int value)
        {
            int[] sizes = room.GetSize();
            sizes[teamIndex] += value;

            room.SetCustomProperties(new Hashtable() { { size, sizes } });
            return sizes;
        }


        /// <summary>
        /// Returns the networked names of the team
        /// </summary>
        public static string GetNames(this Room room)
        {
            return (string)room.CustomProperties[names];
        }

        /// <summary>
        /// Set team's player name
        /// </summary>
        public static string SetNames(this Room room, string value)
        {
            string oldNames = room.GetNames();
            oldNames += value;

            room.SetCustomProperties(new Hashtable() { { names, oldNames } });
            return oldNames;
        }

        /// <summary>
        /// Returns the networked total number of players in game
        /// </summary>
        public static int GetTotalPlayer(this Room room)
        {
            return (int)room.CustomProperties[totalPlayer];
        }

        /// <summary>
        /// Increases number of total players in game
        /// </summary>
        public static int AddTotalPlayer(this Room room, int value)
        {
            int total = room.GetTotalPlayer();
            total += value;

            room.SetCustomProperties(new Hashtable() { { totalPlayer, total } });
            return total;
        }


        /// <summary>
        /// Returns the networked round number of the game
        /// </summary>
        public static int GetRound(this Room room)
        {
            return (int)room.CustomProperties[round];
        }

        /// <summary>
        /// Increases the round number of the game
        /// </summary>
        public static int AddRound(this Room room, int value)
        {
            int currentRound = room.GetRound();
            currentRound += value;

            room.SetCustomProperties(new Hashtable() { { round, currentRound } });
            return currentRound;
        }


        /// <summary>
        /// Returns the networked team scores for all teams out of properties.
        /// </summary>
        public static int[] GetCalorieRecord(this Room room)
        {
            return (int[])room.CustomProperties[calorieRecord];
        }

        /// <summary>
        /// Increase the score for a team by one when a new player scored a point for his team.
        /// </summary>
        public static int[] UpdateCalorieRecord(this Room room, int teamIndex, int value)
        {
            int[] scores = room.GetCalorieRecord();
            scores[teamIndex] += value;
            
            room.SetCustomProperties(new Hashtable() {{calorieRecord, scores}});
            return scores;
        }


        public static int[] GetRoleRecord(this Room room)
        {
            return (int[])room.CustomProperties[roleRecord];
        }

        /// <summary>
        /// Update role record of players; 0=seeker 1=guard
        /// </summary>
        public static int[] UpdateRoleRecord(this Room room, int teamIndex, int value)
        {
            int[] roles = room.GetRoleRecord();
            roles[teamIndex] += value;

            room.SetCustomProperties(new Hashtable() { { roleRecord, roles } });
            return roles;
        }


        /// <summary>
        /// Update suspect record of players; 0=seeker 1=guard
        /// </summary>
        public static int[] GetSuspectRecord(this Room room)
        {
            return (int[])room.CustomProperties[suspectRecord];
        }

        public static int[] UpdateSuspectRecord(this Room room, int teamIndex, int value)
        {
            int[] suspects = room.GetSuspectRecord();
            suspects[teamIndex] = value;

            room.SetCustomProperties(new Hashtable() { { suspectRecord, suspects } });
            return suspects;
        }

        /// <summary>
        /// Update cheek record
        /// </summary>
        public static Dictionary<int, string> GetCheek(this Room room)
        {
            return (Dictionary<int, string>)room.CustomProperties[cheek];
        }

        public static Dictionary<int, string> AddToCheek(this Room room, int teamIndex, string value)
        {
            Dictionary<int, string> currentCheek = room.GetCheek();
            currentCheek.Add(teamIndex, value);

            room.SetCustomProperties(new Hashtable() { { cheek, currentCheek } });
            return currentCheek;
        }

        public static Dictionary<int, string> SetCheek(this Room room, int teamIndex, string value)
        {
           Dictionary<int, string> currentCheek = room.GetCheek();
           currentCheek[teamIndex] = value;

           room.SetCustomProperties(new Hashtable() { { cheek, currentCheek } });
           return currentCheek;
        }

        public static Dictionary<int, string> ClearCheek(this Room room)
        {
            Dictionary<int, string> currentCheek = room.GetCheek();
            for (int i=0; i<currentCheek.Count; i++)
            {
                currentCheek[i] = "";
            }

            room.SetCustomProperties(new Hashtable() { { cheek, currentCheek } });
            return currentCheek;
        }

        /// <summary>
        /// Update suspect record of players; 0=seeker 1=guard
        /// </summary>
        public static int GetUpdateCounter(this Room room)
        {
            return (int)room.CustomProperties[updateCounter];
        }

        public static int AddToUpdateCounter(this Room room, int value)
        {
            int newCounter = room.GetUpdateCounter();
            newCounter += value;

            room.SetCustomProperties(new Hashtable() { { updateCounter, newCounter } });
            return newCounter;
        }
    }
}
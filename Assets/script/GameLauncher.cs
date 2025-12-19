using System;
using System.Collections.Generic;
using System.Linq;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

public class GameLauncher : MonoBehaviour, INetworkRunnerCallbacks
{
    [SerializeField]
    private NetworkRunner networkRunnerPrefab;

    [SerializeField]
    private NetworkPrefabRef leapPlayerPrefab;

    [SerializeField]
    private NetworkPrefabRef mocopiPlayerPrefab;

    [SerializeField]
    private NetworkPrefabRef MesPrefab;

    [SerializeField]
    private NetworkPrefabRef SyringePrefab;

    async void Start()
    {
        var networkRunner = Instantiate(networkRunnerPrefab);
        networkRunner.ProvideInput = true;
        // GameLauncherを、NetworkRunnerのコールバック対象に追加する
        networkRunner.AddCallbacks(this);

        await networkRunner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.AutoHostOrClient,
            SessionName = "PlaySceneTestRoom",
            SceneManager = networkRunner.gameObject.AddComponent<NetworkSceneManagerDefault>()
        });
    }

    void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        // Hostだけがスポーン処理を実行
        if (!runner.IsServer)
            return;

        // 現在のプレイヤー数を取得
        int playerIndex = runner.ActivePlayers.Count();

        // 1人目のプレイヤーには[上側のプレハブ]を割り当てる
        NetworkPrefabRef prefabToSpawn = (playerIndex == 1)
            ? leapPlayerPrefab
            : mocopiPlayerPrefab;

        // アバターの初期位置を計算する
        if (playerIndex == 1)
        {
            var spawnPosition = new Vector3(0.18f, 0.5f, -0.58f);

            // プレイヤーをSpawn
            var obj = runner.Spawn(prefabToSpawn, spawnPosition, Quaternion.identity, player);

            // 入力権限を付与
            obj.AssignInputAuthority(player);

            // 道具をスポーン
            var MesSpawnPos = new Vector3(0.16f, 0.2f, -0.28f);
            var objMes = runner.Spawn(MesPrefab, MesSpawnPos, Quaternion.identity, player);
            var SyringeSpawnPos = new Vector3(-0.16f, 0.2f, -0.28f);
            var objSyringe = runner.Spawn(SyringePrefab, SyringeSpawnPos, Quaternion.identity, player);
        }
        else // --- mocopiプレイヤーだった場合、MocopiSimpleReceiver に登録 ---
        {
            // 位置を指定
            var spawnPosition = new Vector3(0.78f, 0.55f, 0.35f);

            // 回転を指定
            var spawnRotation = Quaternion.Euler(-90f, 90f, 0f);

            // プレイヤーをSpawn
            var obj = runner.Spawn(prefabToSpawn, spawnPosition, spawnRotation, player);

            // 入力権限を付与
            obj.AssignInputAuthority(player);

            var mocopiAvatar = obj.GetComponentInChildren<Mocopi.Receiver.MocopiAvatar>();
            Debug.Log($"Found avatar: {mocopiAvatar}, scene valid? {mocopiAvatar?.gameObject.scene.IsValid()}");
            if (mocopiAvatar != null)
            {
                var receiver = FindObjectOfType<Mocopi.Receiver.MocopiSimpleReceiver>();
                if (receiver != null)
                {
                    // ポート番号
                    receiver.AddAvatar(mocopiAvatar, 12345);
                    // 再起動
                    receiver.StopReceiving();
                    receiver.StartReceiving();
                    Debug.Log("Mocopi: RestartReceiving!!");
                }
            }
            else
            {
                Debug.LogWarning("Spawned mocopi player has no MocopiAvatar component!");
            }
        }
    }

    void INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    void INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    void INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    void INetworkRunnerCallbacks.OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    void INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    void INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    void INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    void INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    void INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    void INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }
}
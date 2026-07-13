using UnityEngine;
#if !DISABLESTEAMWORKS
using Steamworks;
#endif

namespace DoorwayToPlay
{
    /// <summary>
    /// Thin Steamworks.NET lifecycle wrapper. If Steam is not running (or the
    /// native library is unavailable) the app keeps working and the UI falls
    /// back to manual SteamID entry (spec V10).
    /// </summary>
    public class SteamManager : MonoBehaviour
    {
        public static SteamManager Instance { get; private set; }

        public bool Initialized { get; private set; }
        public ulong SteamId { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

#if !DISABLESTEAMWORKS
            try
            {
                Initialized = SteamAPI.Init();
                if (Initialized)
                    SteamId = SteamUser.GetSteamID().m_SteamID;
                else
                    Debug.LogWarning("SteamAPI.Init() returned false — is Steam running?");
            }
            catch (System.Exception e)
            {
                Initialized = false;
                Debug.LogWarning($"Steamworks unavailable: {e.Message}");
            }
#endif
        }

        public bool TryGetSteamId(out ulong id)
        {
            id = SteamId;
            return Initialized && SteamId != 0;
        }

#if !DISABLESTEAMWORKS
        void Update()
        {
            if (Initialized)
                SteamAPI.RunCallbacks();
        }

        void OnApplicationQuit()
        {
            if (Initialized)
            {
                SteamAPI.Shutdown();
                Initialized = false;
            }
        }
#endif

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}

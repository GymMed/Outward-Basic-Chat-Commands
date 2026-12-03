using System.Collections;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public sealed class CoroutineRunner : MonoBehaviour
    {
        private const string HostName = "[Basic-Chat-Commands] CoroutineRunner";

        private static CoroutineRunner _instance;

        public static CoroutineRunner Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = CreateHost();
                }

                return _instance;
            }
        }

        public Coroutine Run(IEnumerator routine)
        {
            if (routine == null)
            {
                OBCC.LogMessage("CoroutineRunner@Run received null routine.");
                return null;
            }

            return StartCoroutine(routine);
        }

        private static CoroutineRunner CreateHost()
        {
            GameObject host = new GameObject(HostName);
            host.hideFlags = HideFlags.HideInHierarchy;
            Object.DontDestroyOnLoad(host);

            return host.AddComponent<CoroutineRunner>();
        }
    }
}
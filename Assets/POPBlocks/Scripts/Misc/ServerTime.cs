using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace POPBlocks.Scripts
{
    public class ServerTime : UnityEngine.MonoBehaviour
    {
        public static ServerTime THIS;
        public DateTime serverTime;
        public bool dateReceived;
        public delegate void DateReceived();
        public static event DateReceived OnDateReceived;
        [Header("Test date example: 2019-08-27 09:12:29")]
        public string TestDate; 
        private void Awake()
        {
            if (THIS == null)
                THIS = this;
            else if(THIS != this)
                Destroy(gameObject);
            GetServerTime();
        }

        private void OnEnable()
        {
            GetServerTime();
        }

        void GetServerTime ()
        {
            StartCoroutine(getTime());
        }

        void Update()
        {
            serverTime = serverTime.AddSeconds(Time.deltaTime);
        }

        IEnumerator getTime()
        {
#if UNITY_WEBGL
            serverTime = DateTime.Now;
#else
            serverTime = DateTime.Now;
#endif
            yield return  null;
            dateReceived = true;
            OnDateReceived?.Invoke();
        }
    }
}
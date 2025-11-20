using UnityEngine;

namespace POPBlocks.Scripts
{
    public class SessionCounter : MonoBehaviour
    {
        void Awake()
        {
            PlayerPrefs.SetInt("SessionCounter",PlayerPrefs.GetInt("SessionCounter")+1);
            PlayerPrefs.Save();
        }
    }
}
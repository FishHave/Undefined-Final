using UnityEngine;

namespace Core
{
    public class GameManager : MonoBehaviour
    {
        public GameState gameState;

        public static GameManager instance
        {
            get;
            private set;
        }
        private void Awake()
        {
            if (!instance)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
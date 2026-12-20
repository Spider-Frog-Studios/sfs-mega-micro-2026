using UnityEngine;

namespace SpiderFrogStudios
{
    public class GameSetup : MonoBehaviour
    {
        [SerializeField] AudioClip minigameMusicClip;
        private AudioSource minigameMusicSource;
        [SerializeField] AudioClip minigameWinClip;
        private AudioSource minigameWinSource;
        public static bool isMinigameWon = false;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            minigameMusicSource = Managers.AudioManager.CreateAudioSource();
            minigameMusicSource.clip = minigameMusicClip;
            minigameMusicSource.loop = true;
            minigameMusicSource.Play();
            minigameWinSource = Managers.AudioManager.CreateAudioSource();
            minigameWinSource.clip = minigameWinClip;
        }

        // Update is called once per frame
        void Update()
        {
            if (isMinigameWon)
            {
                minigameWinSource.Play();
                isMinigameWon = false;
            }
        }
    }
}

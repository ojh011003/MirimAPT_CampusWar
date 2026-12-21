using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirim.World
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class NightPatrolMusic : MonoBehaviour
    {
        // Only the music survives a scene change. Each scene owns its listener.
        public static AudioSource Play(float level = 1f)
        {
            var current = FindAnyObjectByType<NightPatrolMusic>();
            if (current)
            {
                var playing = current.GetComponent<AudioSource>();
                playing.volume = level;
                return playing;
            }

            var clip = Resources.Load<AudioClip>("MirimAmbience/NightPatrol");
            if (!clip)
            {
                Debug.LogError("Missing MirimAmbience/NightPatrol");
                return null;
            }

            var host = new GameObject("Night Patrol BGM");
            DontDestroyOnLoad(host);
            var source = host.AddComponent<NightPatrolMusic>().GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0;
            source.volume = level;
            source.clip = clip;
            source.Play();
            return source;
        }

        void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single && scene.name != "MainMenu" && scene.name != "MirimV4")
                Destroy(gameObject);
        }
    }
}

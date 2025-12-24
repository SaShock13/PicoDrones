using UnityEngine;
using System.Collections;
using System.IO;
using System.Collections.Generic;

public class Mp3Player : MonoBehaviour
{
    private AudioSource audioSource;
    private List<string> availableMP3s = new List<string>();
    private int currentTrackIndex = 0;

    [Header("Player Settings")]
    public string customMusicFolder = @"C:\Music"; // Путь по умолчанию
    public bool autoPlayOnStart = false;
    public bool isPlaying = false;
    private int rndSongIndex = 0;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (autoPlayOnStart)
        {
            LoadMusicFromFolder(customMusicFolder);
        }
    }

    // Загрузить все MP3 из указанной папки
    public void LoadMusicFromFolder(string folderPath)
    {
        if (Directory.Exists(folderPath))
        {
            availableMP3s.Clear();
            string[] mp3Files = Directory.GetFiles(folderPath, "*.mp3");

            foreach (string file in mp3Files)
            {
                availableMP3s.Add(file);
            }

            //Debug.Log($"Loaded {availableMP3s.Count} MP3 files from {folderPath}");

            if (availableMP3s.Count > 0)
            {
                rndSongIndex = Random.Range(0, availableMP3s.Count);
                PlayTrack(rndSongIndex);
            }
        }
        else
        {
            Debug.LogError($"Folder not found: {folderPath}");
        }
    }

    // Воспроизвести конкретный трек по индексу
    public void PlayTrack(int trackIndex)
    {
        if (trackIndex >= 0 && trackIndex < availableMP3s.Count)
        {
            currentTrackIndex = trackIndex;
            StartCoroutine(LoadAndPlayMP3(availableMP3s[trackIndex]));
        }
    }

    // Следующий трек
    public void NextTrack()
    {
        //currentTrackIndex = (currentTrackIndex + 1) % availableMP3s.Count;
        rndSongIndex = Random.Range(0, availableMP3s.Count);
        currentTrackIndex = rndSongIndex;
        PlayTrack(currentTrackIndex);
    }

    // Предыдущий трек
    public void PreviousTrack()
    {
        currentTrackIndex = (currentTrackIndex - 1 + availableMP3s.Count) % availableMP3s.Count;
        PlayTrack(currentTrackIndex);
    }

    private IEnumerator LoadAndPlayMP3(string filePath)
    {
        //Debug.Log($"Loading: {Path.GetFileName(filePath)}");

        using (WWW www = new WWW("file://" + filePath))
        {
            yield return www;

            if (string.IsNullOrEmpty(www.error))
            {
                AudioClip audioClip = www.GetAudioClip(false, true, AudioType.MPEG);

                // Ждем пока аудио клип полностью загрузится
                while (audioClip.loadState != AudioDataLoadState.Loaded)
                {
                    yield return null;
                }

                audioSource.clip = audioClip;
                audioSource.Play();
                //Debug.Log($"Now playing: {Path.GetFileName(filePath)}");
            }
            else
            {
                //Debug.LogError($"Error loading MP3: {www.error}");
            }
        }
    }

    // UI методы для кнопок
    public void Play() {audioSource.Play(); isPlaying = true;}
    public void Pause() { audioSource.Pause(); isPlaying = false; } 
    public void Stop() { audioSource.Stop(); isPlaying = false; }

    public void SetVolume(float volume) => audioSource.volume = Mathf.Clamp01(volume);

    // Получить список загруженных треков
    public List<string> GetPlaylist()
    {
        List<string> trackNames = new List<string>();
        foreach (string filePath in availableMP3s)
        {
            trackNames.Add(Path.GetFileName(filePath));
        }
        return trackNames;
    }
}
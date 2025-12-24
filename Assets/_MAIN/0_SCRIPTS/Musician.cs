using UnityEngine;

public class Musician : MonoBehaviour
{
    private AudioSource music;
    [SerializeField] AudioClip relaxMusicClip;
    [SerializeField] AudioClip hardMusicClip;
    [SerializeField] bool isHardMusic = false;
    private Mp3Player _player;
    private void Awake()
    {
        music = GetComponent<AudioSource>();


#if UNITY_EDITOR
        if (isHardMusic)
        {
            _player = GetComponent<Mp3Player>();
            // загрузить из произвольной папки
            _player.LoadMusicFromFolder(@"E:\Music"); 
        }else
        {
            music.clip = relaxMusicClip;
            music.Play();
        }
#else
        music.clip = relaxMusicClip;
        music.Play();
#endif

        
    }



    private void Start()
    {

        // Воспроизвести из папки StreamingAssets
        //_player.PlayMP3("my_song.mp3");

       
    }

    private void Update()
    {
        if(_player == null) return;
        // Управление с клавиатуры
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (_player.isPlaying)
                _player.Pause();
            else
                _player.Play();
        }

        if (Input.GetKeyDown(KeyCode.PageDown))
            _player.NextTrack();

        if (Input.GetKeyDown(KeyCode.PageUp))
            _player.PreviousTrack();
    }
}

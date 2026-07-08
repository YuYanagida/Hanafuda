using AudioConductor.Core;
using AudioConductor.Core.Models;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public class AudioPlayer
    {
        private Conductor _conductor;
        private CueSheetHandle _cueSheetHandle;
        private string _cueSheetName;
        private PlaybackHandle _playbackHandle;
        public AudioPlayer(Conductor conductor, CueSheetHandle cueSheetHandle, string cueSheetName)
        {
            _conductor = conductor;
            _cueSheetHandle = cueSheetHandle;
            _cueSheetName = cueSheetName;
        }

        public void Play(string trackName)
        {
            //_controller.Play(trackName);
            _playbackHandle = _conductor.Play(_cueSheetHandle, _cueSheetName, new PlayOptions
            {
                TrackName = trackName
            });
        }

        public void Play(int index)
        {
            //_controller.Play(index);
            _playbackHandle = _conductor.Play(_cueSheetHandle, index);
        }

        public void Stop(bool isFade)
        {
            //_controller.Stop(isFade);
            _conductor.Stop(_playbackHandle);
        }

            public void Dispose()
        {
            _conductor?.UnregisterCueSheet(_cueSheetHandle);
        }
    }

    [SerializeField] private AudioConductorSettings _setting;
    [SerializeField] private CueSheetAsset _sheetAsset;


    private uint BGMId = 0;
    private CueSheetHandle _BGMHandle;

    public static AudioManager Instance;

    public AudioPlayer BGM { get; private set; }
    public AudioPlayer SE { get; private set; }

    private void Awake()
    {
        CheckInstance();
        Init();            
    }

    private void CheckInstance()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Init()
    {
        //AudioConductorInterface.Setup(_setting, OnCueSheetUnused);
        var conductor = new Conductor(_setting);

        var cueList = _sheetAsset.cueSheet.cueList;

        //_BGMController = AudioConductorInterface.CreateController(_sheetAsset, "BGM");        
        //_SEController = AudioConductorInterface.CreateController(_sheetAsset, "SE");
        var handle = conductor.RegisterCueSheet(_sheetAsset);

        BGM = new(conductor, handle, "BGM");
        SE = new(conductor, handle, "SE");
    }

    private void OnDestroy()
    {
        BGM.Dispose();
        SE.Dispose();
    }

    private static void OnCueSheetUnused(CueSheetAsset sheetAsset)
    {
        Resources.UnloadAsset(sheetAsset);
    }
}

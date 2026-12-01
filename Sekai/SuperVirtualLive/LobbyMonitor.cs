// Sekai.SuperVirtualLive.LobbyMonitor
namespace Sekai.SuperVirtualLive;

class LobbyMonitor
{
    public LobbyMonitor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoopPlay(float soundLength)
    {
        // Async MoveNext: 1356 bytes, 86 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Movie.MovieManager.Play x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Async call: Sekai.SoundDefine.GetLobbyScreenMusicCueName x1
        // Async call: Sekai.SoundManager.PlayVirtualLive3DBGM x1
        // Async call: Sekai.SuperVirtualLive.LobbyMonitor.<LoopWait>d__13..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private IEnumerator LoopWait(float soundLength, float startTime = 0)
    {
        // Generated implementations: 6, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LobbyMonitor.<LoopWait>d__13>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void OnApplicationPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PausePlayback);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.ResumePlayback);

    B7:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Movie.MovieManager.StopFree(/* … */);
        if (x1 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Setup(LobbyMonitorData monitorData, LobbyCamera camera)
    {
        // Async MoveNext: 5824 bytes, 369 blocks, 126 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x12
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.Get2DModeOriginalMVAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.Get2DModeSekaiMVAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.GetLiveMusicName x1
        // Async call: Sekai.MVSaveSettingUtility.AddMVCache x2
        // Async call: Sekai.Movie.MovieManager.GetFrameInfo x1
        // Async call: Sekai.Movie.MovieManager.Play x2
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Async call: Sekai.SoundDefine.GetLobbyScreenMusicCueName x1
        // Async call: Sekai.SoundManager.GetCueLength x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.SoundManager.PlayVirtualLive3DBGM x1
        // Async call: Sekai.SuperVirtualLive.LobbyMonitor.LoopWait x1
        // Async call: Sekai.SuperVirtualLive.LobbyMonitor.<>c__DisplayClass12_0..ctor x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x2
        // Async call: Sekai.TimeUtility.TimestampToSec x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.MaterialPropertyBlock..ctor x1
        // Async call: UnityEngine.MaterialPropertyBlock.SetTexture x1
        // Async call: UnityEngine.MaterialPropertyBlock.SetVector x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Async call: UnityEngine.Renderer.GetPropertyBlock x1
        // Async call: UnityEngine.Renderer.SetPropertyBlock x1
        // Async call: UnityEngine.Renderer.get_sharedMaterial x1
        // Async call: UnityEngine.Renderer.set_sharedMaterial x1
        // Async call: UnityEngine.Resources.Load<object> x1
        // Async call: UnityEngine.Shader.Find x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 3, 5864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B38;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B13:
        if (w8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        if (w8 == 0) goto B20;

    B16:
        if (x8 != 0) goto B21;
        goto B39;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B21:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B38;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B25:
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B27:
        if (w8 == 0) goto B32;

    B28:
        if (x8 != 0) goto B33;
        goto B39;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B33:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B38;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public float get_SongAreaRadius()
    {
        return Result();
    }

}

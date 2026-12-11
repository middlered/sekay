// Sekai.UIMovieTextureBase
namespace Sekai;

class UIMovieTextureBase
{
    public UIMovieTextureBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected GameObject AcquireMovieRenderTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;

    B8:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        return;
    }

    protected UniTask FreeAndThrowIfCancellationRequested(string movieKey, CancellationToken ct)
    {
        // Async MoveNext: 1004 bytes, 57 blocks, 22 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected CriManaMovieController GetMovieControllerFromRenderTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B8;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B6:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        // cmp x0, x20
        if (ArmCondition.EQ) goto B24;

    B17:
        if (x20 == 0) goto B25;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B21:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        goto B9;

    B24:
        return Result();

    B25:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        return;
    }

    public bool IsMoviePreloaded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Movie.MovieManager.IsMoviePreloaded);

    B4:
        UnresolvedCall();
    }

    public virtual UniTask<MovieLoadResult> Load(string assetBundleName)
    {
        // Async MoveNext: 3420 bytes, 199 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.Free x2
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.UIMovieTextureBase.AcquireMovieRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.GetMovieControllerFromRenderTarget x1
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.GetInstanceID x3
        // Async call: UnityEngine.Object.op_Equality x5
        // Generated implementations: 2, 3512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask<MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, CancellationToken ct, string movieKey)
    {
        // Async MoveNext: 4524 bytes, 278 blocks, 101 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Movie.MovieManager.Free x2
        // Async call: Sekai.Movie.MovieManager.PreLoadFromBuildData x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.UIMovieTextureBase.AcquireMovieRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.FreeAndThrowIfCancellationRequested x2
        // Async call: Sekai.UIMovieTextureBase.GetMovieControllerFromRenderTarget x1
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Object.GetInstanceID x3
        // Async call: UnityEngine.Object.op_Equality x5
        // Generated implementations: 2, 4616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual void Pause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Movie.MovieManager.Pause(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public virtual UniTask Play(int startFrame, bool isLoop, Action onFinished)
    {
        // Async MoveNext: 1152 bytes, 79 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Movie.MovieManager.Play x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.WaitEnd x1
        // Generated implementations: 2, 1164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual void Resume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Movie.MovieManager.Resume(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public virtual UniTask Stop()
    {
        // Async MoveNext: 1008 bytes, 64 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask Unload()
    {
        // Async MoveNext: 968 bytes, 51 blocks, 20 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UIMovieTextureBase.Status get_CurrentStatus()
    {
        return Result();
    }

    public float get_CurrentTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Movie.MovieManager.GetFrameInfo(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public FrameInfo get_FrameInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Movie.MovieManager.GetFrameInfo);

    B4:
        UnresolvedCall();
    }

    public float get_Framerate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Movie.MovieManager.GetMovieInfo(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public virtual Material get_Material()
    {
        return Result();
    }

    public MovieInfo get_MovieInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Movie.MovieManager.GetMovieInfo);

    B4:
        UnresolvedCall();
    }

    protected GameObject get_MovieRenderTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Component.get_gameObject);

    B9:
        UnresolvedCall();
    }

    public virtual Texture get_Texture()
    {
        return Result();
    }

    public float get_TotalTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Movie.MovieManager.GetMovieInfo(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Movie.MovieManager.GetMovieInfo(/* … */);
        if (x0 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    protected void set_CurrentStatus(UIMovieTextureBase.Status value)
    {
        return;
    }

}

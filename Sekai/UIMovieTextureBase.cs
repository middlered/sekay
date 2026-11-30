// Sekai.UIMovieTextureBase
namespace Sekai;

class UIMovieTextureBase
{
    public UIMovieTextureBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        return;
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

    public virtual UniTask Load(string assetBundleName)
    {
        // Async MoveNext: 1720 bytes, 104 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)
    {
        // Async MoveNext: 1672 bytes, 101 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Movie.MovieManager.PreLoadFromBuildData x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 1208 bytes, 82 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Movie.MovieManager.Play x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.WaitEnd x1
        // Generated implementations: 2, 1220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 1064 bytes, 67 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual UniTask Unload()
    {
        // Async MoveNext: 1124 bytes, 73 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

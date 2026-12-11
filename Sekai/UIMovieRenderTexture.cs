// Sekai.UIMovieRenderTexture
namespace Sekai;

class UIMovieRenderTexture
{
    public UIMovieRenderTexture()
    {
        TailCall(Sekai.UIMovieTextureBase..ctor);
    }

    private RenderTexture CreateRenderTexture(int width, int height)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B4;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsPreparedAtSeekPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B3;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #9
        return Result();

    B9:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B13;
        _ = CriWare.CriMana.Player.status;
        // cmp w0, #5
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Graphics.Blit);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override UniTask<MovieLoadResult> Load(string assetBundleName)
    {
        // Async MoveNext: 4540 bytes, 282 blocks, 93 conditional branches.
        // Async call: CP.LogUtility.LogError x5
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CriWare.CriMana.Player.get_movieInfo x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.Free x2
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.UIMovieRenderTexture.CreateRenderTexture x1
        // Async call: Sekai.UIMovieRenderTexture.ReleaseRenderTexture x1
        // Async call: Sekai.UIMovieTextureBase.AcquireMovieRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.GetMovieControllerFromRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.get_MovieRenderTarget x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Object.GetInstanceID x3
        // Async call: UnityEngine.Object.op_Equality x4
        // Generated implementations: 3, 4800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask<MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, CancellationToken ct, string movieKey)
    {
        // Async MoveNext: 5568 bytes, 341 blocks, 120 conditional branches.
        // Async call: CP.LogUtility.LogError x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CriWare.CriMana.Player.get_movieInfo x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x2
        // Async call: Sekai.Movie.MovieManager.Free x2
        // Async call: Sekai.Movie.MovieManager.PreLoadFromBuildData x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.UIMovieRenderTexture.CreateRenderTexture x1
        // Async call: Sekai.UIMovieRenderTexture.ReleaseRenderTexture x1
        // Async call: Sekai.UIMovieTextureBase.AcquireMovieRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.FreeAndThrowIfCancellationRequested x2
        // Async call: Sekai.UIMovieTextureBase.GetMovieControllerFromRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.get_MovieRenderTarget x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Object.GetInstanceID x3
        // Async call: UnityEngine.Object.op_Equality x4
        // Generated implementations: 3, 5828 bytes total.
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

    public UniTask Play(bool isLoop, Action onFinished)
    {
        // Async MoveNext: 1144 bytes, 77 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Movie.MovieManager.Play x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.WaitEnd x1
        // Async call: Sekai.UIMovieRenderTexture.IsPreparedAtSeekPosition x1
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

    public override UniTask Play(int startFrame, bool isLoop, Action onFinished)
    {
        // Async MoveNext: 1152 bytes, 79 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Movie.MovieManager.Play x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.WaitEnd x1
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

    public UniTask PrepareForRendering()
    {
        // Async MoveNext: 788 bytes, 39 blocks, 14 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.PrepareForRendering x1
        // Generated implementations: 2, 800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PreparePlaybackAsync(int startFrame)
    {
        // Async MoveNext: 860 bytes, 48 blocks, 17 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Movie.MovieManager.PrepareForRendering x1
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Generated implementations: 2, 872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseRenderTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.RenderTexture.Release(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private UniTask<bool> RenderPreparedFrame()
    {
        // Async MoveNext: 844 bytes, 50 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Graphics.Blit x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 2, 936 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public void ResetSeekPositionToStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Movie.MovieManager.SetSeekPosition);

    B4:
        UnresolvedCall();
    }

    public void Seek(int frame)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.LT) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Movie.MovieManager.SetSeekPosition);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask<bool> SeekAsync(int frame)
    {
        // Async MoveNext: 1064 bytes, 53 blocks, 16 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.SeekAndPrepareForRendering x1
        // Async call: Sekai.UIMovieRenderTexture.RenderPreparedFrame x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public override UniTask Unload()
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.UIMovieRenderTexture.<>n__0 x1
        // Async call: Sekai.UIMovieRenderTexture.ReleaseRenderTexture x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsPausedAtSeek()
    {
        return Result();
    }

    public virtual Material get_Material()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public RenderTexture get_RenderTexture()
    {
        return Result();
    }

    public override Texture get_Texture()
    {
        return Result();
    }

    public bool get_UseMemoryPlayback()
    {
        return Result();
    }

    public void set_UseMemoryPlayback(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 5.
}

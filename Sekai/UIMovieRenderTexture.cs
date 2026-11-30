// Sekai.UIMovieRenderTexture
namespace Sekai;

class UIMovieRenderTexture
{
    public UIMovieRenderTexture()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public override UniTask Load(string assetBundleName)
    {
        // Async MoveNext: 2712 bytes, 170 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: CriWare.CriMana.Player.get_movieInfo x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.RenderTexture..ctor x1
        // Generated implementations: 3, 2872 bytes total.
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

    public override UniTask LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)
    {
        // Async MoveNext: 2740 bytes, 170 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: CriWare.CriMana.Player.get_movieInfo x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.PreLoadFromBuildData x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.RenderTexture..ctor x1
        // Generated implementations: 3, 2900 bytes total.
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

    public override UniTask Play(int startFrame, bool isLoop, Action onFinished)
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

    public UniTask PrepareForRendering()
    {
        // Async MoveNext: 1040 bytes, 64 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Movie.MovieManager.PrepareForRendering x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    public override UniTask Unload()
    {
        // Async MoveNext: 616 bytes, 33 blocks, 13 conditional branches.
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.RenderTexture.Release x1
        // Generated implementations: 2, 628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual Material get_Material()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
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

    // Generated implementations without a unique parent method: 1.
}

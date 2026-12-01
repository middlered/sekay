// Sekai.UIMovieTexture
namespace Sekai;

class UIMovieTexture
{
    public UIMovieTexture()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public override UniTask<MovieLoadResult> Load(string assetBundleName)
    {
        // Async MoveNext: 4096 bytes, 272 blocks, 94 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetBundleNames.GetMovieAssetBundleName x1
        // Async call: Sekai.Movie.MovieManager.Free x2
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: Sekai.UIMovieTextureBase.AcquireMovieRenderTarget x1
        // Async call: Sekai.UIMovieTextureBase.GetMovieControllerFromRenderTarget x1
        // Async call: System.String.Format x3
        // Async call: UnityEngine.Component.get_gameObject x7
        // Async call: UnityEngine.GameObject.SetActive x5
        // Async call: UnityEngine.Object.GetInstanceID x3
        // Async call: UnityEngine.Object.op_Equality x5
        // Async call: UnityEngine.Object.op_Inequality x6
        // Generated implementations: 2, 4188 bytes total.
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

    public override UniTask Unload()
    {
        // Async MoveNext: 1048 bytes, 59 blocks, 25 conditional branches.
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override Material get_Material()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Graphic.get_rectTransform);

    B5:
        UnresolvedCall();
    }

    public Graphic get_TargetGraphic()
    {
        return Result();
    }

    public override Texture get_Texture()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}

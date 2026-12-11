// Sekai.Live.Background2DView
namespace Sekai.Live;

class Background2DView
{
    public Background2DView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    public override void MusicStart(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp x20, #1
        if (ArmCondition.LT) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x0 != 0) goto B5;
        goto B17;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Movie.MovieManager.Play(/* … */);
        if (x0 == 0) goto B17;

    B5:
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B17;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B31;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B17;
        goto B30;

    B14:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B17;

    B30:
        UnityEngine.Material.SetFloat(/* … */);

    B31:
        return;

    B17:
        UnresolvedCall();
    }

    public override void OnFailure(float time)
    {
        TailJumpIndirect(x2);
    }

    public override void OnLoad()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x1 == 0) goto B9;
        if (x9 == 0) goto B9;
        // cmp w2, #4
        // ccmp w2, #1, #4, ne
        if (ArmCondition.NE) goto B6;
        Live.Background2DView.SetupMovie(/* … */);
        goto B7;

    B6:
        Live.Background2DView.SetupJacket(/* … */);

    B7:
        _ = UnityEngine.Component.gameObject;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.layer;
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B9:
        UnresolvedCall();
    }

    public override void Pause(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Movie.MovieManager.Pause);

    B6:
        UnresolvedCall();
    }

    public override void Resume(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Movie.MovieManager.Resume);

    B6:
        UnresolvedCall();
    }

    public override void Retry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Movie.MovieManager.Stop);

    B6:
        UnresolvedCall();
    }

    private UniTaskVoid SeekAndPlayMovieAsync(long startMusicTimeMs)
    {
        // Async MoveNext: 1144 bytes, 75 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Movie.MovieManager.GetFrameInfo x1
        // Async call: Sekai.Movie.MovieManager.Play x2
        // Async call: Sekai.Movie.MovieManager.SetSeekPosition x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public override void Setup(BaseLiveController baseController)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #4
        // ccmp w8, #1, #4, ne
        if (ArmCondition.NE) goto B7;
        if (x0 != 0) goto B8;
        goto B21;

    B7:
        if (x0 == 0) goto B21;

    B8:
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B23;
        if (x1 != 0) goto B25;
        goto B13;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B13:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetLive2dModeBackGroundAssetBundleName(/* … */);
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B42;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicUtility.GetJacketResourceInfo(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B21;
        goto B27;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;
        if (x8 == 0) goto B42;

    B21:
        // cmp w20, w8
        if (ArmCondition.LT) goto B17;

    B22:
        if (x0 == 0) goto B42;
        UnityEngine.Camera.Render(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnityEngine.GameObject.SetActive(/* … */);

    B26:
        if (x8 == 0) goto B42;

    B27:
        // cmp x25, x8
        if (ArmCondition.GE) goto B22;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        goto B32;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B32:
        if (x8 == 0) goto B42;
        // cmp x25, x9
        if (ArmCondition.HS) goto B43;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (x21 == 0) goto B42;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x8 == 0) goto B42;
        // cmp x25, x9
        if (ArmCondition.HS) goto B43;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B25;
        goto B42;

    B40:
        if (x8 == 0) goto B42;
        // cmp w20, w8
        if (ArmCondition.HS) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private void SetupMovie(LiveMusicData musicData, MusicCategory category)
    {
        // Async MoveNext: 1732 bytes, 113 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleNames.Get2DModeOriginalMVAssetBundleName x1
        // Async call: Sekai.AssetBundleNames.Get2DModeSekaiMVAssetBundleNameByMusicData x1
        // Async call: Sekai.Live.Background2DView.SetupJacket x1
        // Async call: Sekai.Movie.MovieManager.PreLoad x1
        // Async call: Sekai.Movie.MovieManager.Prepare x1
        // Async call: System.Int32.ToString x1
        // Async call: UnityEngine.Camera.set_targetTexture x1
        // Async call: UnityEngine.Component.get_gameObject x4
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.Shader.Find x1
        // Generated implementations: 2, 1744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}

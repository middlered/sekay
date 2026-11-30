// Sekai.ScreenLayerNewSpecialTrainingAnimation
namespace Sekai;

class ScreenLayerNewSpecialTrainingAnimation
{
    public ScreenLayerNewSpecialTrainingAnimation()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask CheckAnimation()
    {
        // Async MoveNext: 1040 bytes, 57 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GameObject> DeepSearch(string name)
    {
        // Async MoveNext: 872 bytes, 49 blocks, 18 conditional branches.
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.get_name x1
        // Generated implementations: 2, 964 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> EffectLoadAndDownload()
    {
        // Async MoveNext: 1600 bytes, 81 blocks, 26 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.OrderInLayerSetter.set_OrderInLayer x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetEffectLessonBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.ScreenManager.GetLayerObject x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Canvas.get_sortingOrder x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1692 bytes total.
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

    private UniTask LoadAndPlay()
    {
        // Async MoveNext: 2100 bytes, 139 blocks, 70 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.AssetBundleNames.GetMemberStillName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.ScreenLayerNewSpecialTrainingAnimation.SetRawImage x4
        // Async call: UnityEngine.Animator.Play x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 2112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (w8 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    public void OnFinishedAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B4:
        UnresolvedCall();
        CP.SystemUtility.SafeCallback(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 3024 bytes, 173 blocks, 74 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x2
        // Async call: Sekai.ScreenLayerNewSpecialTrainingAnimation.EffectLoadAndDownload x1
        // Async call: Sekai.ScreenManager.RemoveScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 3036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnPlayAnimationSE(string cueName)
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
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerInsertNoti.CancelFriendNotice);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTask Search()
    {
        // Async MoveNext: 1792 bytes, 76 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerNewSpecialTrainingAnimation.DeepSearch x6
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x6
        // Generated implementations: 2, 1804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetRawImage(CustomRawImage rawImage, string name)
    {
        // Async MoveNext: 928 bytes, 55 blocks, 22 conditional branches.
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 940 bytes total.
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

    public void Setup(SpecialTrainingCardInfo cardInfo, Action onFinished)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void Update()
    {
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B3:
        return;
    }

}

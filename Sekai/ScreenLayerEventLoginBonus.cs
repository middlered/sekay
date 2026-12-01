// Sekai.ScreenLayerEventLoginBonus
namespace Sekai;

class ScreenLayerEventLoginBonus
{
    public ScreenLayerEventLoginBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLoginBonusBase..ctor);
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.UnloadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.DisposeImmediate(/* … */);

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B12:
        UnresolvedCall();
    }

    protected override void EndScreen()
    {
        // Generated implementations: 2, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (ArmCondition.GE) goto B8;
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();
        goto B9;

    B8:
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();

    B9:
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.LoginBonusFrontCover.Hide);

    B11:
        UnresolvedCall();
    }

    private UniTask InitializeScreen(UserLoginBonus userLoginBonus)
    {
        // Async MoveNext: 5616 bytes, 351 blocks, 122 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x1
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x2
        // Async call: Sekai.AssetBundleNames.GetEventLoginBonusBundleName x1
        // Async call: Sekai.AssetBundleNames.GetLoginBonusAdditionalAsset x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.LoginBonusCell.SetReceive x1
        // Async call: Sekai.LoginBonusCell.Setup x1
        // Async call: Sekai.MasterDataManager.GetLimitedLoginBonus x1
        // Async call: Sekai.OutGameController.PlayMenuBGM x1
        // Async call: Sekai.ScreenLayerEventLoginBonus.RegisterThumbnail x1
        // Async call: Sekai.ScreenLayerEventLoginBonus.SetAdditionalText x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x1
        // Async call: Sekai.UI.UITextureLoader.Load x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.DateTime.get_Day x1
        // Async call: System.DateTime.get_Hour x1
        // Async call: System.DateTime.get_Minute x1
        // Async call: System.DateTime.get_Month x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x4
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Async call: UnityEngine.Object.DestroyImmediate x1
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
        // Generated implementations: 13, 7604 bytes total.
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

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, #2
        if (ArmCondition.LO) goto B9;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B13;

    B8:
        return;

    B9:
        TailJumpIndirect(x2);

    B10:
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        ScreenLayerLoginBonusBase.ShowRewardScreen(/* … */);
        TailCall(Sekai.ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation);

    B13:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        LoginBonusCell.SetReceiveAnimation(/* … */);
        ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation(/* … */);
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        TailCall(Sekai.ScreenLayerLoginBonusBase.ShowRewardScreen);

    B20:
        TailCall(Sekai.ScreenLayerEventLoginBonus.SetAdditionalText);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void OnClickSkip()
    {
        // Generated implementations: 2, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        ScreenLayerLoginBonusBase.ShowRewardScreen(/* … */);
        TailCall(Sekai.ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation);

    B6:
        // cmp w8, #2
        if (ArmCondition.HS) goto B10;
        if (x8 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.GE) goto B11;
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();
        goto B12;

    B10:
        return;

    B11:
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();

    B12:
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.LoginBonusFrontCover.Hide);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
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
        TailCall(Sekai.ScreenLayerLoginBonusBase.OnExited);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LoginBonusFrontCover.Setup);

    B5:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    protected void RegisterThumbnail(Transform[] roots)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B22;

    B5:
        if (x21 == 0) goto B20;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GE) goto B19;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B24:
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B24;
        goto B15;

    B14:
        // cmp w8, #0
        if (ArmCondition.GT) goto B20;

    B15:
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B6;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SetAdditionalText(bool init = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(UserLoginBonus[] userLoginBonuses)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void SetupLayoutBase(int count)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #9
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B5:
        UnresolvedCall();
    }

    private IEnumerator ShowTextAnimation(string text)
    {
        // Generated implementations: 6, 580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}

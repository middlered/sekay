// Sekai.TitleController
namespace Sekai;

class TitleController
{
    static TitleController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public TitleController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        TailCall(Sekai.SceneEntryPoint..ctor);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    private void AnimationEvent(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        TailCall(Sekai.TitleUIView.StartUILayerAnimation);

    B5:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private static void Authentication()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TitleController.RegisterCaptchaHooks(/* … */);
        TitleController.ShowWaitingDialog(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UserAccountManager.Authentication);

    B4:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        CP.FramerateUtility.SetFrameRate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        SoundManager.ResetOutGameBGMStack(/* … */);
        if (x21 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B8:
        SceneEntryPoint.Awake(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.CreateEmptyBaseCamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.InitializeForLocalCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleMetaManager.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(Sekai.SoundUtility.SetupGlobalSeSettings);

    B25:
        UnresolvedCall();
    }

    private static void CancelWaitAdjust()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x8 == 0) goto B9;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B5:
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void ClearCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (x8 == 0) goto B29;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B3:
        if (w8 == 0) goto B31;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.WriteLog(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        AssetManager.Dispose(/* … */);
        goto B10;

    B18:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        AssetManager.ClearBundleElementCacheAll(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        AssetBundleNames.GetLimitedTitleName(/* … */);
        if (x20 == 0) goto B53;
        if (w8 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B38;
        goto B53;

    B66:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B31:
        UnresolvedCall();
        goto B4;

    B32:
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B34:
        if (w8 == 0) goto B50;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;

    B38:
        AssetManager.ForceDisposeAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        AssetBundleManager.ClearCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.DeleteMasterCache(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        PersistentDataUtility.DeleteAllData(/* … */);
        ApplicationLocalSettings.DeleteCache(/* … */);
        ACLocalCacheData.DeleteCache(/* … */);
        MultiLiveLocalCacheData.DeleteCache(/* … */);
        MusicSettingDataList.DeleteCache(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DeleteCache(/* … */);
        ReadHistoryData.DeleteCache(/* … */);
        UsageHistoryData.DeleteCache(/* … */);
        StreamingLiveLocalCacheData.DeleteCache(/* … */);
        Mysekai.MysekaiRecordSettingDataList.DeleteCache(/* … */);
        UserMvDeckData.DeleteCache(/* … */);
        StampViewLocalSetting.DeleteCache(/* … */);
        MVOnlyDeckCacheData.DeleteCache(/* … */);
        DeckCardOrderLocalSettings.DeleteCache(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B53;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        return;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void CloseWaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B11:
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B3:
        return;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private static void DiscardWaitingDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        TitleController.IsWaitingDialogAlive(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B11;

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        TitleController.IsWaitingDialogAlive(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 == 0) goto B10;
        TitleController.CloseWaitingDialog(/* … */);
        if (w8 != 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        TitleController.CloseWaitingDialog(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static void ExecuteTopicAPI(MasterTopic topic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<PutTopicAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    protected override void ExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        SceneEntryPoint.ExitScene(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TitleController.CancelWaitAdjust(/* … */);
        UnresolvedCall();
        TitleController.Unload(/* … */);
        if (x0 == 0) goto B6;
        Live2D.Live2DManager.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
        goto B15;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogException(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Tweener FadeBgmVolume(float volume)
    {
        // Generated implementations: 2, 200 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x19 == 0) goto B9;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if (x20 == 0) goto B13;

    B5:
        if (w8 == 0) goto B16;

    B6:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetUpdate<object>);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        goto B6;
    }

    private static void FadeOutBgmForCaptcha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.DoTweenExtention.SafeKill(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TitleController.FadeBgmVolume(/* … */);
        TailCall(Unresolved);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private string GetRandomEnumValue<T>()
    {
        if (x24 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B16;

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Enum.GetValues(/* … */);
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        if (x24 == 0) goto B18;
        _ = System.Array.Length;
        if (x25 == 0) goto B18;
        CallIndirect(x9);
        System.Array.GetValue(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        return Result();

    B16:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private static bool IsWaitingDialogAlive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B14;
        // cmp w9, #4
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B13:
        // cmp w8, #5
        return Result();

    B14:
        UnresolvedCall();
    }

    private TitleContent LoadDefaultBackground()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate<object>);
    }

    private TitleContent LoadDefaultLogo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate<object>);
    }

    private GameObject LoadDefaultStartEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate);
    }

    private GameObject LoadGameObject(string assetBundleName, bool isUnloadExitScene = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLimitedTitleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B22:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (w20 == 0) goto B20;
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        return Result();

    B16:
        UnresolvedCall();
    }

    private TitleContent LoadTitleContent(string assetBundleName)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetLimitedTitleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B17:

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B24:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B26:
        return Result();

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B12:
        if (x21 == 0) goto B19;
        TitleContent.Initialize(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static void Login(Action<bool> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UserAccountManager.GetSignedCookieSigunature(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowNetworkIndicatorScreen);

    B7:
        UnresolvedCall();
    }

    private static void LoginErrorProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B1:
        TitleController.CloseWaitingDialog(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 != 0) goto B6;
        goto B8;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B1;

    B11:
        UnresolvedCall();
        TitleController.CloseWaitingDialog(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B8;

    B6:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SceneManager.RequestScene);

    B8:
        UnresolvedCall();
    }

    public void OnApplicationPause(bool pause)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B5;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.Pause);

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.Resume);

    B7:
        UnresolvedCall();
    }

    private static void OnCaptchaBegin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TitleController.FadeOutBgmForCaptcha(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B16;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B12:
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TitleController.CloseWaitingDialog(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private static void OnCaptchaEnd(bool resend)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        TitleController.RestoreBgmAfterCaptcha(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B11;
        goto B27;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        TitleController.RestoreBgmAfterCaptcha(/* … */);
        if ((w19 & (1UL << 0)) != 0) goto B3;

    B8:
        if (w8 == 0) goto B20;
        TailCall(Sekai.TitleController.DiscardWaitingDialog);

    B10:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B27;

    B11:
        if (w9 == 0) goto B21;
        TitleController.IsWaitingDialogAlive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B13:
        if (w8 == 0) goto B25;

    B14:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B28;
        TailCall(Sekai.StartAppWaitingDialog.Show);

    B20:
        UnresolvedCall();
        TailCall(Sekai.TitleController.DiscardWaitingDialog);

    B21:
        UnresolvedCall();
        TitleController.IsWaitingDialogAlive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        TitleController.ShowWaitingDialog(/* … */);
        if (w8 != 0) goto B14;

    B25:
        UnresolvedCall();
        goto B14;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void OnClickClearCache()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetBundleManager.ClearCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.DeleteMasterCache(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        PersistentDataUtility.DeleteAllData(/* … */);
        if (w8 == 0) goto B16;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DeleteCache(/* … */);
        if (w8 == 0) goto B9;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B16:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.DeleteCache(/* … */);
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

    public void OnClickMenu()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = TitleUIView.EnableTapStart;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.UserAccountManager.GetSignedCookieSigunature);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask OnClickMysekaiTutorialFinishedUserCreateAsync()
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnClickResetUser()
    {
        return;
    }

    private void OnClickTitle()
    {
        // Generated implementations: 1, 4 bytes total.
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Notification.FireBaseManager.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B25;
        if (x21 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x20 == 0) goto B34;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        UnityEngine.Animator.Play(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B12:
        if (w8 == 0) goto B29;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B32;

    B15:
        if (x0 == 0) goto B34;
        TitleUIView.FinishUILayerAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        _ = UserAccountManager.Exists;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        TailCall(Sekai.TitleController.StartLoginProcess);

    B19:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B34;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<RuleAgreements>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (x19 == 0) goto B34;
        RuleAcceptDialog.Setup(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B27:
        if (x0 == 0) goto B34;
        TitleContent.FinishIntroduction(/* … */);
        if (w8 != 0) goto B13;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B30:
        if (x0 == 0) goto B34;
        TitleContent.FinishIntroduction(/* … */);

    B32:
        if (x0 == 0) goto B34;
        TitleUIView.FinishUILayerAnimation(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private UniTask OnClickTutorialFinishedUserCreateAsync(bool isMysekai = false)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        // Generated implementations: 2, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void OnFinishAppInfoAPI(bool isSucccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UserAccountManager.Load(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UserAccountManager.Logout(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = UserAccountManager.Exists;
        if (w8 == 0) goto B20;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TitleController.ShowWaitingDialog(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B19:
        return;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        TitleController.ShowWaitingDialog(/* … */);
        TailCall(Sekai.TitleController.StartRegisterUser);

    B23:
        UnresolvedCall();
    }

    private static void OnFinishAuthentication(bool isSuccess, bool needRuleAccept, string removeAssetVersion, UserBanInfo userBanInfo, string[] suiteMasterSplitPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TitleController.OnFinishAuthenticationAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private static UniTask OnFinishAuthenticationAsync(bool isSuccess, bool needRuleAccept, string removeAssetVersion, UserBanInfo userBanInfo, string[] suiteMasterSplitPath)
    {
        // Async MoveNext: 3100 bytes, 158 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Sekai.EnvironmentConfig.get_VersionData x1
        // Async call: Sekai.MasterDataManager.LoadMaster x1
        // Async call: Sekai.RuleAgreements.get_RuleType x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x2
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x6
        // Async call: Sekai.Service.RuleAgreementService..ctor x1
        // Async call: Sekai.Service.RuleAgreementService.GetUserRuleAgreementsAsync x1
        // Async call: Sekai.TitleController.CloseWaitingDialog x2
        // Async call: Sekai.TitleController.LoginErrorProcess x1
        // Async call: Sekai.TitleController.ShowRuleAcceptDialogAsync x1
        // Async call: Sekai.TitleController.ShowWaitingDialog x1
        // Async call: Sekai.TitleUtility.ShowBanInfoDialog x1
        // Async call: Sekai.UserAccountManager.Authentication x1
        // Async call: Sekai.UserAccountManager.UserRuleAgreementAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 3252 bytes total.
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

    private static void OnFinishGetCookie(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.API.APIUtility.ExecuteAppInfoAPI);

    B6:
        if (w8 == 0) goto B7;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B7:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);
    }

    private static void OnFinishLoadMaster(bool isSuccess)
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
        if (w19 == 0) goto B22;
        if (w8 == 0) goto B8;
        WordingManager.AddMasterWording(/* … */);
        if (w8 == 0) goto B9;

    B5:
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 != 0) goto B10;
        goto B16;

    B22:
        if (w8 == 0) goto B23;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B8:
        UnresolvedCall();
        WordingManager.AddMasterWording(/* … */);
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 == 0) goto B16;

    B10:
        CallIndirect(x9);
        _ = ClientConfig.CultureInfo.CultureInfoType;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        _ = ClientConfig.CultureInfo.CultureInfoType;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Globalization.CultureInfo.CreateSpecificCulture(/* … */);
        System.Globalization.CultureInfo.set_CurrentCulture(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<GetSystemAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B23:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B16:
        UnresolvedCall();
    }

    private void OnFinishMenuSignedCookie(bool isSuccess)
    {
        // Generated implementations: 1, 268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.API.APIUtility.ExecuteAppInfoAPI);

    B6:
        if (w8 == 0) goto B7;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B7:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);
    }

    private static void OnFinishRegisterUser(bool isSucccess)
    {
        // Generated implementations: 1, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (w19 == 0) goto B23;
        AppLovinManager.IsSDKInitialized(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B23:
        if (w8 == 0) goto B26;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B10;
        if (x20 == 0) goto B11;

    B8:
        if (x19 == 0) goto B14;

    B25:
        TailCall(AppLovinManager.StartSDKInitialize);

    B26:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B8;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B25;

    B14:
        UnresolvedCall();
    }

    private static void OnFinishSuiteUser(APICore<EmptyRequest, SuiteUser> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;
        if (w8 == 0) goto B16;
        TailCall(Sekai.TitleController.PostProcessLogin);

    B3:
        if (x8 == 0) goto B7;
        // cmp w8, #0x16
        if (ArmCondition.NE) goto B14;
        return;

    B14:
        if (w8 == 0) goto B17;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B16:
        UnresolvedCall();
        TailCall(Sekai.TitleController.PostProcessLogin);

    B17:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B7:
        UnresolvedCall();
    }

    private static void OnFinishSystemAPI(APICore<EmptyRequest, SystemResponse> res)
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
        if (x19 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        MasterDataManager.SaveLoginDate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.ResetParameter(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TitleController.ShowWaitingDialog(/* … */);
        UnresolvedCall();
        CallConstructor<GetSuiteUserAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B16:
        if (w8 == 0) goto B17;
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B17:
        UnresolvedCall();
        TailCall(Sekai.TitleController.LoginErrorProcess);

    B9:
        UnresolvedCall();
    }

    private void OnFinishTitleCall()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogException);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask OnFinishedLogin(bool isSucccess)
    {
        // Async MoveNext: 1124 bytes, 67 blocks, 28 conditional branches.
        // Async call: Sekai.TitleUIView.set_EnableTapStart x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayRandomTitleCall(float delayTime = 0, Action onPlay, Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B20;

    B5:
        if (x19 == 0) goto B17;
        TailJumpIndirect(x2);

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B5;

    B20:
        UnresolvedCall();
        CallConstructor<System.Random>(/* … */);
        if (w8 == 0) goto B24;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B25;

    B22:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B13;
        goto B18;

    B17:
        return;

    B24:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B22;

    B25:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B18;

    B13:
        _ = System.Array.Length;
        if (x22 == 0) goto B18;
        CallIndirect(x9);
        System.Array.GetValue(/* … */);
        if (x0 == 0) goto B18;
        // cmp x8, x9
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        TailCall(Sekai.TitleController.PlayTitleCallCore);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void PlayTitleCall(SoundDefine.TitleCallValues titleCallType, float delayTime = 0, Action onPlay, Action onFinish)
    {
        TailCall(Sekai.TitleController.PlayTitleCallCore);
    }

    private void PlayTitleCallCore(SoundDefine.TitleCallValues titleCallType, float delayTime = 0, Action onPlay, Action onFinish)
    {
        // Generated implementations: 2, 348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B5;
        SoundManager.DelayCall(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private static void PostProcessLogin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Purchase.PurchaseManager.Initialize(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TitleController.CloseWaitingDialog(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UserTutorial.TutorialStatus;
        goto B15;

    B8:

    B15:
        TutorialManager.Initialize(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TitleController.RefeshUnreadTopic(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UserAccountManager.LoginCompleted(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private static void RefeshUnreadTopic()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UserDataManager.GetUnreadTopics(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;
        // cmp w8, #1
        if (x19 == 0) goto B12;
        if (ArmCondition.LT) goto B20;
        goto B9;

    B39:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;

    B9:
        if (x21 == 0) goto B32;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B39;
        UnresolvedCall();
        goto B39;

    B12:
        if (ArmCondition.LT) goto B30;

    B14:
        if (x8 == 0) goto B32;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x19 != 0) goto B43;
        goto B32;

    B20:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B22;

    B44:
        TitleController.ExecuteTopicAPI(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B45;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B27:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();
        goto B44;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B30:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void RegisterCaptchaHooks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator RemoveUnnecessaryAssetBundles(string removeAssetVersion)
    {
        // Generated implementations: 6, 412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static void RestoreBgmAfterCaptcha()
    {
        // Generated implementations: 1, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B5;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Extensions.DoTweenExtention.SafeKill(/* … */);
        if (x19 == 0) goto B12;
        TitleController.FadeBgmVolume(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        TailCall(Unresolved);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupTitleBackground()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B79;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TitleUtility.GetDisplayLimitedTitle(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x8 == 0) goto B80;
        TitleController.LoadTitleContent(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B81;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetLimitedTitleName(/* … */);
        if (x25 == 0) goto B82;
        SoundManager.LoadSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B87;
        CallIndirect(x9);

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B83;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.GetLimitedTitleName(/* … */);
        if (x24 == 0) goto B84;
        SoundManager.AddUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        goto B126;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        CallIndirect(x9);

    B126:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B128;
        UnresolvedCall();

    B128:
        if (x0 == 0) goto B79;
        UserDataManager.AddTemporaryCache(/* … */);
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B51;

    B47:
        if (w8 == 0) goto B56;

    B48:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B62;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B51:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B79;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B79;
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B57:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B79;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B79;
        UnresolvedCall();

    B62:
        if (x20 == 0) goto B79;
        if (x23 == 0) goto B79;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        if ((w9 & (1UL << 0)) != 0) goto B130;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B130:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B78;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B66;

    B75:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B76:
        return;

    B77:
        UnresolvedCall();
        goto B116;

    B78:
        UnresolvedCall();
        goto B116;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        goto B116;

    B81:
        UnresolvedCall();
        goto B116;

    B82:
        UnresolvedCall();
        goto B116;

    B83:
        UnresolvedCall();
        goto B116;

    B84:
        UnresolvedCall();
        goto B116;

    B85:
        UnresolvedCall();
        goto B116;

    B86:
        UnresolvedCall();
        goto B116;

    B87:
        UnresolvedCall();
        goto B116;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B109;
        goto B107;
        goto B107;
        goto B107;
        goto B109;
        goto B109;
        goto B107;

    B107:
        goto B110;
        goto B109;

    B109:

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        CP.LogUtility.LogException(/* … */);
        goto B126;

    B115:
        UnresolvedCall();
        UnresolvedCall();

    B116:
        UnresolvedCall();
        goto B125;
        goto B131;
        goto B131;
        goto B131;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B123;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B76;
        UnresolvedCall();

    B123:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowConfirmCacheClearDialog()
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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private static UniTask<bool> ShowRuleAcceptDialogAsync(RuleAgreements ruleAgreements)
    {
        // Async MoveNext: 1096 bytes, 42 blocks, 12 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource<__Il2CppFullySharedGenericType>.get_Task x1
        // Async call: Sekai.RuleAcceptDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ShowWaitingDialog(string messageKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B23:
        if (w8 == 0) goto B31;

    B24:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B17;
        TailCall(Sekai.StartAppWaitingDialog.SetText);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B9:
        if (w8 == 0) goto B15;
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B16;

    B11:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B17;

    B28:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B14:
        return;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B28;

    B17:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        if (x8 != 0) goto B5;
        ApplicationLocalSettings.SetupSystemVolume(/* … */);
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        SoundManager.SetupVolume(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B12;
        TitleUIView.InitUILayerAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.AdRewardManager.Reinitialize);

    B12:
        UnresolvedCall();
    }

    private UniTask StartApplication()
    {
        // Async MoveNext: 2148 bytes, 134 blocks, 52 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CP.SocialController.get_InLoginProcess x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SceneManager.RequestScene x2
        // Async call: Sekai.SocialManager.GetInheritVerifyToken x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 2160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StartLoginProcess()
    {
        // Generated implementations: 3, 1000 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B18;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B3:
        if (w8 == 0) goto B20;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.WriteLog(/* … */);
        if (x0 == 0) goto B21;
        TitleUIView.set_EnableTapStart(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        SoundManager.PlaySEOneShot(/* … */);
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B21;
        UnityEngine.Animator.SetTrigger(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        if (x0 == 0) goto B21;
        TitleUIView.FadeOutUILayer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B17:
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
        if (x8 != 0) goto B2;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        goto B4;

    B21:
        UnresolvedCall();
    }

    private IEnumerator StartProcess()
    {
        // Generated implementations: 14, 5928 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static void StartRegisterUser()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TitleController.RegisterCaptchaHooks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UserAccountManager.RegisterUser);

    B6:
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TitleController.UnloadTitleContent(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask UnloadTitleCall()
    {
        // Async MoveNext: 1192 bytes, 66 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UnloadTitleContent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B18:
        if (w9 == 0) goto B21;

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B5:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        TitleContent.Dispose(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        TitleContent.Dispose(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private static UniTask WaitAdjust()
    {
        // Async MoveNext: 1792 bytes, 99 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.LogUtility.WriteLog x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.TitleController.Authentication x2
        // Async call: Sekai.TitleController.CancelWaitAdjust x2
        // Async call: Sekai.TitleController.<>c__DisplayClass44_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 2056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsLimitedTitleValid()
    {
        // cmp x8, #0
        return Result();
    }

}

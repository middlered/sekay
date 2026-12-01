// Sekai.GroupAreaButton
namespace Sekai;

class GroupAreaButton
{
    public GroupAreaButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask ExecuteOneTimeBehaviourAPIAsync()
    {
        // Async MoveNext: 1444 bytes, 74 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GroupAreaButton.GetUserOneTimeBehaviorAreaRelease x1
        // Async call: Sekai.PostUserOneTimeBehaviorApi..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Nullable<OneTimeBehaviorType> GetUserOneTimeBehaviorAreaRelease()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp w8, #0x12
        if (ArmCondition.LE) goto B16;
        // cmp w8, #0x13
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #0x14
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #0x15
        if (ArmCondition.NE) goto B23;
        goto B22;

    B16:
        // cmp w8, #0x11
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B23;
        goto B22;

    B19:
        goto B22;

    B20:
        goto B22;

    B21:

    B22:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B23:
        return Result();
    }

    private void GotoEventStory(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        ScreenManager.ReleaseLoadingScreen(/* … */);
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.IsPassedCurrentTime(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerEventStorySelect.BootData>(/* … */);
        if (x20 == 0) goto B23;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B18;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.RemoveScreen(/* … */);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.PushUIScreen(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B23:
        UnresolvedCall();
    }

    public void OnClickButton()
    {
        // Generated implementations: 3, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterArea(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B14:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);
    }

    private UniTask PlayReleaseAnimation()
    {
        // Async MoveNext: 2400 bytes, 154 blocks, 63 conditional branches.
        // Async call: CP.SystemUtility.WaitForSeconds x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 2412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayReleaseAnimationIfNeeded()
    {
        // Async MoveNext: 1404 bytes, 84 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.GroupAreaButton.GetUserOneTimeBehaviorAreaRelease x1
        // Async call: Sekai.MasterDataManager.GetMasterArea x1
        // Async call: Sekai.UserDataManager.GetReleaseCondition x1
        // Async call: Sekai.UserDataManager.GetUserOneTimeBehavior x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Generated implementations: 2, 1416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetUpShopIcons(int areaId)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B22;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B34;
        // cmp w8, w19
        if (ArmCondition.NE) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        AreaUtility.IsShopReleased(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B39;
        WorldMapShopIcon.SetUp(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        UnityEngine.Transform.set_localPosition(/* … */);

    B20:
        if (x0 == 0) goto B36;
        UnresolvedCall();
        goto B7;

    B22:

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w8, w19
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        goto B40;

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        goto B40;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B40;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int areaId, int currentAreaId, AreaTimeType areaTimeType, Action<int> onClickGroupArea)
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        AreaController.GetUserArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetGroupAreaImageBundleName(/* … */);
        AssetBundleNames.GetGroupAreaImageFileName(/* … */);
        if (x26 == 0) goto B19;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x25 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x24 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        GroupAreaButton.SetUpShopIcons(/* … */);
        if (x0 == 0) goto B19;
        // cmp w21, w22
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterArea(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        GroupAreaButton.SetupBalloon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        AreaUtility.CanExistArea(/* … */);
        if (x8 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B19:
        UnresolvedCall();
    }

    private void SetupBalloon(UserArea userArea, AreaTimeType areaTImeType)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B22;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x25 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B9;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        // cmp w26, w8
        if (ArmCondition.GE) goto B22;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 == 0) goto B53;
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B8;
        goto B45;

    B53:
        UnresolvedCall();
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B8;

    B45:
        if (x0 == 0) goto B44;
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if (x24 != 0) goto B7;
        goto B44;

    B22:
        if (x8 == 0) goto B44;
        if (ArmCondition.LT) goto B36;
        // cmp w9, w8
        // cmp w9, #0
        if (x0 != 0) goto B26;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B26:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B44;
        if (x22 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B43;

    B36:
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;
        goto B43;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B43;

    B40:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();
    }

    public void SwitchBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.LT) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B11;
        WorldMapBalloon.ChangeTo(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void Update()
    {
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B2;
        GroupAreaButton.SwitchBalloon(/* … */);

    B2:
        return;
    }

    public int get_AreaId()
    {
        return Result();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

    public RectTransform get_ImageRectTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsPlayingAnimation()
    {
        return Result();
    }

    public void set_AreaId(int value)
    {
        return;
    }

    public void set_IsPlayingAnimation(bool value)
    {
        return;
    }

}

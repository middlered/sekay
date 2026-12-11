// Sekai.CheerfulCarnival.TopController
namespace Sekai.CheerfulCarnival;

class TopController
{
    public TopController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CacheTeamFlagTexture(Dictionary<int, Texture2D> teamFlagTex)
    {
        TailCall(Unresolved);
    }

    public void DisableResultSchedule()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void EnableResultSchedule()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.TopController.<>c__DisplayClass47_0>(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.To(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void HideResult(int index)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.CheerfulCarnival.ResultScheduleUnit.HideResult);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private void OnCreatedExchangeHeader(MasterEvent eventData, HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x20 == 0) goto B8;
        TailCall(Sekai.EventItemHeaderExtension.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.TopController.<>c__DisplayClass53_0>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask RefreshAsync(MasterEvent eventData, string rankingText)
    {
        // Async MoveNext: 1500 bytes, 95 blocks, 40 conditional branches.
        // Async call: Sekai.CheerfulCarnival.TopController.RefreshAsyncInternal x1
        // Async call: Sekai.CheerfulCarnival.TopController.RefreshScheduleAsync x1
        // Generated implementations: 2, 1512 bytes total.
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

    private UniTask RefreshAsyncInternal(MasterEvent eventData, string rankingText)
    {
        // Async MoveNext: 3424 bytes, 226 blocks, 70 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.AssetBundleNames.GetEventLogoBundleName x1
        // Async call: Sekai.AssetBundleNames.GetEventScreenBundleName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x2
        // Async call: Sekai.CheerfulCarnival.TopController.RefreshTeamInfo x1
        // Async call: Sekai.EventBreakTimeController.Initialize x1
        // Async call: Sekai.EventUtility.GetClosedAtText x1
        // Async call: Sekai.EventUtility.GetNextEpisodeTextFrom x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.ScreenLayerHeader.InitializeExtension x1
        // Async call: Sekai.ScreenLayerHeader.UpdateExtensionHeader x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UIPartsDayNumber.Setup x1
        // Async call: Sekai.UIUtility.GetHoldedAspectScaleSize x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x5
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.RectTransform.get_rect x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 4, 3500 bytes total.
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

    public UniTask RefreshScheduleAsync(MasterEvent eventData, GetUserTeamPointResponce.Data[] data)
    {
        // Async MoveNext: 2004 bytes, 137 blocks, 50 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CheerfulCarnival.ResultScheduleUnit.RefreshAggregate x1
        // Async call: Sekai.CheerfulCarnival.ResultScheduleUnit.RefreshForNotYetAnnounced x1
        // Async call: Sekai.CheerfulCarnival.TopController.SetMyTeamResultTexture x1
        // Async call: Sekai.EventUtility.TryGetCheerfulCarnivalSummaryFrom x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Generated implementations: 4, 2120 bytes total.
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

    public void RefreshTeamInfo(MasterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        return;

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetActiveBonusMissionBadge(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveBonusMissionButton(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetActiveNewStoryBadge(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetActiveStoryButton(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetEnabledGroupAreaButton(bool isEnable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetLiveButtonEnable(bool isEnable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetMyTeamResultTexture(ResultScheduleUnit unit, GetUserTeamPointResponce.Data winTeamData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, w9
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CheerfulCarnival.ResultScheduleUnit.SetResult(/* … */);
        CheerfulCarnival.ResultScheduleUnit.ShowResult(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ShowResult(int index)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.CheerfulCarnival.ResultScheduleUnit.ShowResult);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedBonusMissionButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedEventStoryButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedExchangeShop()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedGroupArea()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedInfoButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedLive()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelectedRanking()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}

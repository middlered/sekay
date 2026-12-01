// Sekai.Mysekai.ScreenLayerMysekaiNotice
namespace Sekai.Mysekai;

class ScreenLayerMysekaiNotice
{
    static ScreenLayerMysekaiNotice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public ScreenLayerMysekaiNotice()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void Awake()
    {
        Mysekai.ScreenLayerMysekaiNotice.SetupCollectItem(/* … */);
        Mysekai.ScreenLayerMysekaiNotice.SetupRightUpperMessage(/* … */);
        Mysekai.ScreenLayerMysekaiNotice.SetupRightUnderMessage(/* … */);
        Mysekai.ScreenLayerMysekaiNotice.SetupLeftUpperMessageNoticeController(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.SetupTopMessage);
    }

    public void DefaultNotice(string description, string assetBundleName, string resourceName, ColorEntry colorEntry, string seName)
    {
        // Generated implementations: 2, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiNotice.<>c__DisplayClass59_0>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B19;
        Mysekai.Site.SiteManager.IsInHarvestSite(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B19;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B19;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.IsPlaying(/* … */);
        if (w0 == 0) goto B17;

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.Mysekai.SlideNoticeRelationController<object>.Enqueue);

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        Mysekai.SlideNoticeRelationController<object>.Enqueue(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.UpdateMessageCount);

    B19:
        UnresolvedCall();
    }

    private string GetMysekaiName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B40;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B44;
        return Result();

    B40:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:

    B42:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = Mysekai.MysekaiMultiplayController.MysekaiUserName;
        TailCall(System.String.Format);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B44:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 == 0) goto B48;

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B46:
        if (w8 == 0) goto B50;

    B47:
        goto B42;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B50:
        UnresolvedCall();
        goto B47;

    B36:
        UnresolvedCall();
    }

    private MySekaiMissionNoticeViewData GetPlayingMissionData(int missionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        goto B5;

    B4:
        if (x0 == 0) goto B15;

    B5:
        _ = ResourcePool<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B15;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B15;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B15;
        ResourcePool<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public UniTask HideOtherMysekaiNameNotice(float delay, float duration)
    {
        // Async MoveNext: 944 bytes, 57 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosY x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideSiteEnvironmentInfo(float delay, float duration)
    {
        // Async MoveNext: 1000 bytes, 63 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosY x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void NoticeBrokenTool(MasterMysekaiTool mysekaiTool)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.SetupToolNotice);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void NoticeCollectItem(string itemName, string assetBundleName, string resourceName, int getCount, bool isLimit, bool isNew, bool isRare)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Enqueue);

    B6:
        UnresolvedCall();
    }

    public void NoticeEventBreakTimeMaxPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);
    }

    public void NoticeEventBreakTimeReachBorder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);
    }

    public UniTask NoticeMissionProgress(MasterMysekaiNormalMission mission, int before, int after)
    {
        // Async MoveNext: 1712 bytes, 106 blocks, 39 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiNotice.GetPlayingMissionData x1
        // Async call: Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.RefreshDriver x1
        // Async call: Sekai.Mysekai.SlideNoticeRelationController<object>.Enqueue x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1860 bytes total.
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

    public void NoticeSaveLayout()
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
        if (x0 == 0) goto B9;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Enqueue);

    B9:
        UnresolvedCall();
    }

    public void NoticeWearOutTool(MasterMysekaiTool mysekaiTool)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.SetupToolNotice);

    B2:
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.RemoveMysekaiMissionHandler);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.UserDataManager.AddMysekaiMissionHandler);

    B4:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose(/* … */);

    B4:
        if (x0 == 0) goto B6;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose(/* … */);

    B6:
        if (x0 == 0) goto B8;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B10;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B12;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose(/* … */);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Dispose);

    B14:
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void RefreshMissionContent()
    {
        // Generated implementations: 2, 96 bytes total.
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
        if (x8 == 0) goto B32;
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiNotice.<>c__DisplayClass73_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B51;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B12:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B29;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x23 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B17:

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x23 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;
        if (x28 == 0) goto B7;
        // cmp w23, w24
        if (ArmCondition.LE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B7;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMissionNoticeWait(bool isWait)
    {
        return;
    }

    private void SetupCollectItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestCollectItemNoticeViewData>(/* … */);
        if (x20 == 0) goto B7;
        CallIndirect(x9);
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize);

    B7:
        UnresolvedCall();
    }

    private void SetupLeftUpperMessageNoticeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        UnresolvedCall();
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiMissionNoticeViewData>(/* … */);
        if (x20 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeRelationController<object>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B26:
        if (w8 == 0) goto B36;
        UnresolvedCall();
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B29:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B32:
        // cmp w8, #2
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B35;
        TailCall(Unresolved);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupRightUnderMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize);

    B12:
        UnresolvedCall();
    }

    private void SetupRightUpperMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<ResourcePool<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Mysekai.MySekaiCommonNoticeViewData>(/* … */);
        if (x20 == 0) goto B7;
        CallIndirect(x9);
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Initialize);

    B7:
        UnresolvedCall();
    }

    private void SetupToolNotice(MasterMysekaiTool mysekaiTool, MysekaiNoticeType noticeType)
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

    B2:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        if (x22 == 0) goto B16;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiToolTransparentThumbnail(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetMysekaiToolTransparentThumbnailFileName(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B12;
        if (w8 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);

    B12:
        // cmp w21, #2
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B20;

    B14:
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        TailCall(Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.Enqueue);

    B16:
        return;

    B26:
        if (w8 != 0) goto B20;
        goto B14;

    B22:
        if (w8 != 0) goto B11;
        goto B10;

    B24:
        UnresolvedCall();
    }

    private void SetupTopMessage()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowOtherMysekaiNameNotice(float delay, float duration)
    {
        // Async MoveNext: 1200 bytes, 74 blocks, 25 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosY x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiNotice.GetMysekaiName x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.UI.CustomImage.set_Alpha x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
        // Generated implementations: 2, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowSiteEnvironmentInfo(float delay, float duration)
    {
        // Async MoveNext: 1404 bytes, 88 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosY x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetDelay<object> x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.MasterDataManager.GetMysekaiPhenomena x1
        // Async call: Sekai.Mysekai.SiteMapPhenomenaView.Setup x1
        // Async call: Sekai.Mysekai.SiteMapPhenomenaView.UpdatePhenomena x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.UI.CustomImage.set_Alpha x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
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

    private void UpdateMessageCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.EnqueueViewDataCount;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B12;
        _ = Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.EnqueueViewDataCount;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

}

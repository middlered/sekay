// Sekai.Mysekai.MysekaiMultiplayController
namespace Sekai.Mysekai;

class MysekaiMultiplayController
{
    static MysekaiMultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MysekaiMultiplayController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LoginStatusKeeper>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.PostHousingExhibitionService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void ChangeBlockStatus(long userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int64.ToString(/* … */);
        if (x19 == 0) goto B12;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x19 == 0) goto B12;
        Mysekai.PlayerAvatarPresenter.UpdatePlayerNameText(/* … */);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.Multi.MysekaiChatWindow.UpdateContent(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void ChangeVisitType(MysekaiRoomAcceptUserType mysekaiRoomAcceptUserType)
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
        if (x0 == 0) goto B18;
        UserDataManager.GetMysekaiRoomAcceptUserType(/* … */);
        // cmp w0, w19
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiVisitSettingRequest>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B20;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B20:
        UnresolvedCall();
        goto B21;

    B12:

    B21:
        CallIndirect(x9);
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.GetKickoutTargetUserIds(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiVisitSettingApi>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B18;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public UniTask<bool> CreatePlayerAsync(CancellationToken ct)
    {
        // Async MoveNext: 672 bytes, 26 blocks, 8 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.CreatePlayerAsync x1
        // Generated implementations: 2, 764 bytes total.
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

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        Mysekai.Multi.RoomBase.ClearCallbacks(/* … */);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.GameStateManager.RemoveContext);

    B9:
        UnresolvedCall();
    }

    public UniTask ExecuteEntryMysekaiRoomApi()
    {
        // Async MoveNext: 1712 bytes, 101 blocks, 44 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.IsExhibitionMode x1
        // Generated implementations: 2, 1724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecutePostHousingExhibitionVisitApi()
    {
        // Async MoveNext: 1820 bytes, 106 blocks, 45 conditional branches.
        // Async call: Sekai.Mysekai.PostHousingExhibitionService.SendIdSearchVisitApi x1
        // Async call: Sekai.Mysekai.PostHousingExhibitionService.SendRandomVisitApi x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecutePostUserMysekaiRoomApi()
    {
        // Async MoveNext: 1652 bytes, 76 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.PostUserMysekaiRoomApi..ctor x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: System.Action..ctor x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int64.Parse x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2616 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<long> GetKickoutTargetUserIds(MysekaiRoomAcceptUserType mysekaiRoomAcceptUserType)
    {
        // Generated implementations: 3, 292 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 != 0) goto B20;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public SubmitEntryData GetMysekaiHousingCompetitionSubmitData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static bool IsExhibitionMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B4;
        _ = MysekaiBootData.IsExhibitionMode;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.HasUserMysekaiReleaseElement(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        if (x8 == 0) goto B14;
        // cmp w8, #0
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool IsVisiting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 != 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B2;

    B4:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        return Result();
    }

    public void OnAvatarInstantiate(NetworkObject nobj, GameObject go)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.Multi.MysekaiMultiplayNPCController.OnInstantiateNPC(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiMultiplayPlayerController.OnInstantiatePlayer(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnBGMChange(MysekaiMusicPlayFixtureSettingList mysekaiMusicPlayFixtureSettingList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        if (x21 == 0) goto B9;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B9;
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId(/* … */);
        if (x21 == 0) goto B9;
        Mysekai.MysekaiBGMManager.PlayBGMAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.SetMusicPlayFixtureSettingList);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnDestroy()
    {
        if (x0 == 0) goto B2;
        LoginStatusKeeper.Stop(/* … */);

    B2:
        if (x1 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StopCoroutine);

    B4:
        return;
    }

    private void OnFinishHousingExhibitionEntryApi(APICore<EmptyRequest, UserMysekaiHousingExhibitionEntryResponse> apicore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        Mysekai.MysekaiMissionUtility.SetNoticeWait(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiOtherPlayerRoomEntryModel>(/* … */);
        TailCall(Unresolved);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UIUtility.DestroyLiveTransition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog);

    B11:
        UnresolvedCall();
    }

    private void OnInterruptionHousingExhibitionEntryApi()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        LoginStatusKeeper.Stop(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UIUtility.DestroyLiveTransition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.OpenErrorDialog);

    B7:
        UnresolvedCall();
    }

    private void OnRejoinCompleted()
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
        if (x0 == 0) goto B30;
        Mysekai.AvatarDataStore.ExistsPlayer(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B13:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        Mysekai.MysekaiMultiplayController.CreatePlayerAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B30:
        UnresolvedCall();
    }

    private void OnUpdatedMysekaiSiteLayout(int mysekaiSiteId)
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B5:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnUseRoomDoor(UseRoomDoorPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x8 == 0) goto B30;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B30;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B30;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B14:
        _ = Mysekai.MysekaiSiteModel.SiteType;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B30;
        // cmp w21, w8
        if (ArmCondition.NE) goto B29;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B31;
        goto B30;

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B31:
        if ((w19 & (1UL << 0)) == 0) goto B26;
        if (x0 == 0) goto B30;
        Mysekai.RoomController.OpenDoorAsync(/* … */);
        goto B28;

    B26:
        if (x0 == 0) goto B30;
        Mysekai.RoomController.CloseDoorAsync(/* … */);

    B28:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private IEnumerator PostChatLogEveryTenSeconds()
    {
        // Generated implementations: 6, 548 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator PostUserMysekaiRoomChatApi(List<UserReportChat> chatLog)
    {
        // Generated implementations: 8, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private UniTaskVoid ProcessLayoutUpdateTasksSequentially()
    {
        // Async MoveNext: 1464 bytes, 83 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SetEmote(int actionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        if (w0 == 0) goto B6;
        return;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B22;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B22:
        UnresolvedCall();
        goto B23;

    B13:

    B23:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(Sekai.SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set);

    B20:
        UnresolvedCall();
    }

    public void SetIdleEmote()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.SetEmote);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        return;
    }

    private void SetMusicPlayFixtureSettingList(List<MysekaiMusicPlayFixtureSetting> mysekaiMusicPlayFixtureSettings)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.MysekaiOtherPlayerRoomEntryModel.SetUserMysekaiMusicPlayFixtureSettings);

    B14:
        UnresolvedCall();
    }

    public void Setup(bool isOffline = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.AddScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.Multi.MysekaiMultiplayRoomController.Setup(/* … */);
        Mysekai.MysekaiMultiplayController.SetupRoom(/* … */);
        Mysekai.MysekaiMultiplayController.SetupHUDCallBack(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #0
        TailCall(Sekai.LoginStatusKeeper.Run);

    B10:
        UnresolvedCall();
    }

    public void SetupForMysekaiHousingCompetition(SubmitEntryData submitEntryData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Mysekai.GameStateManager.AddContext(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiOtherPlayerRoomEntryModel>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.Setup);

    B4:
        UnresolvedCall();
    }

    public void SetupHUDCallBack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void SetupMultiUI(ScreenLayerMysekaiMultiplayUI layerUI)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupRoom()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        goto B7;

    B6:
        // cmp x9, x8

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void StartStatusKeeper()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        TailCall(Sekai.LoginStatusKeeper.Run);

    B2:
        UnresolvedCall();
    }

    private UniTask UpdatedMysekaiSiteLayout(int mysekaiSiteId, Action OnFinish)
    {
        // Async MoveNext: 2444 bytes, 132 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Sekai.ConnectingSubWindowDialog.Setup x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.ScreenManager.InstantiateDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.PlayMysekaiTransition x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Int64.Parse x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 6, 2888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask UpdatedMysekaiSiteLayoutInternal(int mysekaiSiteId, Action onFinish)
    {
        // Async MoveNext: 4340 bytes, 299 blocks, 128 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.ClearAllTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.RemoveFixtureAll x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 4352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_LayoutSyncStarted()
    {
        return Result();
    }

    public int get_MysekaiHousingExhibitionId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiOtherPlayerRoomEntryModel get_MysekaiOtherPlayerRoomEntryModel()
    {
        return Result();
    }

    public int get_MysekaiRank()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_MysekaiUserName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public SubmitEntryData get_SubmitEntryData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public UserMysekaiGate get_UserMysekaiGateData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public List<UserMysekaiMusicPlayFixtureSetting> get_UserMysekaiMusicPlayFixtureSettings()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public List<UserMysekaiSiteHousingLayout> get_UserMysekaiSiteHousingLayouts()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public void set_LayoutSyncStarted(bool value)
    {
        return;
    }

}

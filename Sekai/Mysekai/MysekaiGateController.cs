// Sekai.Mysekai.MysekaiGateController
namespace Sekai.Mysekai;

class MysekaiGateController
{
    public MysekaiGateController()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private UniTask AppearCharacterRandomPositions(ICollection<int> unitIds, CancellationToken ct)
    {
        // Async MoveNext: 5340 bytes, 301 blocks, 114 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ClientConfig.Mysekai.get_CharacterCommunicationDistance x1
        // Async call: Sekai.ClientConfig.Mysekai.get_CharacterOverlapDistance x1
        // Async call: Sekai.Mysekai.MysekaiGateController.CreateCharacter x1
        // Async call: Sekai.Mysekai.MysekaiGateController.CreateCharacterRandomPosition x3
        // Async call: Sekai.Mysekai.MysekaiSiteModel.GetNotPlacedFloorInTargetRange x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Min x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 4, 5376 bytes total.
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

    private UniTask<NPCAvatarPresenter> CreateCharacter(int characterId, Vector3 position, CancellationToken ct)
    {
        // Async MoveNext: 1996 bytes, 127 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2228 bytes total.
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

    private UniTask<NPCAvatarPresenter> CreateCharacterRandomPosition(int characterId, CancellationToken ct, int maxDistance = 3)
    {
        // Async MoveNext: 2344 bytes, 157 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.MysekaiGateController.GetRandomPosition x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.UpdateWalkableGridPositionList x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private int[] GetCharacterUnitIds(UserMysekaiGateCharacter gateCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B7:
        UnresolvedCall();
    }

    private Vector3 GetRandomPosition(ISiteController siteController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B8:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        return Result();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        return Result();

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B14:
        UnresolvedCall();
    }

    private UniTask OnEndCutSceneAsync()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B30;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B32;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B21;

    B32:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B26;
        goto B30;

    B33:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;

    B26:
        Mysekai.Timeline.FixtureTimelineDataStore.ClearNpcFixtureTimelineAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.AvatarDataStore.DisposeNPCAll(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        return Result();

    B30:
        UnresolvedCall();
    }

    private UniTask OnStartCutSceneAsync(NPCAvatarPresenter targetCharacter)
    {
        // Generated implementations: 1, 16 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B56;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B56:
        UnresolvedCall();
        goto B57;

    B10:

    B57:
        CallIndirect(x9);

    B12:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        Mysekai.NPCAvatarPresenter.HideAndCancelObjective(/* … */);
        goto B12;

    B29:
        if (x20 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B46;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B30;
        goto B37;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask PlayCloseGateAsync(string timelineAssetBundleName, string timelineAssetName, FixtureController gate, CancellationToken ct)
    {
        // Async MoveNext: 928 bytes, 53 blocks, 23 conditional branches.
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForWithoutNPCAsync x1
        // Generated implementations: 2, 940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayGateCharacterAppearTimeline(FixtureController gate, int[] characterUnitIds, CancellationToken ct)
    {
        // Async MoveNext: 5916 bytes, 365 blocks, 149 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.FixtureController.HideEffect x1
        // Async call: Sekai.Mysekai.FixtureController.ShowEffect x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.MysekaiGateController.PlayCloseGateAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateController.PlayGateCharacterAppearTimelineInternal x2
        // Async call: Sekai.Mysekai.MysekaiGateController.TryCancelIfFixtureActionGate x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 6028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayGateCharacterAppearTimelineInternal(string timelineAssetBundleName, string timelineAssetName, FixtureController gate, int characterUnitId, CancellationToken ct)
    {
        // Async MoveNext: 3360 bytes, 206 blocks, 78 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x2
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.ReleaseUsingFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjectiveImmediatelyTimeline x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 6, 4036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetVisitingCharacterFromGateFlag(bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void SetVisitingCharacterFromGateStatusEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.VisitingCharacterFromGateStatusChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButtonEventData>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        UnresolvedCall();
    }

    private void SetVisitingCharacterFromGateStatusStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.VisitingCharacterFromGateStatusChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButtonEventData>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private UniTask<bool> SetupNPC(List<UserMysekaiGateCharacter> userCharacters, CancellationToken ct)
    {
        // Async MoveNext: 2128 bytes, 116 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.CreateNPC x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiGateController.GetCharacterUnitIds x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.op_Inequality x1
        // Generated implementations: 3, 2320 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupNPCVisiting(List<UserMysekaiGateCharacter> userMysekaiGateCharacters, CancellationToken ct, Action onCameFirstTime)
    {
        // Async MoveNext: 2504 bytes, 138 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiGateController.AppearCharacterRandomPositions x1
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNPC x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupIds x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 4, 2648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupNpcVisitingAsync(bool visitingFromGate, List<UserMysekaiGateCharacter> userMysekaiGateCharacters, CancellationToken ct, Action onCameFirstTime, bool hasReturnedFromOtherRoom = false)
    {
        // Async MoveNext: 2404 bytes, 152 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNPCVisiting x1
        // Async call: Sekai.Mysekai.MysekaiGateController.ShowCharacterFromGate x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetCompleteFirstTalk x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 2416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowCharacterFromGate(List<UserMysekaiGateCharacter> userMysekaiGateCharacters, CancellationToken ct)
    {
        // Async MoveNext: 1748 bytes, 103 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.MysekaiGateController.PlayGateCharacterAppearTimeline x1
        // Async call: Sekai.Mysekai.MysekaiGateController.SetVisitingCharacterFromGateStatusEnd x2
        // Async call: Sekai.Mysekai.MysekaiGateController.SetVisitingCharacterFromGateStatusStart x1
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNPC x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupIds x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Generated implementations: 3, 1784 bytes total.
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

    private bool TryCancelIfFixtureActionGate()
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x19 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.NPCAvatarPresenter.ForceUpdateObjective(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private UniTask<bool> TryRestorePositions(ICollection<int> unitIds, CancellationToken ct)
    {
        // Async MoveNext: 2168 bytes, 132 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.MysekaiCharacterPositionCacheData.LoadFromStorage x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryShowCharacterGoToGateAsync(CancellationToken ct)
    {
        // Async MoveNext: 3320 bytes, 208 blocks, 77 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCutScene x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.PlayAsync x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.MysekaiGateController.OnEndCutSceneAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 5, 3776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsVisitingCharacterFromGate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_IsVisitingCharacterFromGate(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}

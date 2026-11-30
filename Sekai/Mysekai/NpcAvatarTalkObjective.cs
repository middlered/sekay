// Sekai.Mysekai.NpcAvatarTalkObjective
namespace Sekai.Mysekai;

class NpcAvatarTalkObjective
{
    public NpcAvatarTalkObjective(NPCBehaviourReferences reference)
    {
        TailCall(Sekai.Mysekai.NPCObjectiveBase..ctor);
    }

    private Vector3 CalculateCenterOfActionPoints(List<FixtureAttachPoint> actionPointList, out bool success)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        goto B7;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B22;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override UniTask ExecuteAsync()
    {
        // Async MoveNext: 4936 bytes, 316 blocks, 155 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.MoveAsync x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.PassTalkDataToSubCharacters x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryCommonFixtureTweet x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryPlayPreActionAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 5016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int GetArrivedCharacterCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B10;

    B9:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B24;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w8 == 0) goto B22;
        if (w8 != 0) goto B9;
        goto B23;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B23:
        UnresolvedCall();
        goto B9;

    B24:
        goto B10;

    B25:
        goto B27;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsNeededSomeCharacterCommunicationWhileDoingWait(NPCBehaviourReferences references)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarAITalkData.HasPreAction;
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B21;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B18;

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B18:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #2
        return Result();

    B21:
        UnresolvedCall();
    }

    private UniTask LookAtActionPointCenterAsync(CancellationToken ct)
    {
        // Async MoveNext: 2144 bytes, 153 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.CalculateCenterOfActionPoints x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask MoveAsync(NPCBehaviourReferences reference, Action<AvatarMoveStatus> onEnd)
    {
        // Async MoveNext: 1960 bytes, 128 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkMotion x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_HasFixutureTimeline x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetNavMesh x1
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

    private UniTask<bool> MoveAsync(List<NPCAvatarPresenter> targetCharacters, NPCAvatarAITalkType targetTalkType, CancellationToken objectCancellationToken)
    {
        // Async MoveNext: 3056 bytes, 196 blocks, 75 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x4
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.MoveAsync x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.SetUsingFixtureActionPoint x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.WaitOtherCharacterGathering x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Object..ctor x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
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

    private UniTask OnArrive(ICollection<NPCAvatarPresenter> targetPresenters)
    {
        // Async MoveNext: 5588 bytes, 410 blocks, 162 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumerableAsyncExtensions.Select<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x4
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x2
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x5
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x2
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x2
        // Generated implementations: 5, 5856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FixtureManager.ReleaseUsingFixture);

    B4:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        return;
    }

    private UniTask OnMoveComplete()
    {
        // Async MoveNext: 1452 bytes, 105 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.GetArrivedCharacterCount x1
        // Generated implementations: 2, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PassTalkDataToSubCharacters(List<NPCAvatarPresenter> targetCharacters, NPCAvatarAITalkType targetTalkType, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xb
        if (ArmCondition.EQ) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x12
        if (ArmCondition.EQ) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x13
        if (ArmCondition.EQ) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x11
        if (ArmCondition.EQ) goto B18;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w8 == 0) goto B5;

    B18:
        // cmp w20, #6
        if (ArmCondition.EQ) goto B21;
        // cmp w20, #3
        if (ArmCondition.NE) goto B4;
        Mysekai.NPCAvatarPresenter.ForceUpdateSomeCharacterActionFixtureObjective(/* … */);
        Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData(/* … */);
        goto B4;

    B21:
        Mysekai.NPCAvatarPresenter.ForceUpdateCommunicationWhileDoingWaitObjective(/* … */);
        Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData(/* … */);
        goto B4;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask RotateCharacterToActionPointRotation(ICollection<NPCAvatarPresenter> targetPresenters, int index)
    {
        // Async MoveNext: 1872 bytes, 118 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DOLocalRotateAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 4, 2184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetUsingFixtureActionPoint()
    {
        // Generated implementations: 3, 100 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x20 == 0) goto B57;
        UnresolvedCall();
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        if (x22 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B45;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B41;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B53;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B55;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B54;
        Mysekai.FixtureController.SetActionPointUsingState(/* … */);
        goto B16;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();
        goto B56;

    B44:
        UnresolvedCall();
        goto B56;

    B45:
        UnresolvedCall();
        goto B56;

    B46:
        UnresolvedCall();
        goto B56;

    B47:
        UnresolvedCall();
        goto B56;

    B48:
        UnresolvedCall();
        goto B56;

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask TryCommonFixtureTweet(NPCBehaviourReferences reference, NPCAvatarAITalkData talkData, CancellationToken objectCancellationToken)
    {
        // Async MoveNext: 824 bytes, 49 blocks, 18 conditional branches.
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryPlayTweetAsync x1
        // Generated implementations: 2, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask TryPlayPreActionAsync(NPCBehaviourReferences reference, NPCAvatarAITalkData talkData, CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 1676 bytes, 104 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_HasPreAction x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryPlaySomeCharacterCommunicationWhileDoingWait x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryPlayTimelineAsync x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryPlayTweetAsync x1
        // Generated implementations: 2, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryPlaySomeCharacterCommunicationWhileDoingWait(NPCBehaviourReferences reference, CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 924 bytes, 55 blocks, 23 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarCommunicationWhileDoingWaitController.WaitWhileCommunicationAsync x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.IsNeededSomeCharacterCommunicationWhileDoingWait x1
        // Generated implementations: 2, 1016 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryPlayTimelineAsync(NPCBehaviourReferences reference, NPCAvatarAITalkData talkData, CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 2132 bytes, 149 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_HasFixutureTimeline x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_IsSomeNpcFixtureAction x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2288 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryPlayTweetAsync(NPCBehaviourReferences reference, int tweetId, CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 2840 bytes, 181 blocks, 67 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetTweetId x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetTweetType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x2
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective.TryRotateBeforeRotation x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x2
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x2
        // Async call: UnityEngine.Transform.get_rotation x2
        // Generated implementations: 4, 3044 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> TryRotateBeforeRotation(NPCBehaviourReferences reference, Quaternion beforeRotation, CancellationToken objectiveCancellationToken)
    {
        // Async MoveNext: 1064 bytes, 63 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DOLocalRotateAsync x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Generated implementations: 2, 1156 bytes total.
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

    private UniTask WaitOtherCharacterGathering(NPCAvatarAITalkType targetTalkType, List<NPCAvatarPresenter> targetCharacters, CancellationToken _objectCancellationToken, Action<AvatarMoveStatus> onEnd)
    {
        // Async MoveNext: 3076 bytes, 199 blocks, 83 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x4
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 3088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override bool get_CanCancel()
    {
        return Result();
    }

    public override string get_ObjectiveName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 8.
}

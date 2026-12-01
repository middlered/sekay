// Sekai.Mysekai.NPCAvatarSubCharacterFixtureActionObjective
namespace Sekai.Mysekai;

class NPCAvatarSubCharacterFixtureActionObjective
{
    public NPCAvatarSubCharacterFixtureActionObjective(NPCBehaviourReferences reference)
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
        if (x20 == 0) goto B39;
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B38:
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

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B19;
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
        // Async MoveNext: 2820 bytes, 195 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.TimeoutWithoutException x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.ResetAITalkData x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.UpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective x2
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.MoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x2
        // Async call: Sekai.Mysekai.NPCAvatarSubCharacterFixtureActionObjective.GetArrivedCharacterCount x1
        // Async call: Sekai.Mysekai.NPCAvatarSubCharacterFixtureActionObjective.LookAtActionPointCenterAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 4, 3608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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

    B42:

    B43:
        if (w8 == 0) goto B23;

    B9:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B24;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B44:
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
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        goto B42;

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

    private UniTask LookAtActionPointCenterAsync()
    {
        // Async MoveNext: 2204 bytes, 156 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarSubCharacterFixtureActionObjective.CalculateCenterOfActionPoints x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 2216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnCancel()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus);

    B3:
        UnresolvedCall();
    }

    protected override void OnDispose()
    {
        return;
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

}

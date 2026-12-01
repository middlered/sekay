// Sekai.Mysekai.NPCAvatarMoveExecutor
namespace Sekai.Mysekai;

class NPCAvatarMoveExecutor
{
    static NPCAvatarMoveExecutor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.NPCMoveRestDistance;
        return Result();
    }

    private static AvatarMoveStatus CheckAndUpdateStatus(NPCBehaviourReferences reference, CancellationToken ct, ref float lastPositionUpdateTime, ref Vector3 lastPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.NPCAvatarMoveExecutor.IsStacked);
    }

    private static bool IfMoveTargetFixtureActionPosition(NPCBehaviourReferences reference)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        _ = Mysekai.NPCBehaviourReferences.Position;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B14;
        if (x20 == 0) goto B15;
        _ = UnityEngine.AI.NavMeshPath.corners;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.NPCBehaviourReferences.Position;
        Mysekai.MoveUtility.CanNavmeshMoveTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B13:
        UnityEngine.AI.NavMeshPath.ClearCorners(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool IfMoveTargetPosition(Vector3 currentPosition, Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (w0 == 0) goto B18;
        if (x19 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshPath.corners;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.MI) goto B9;

    B8:
        UnityEngine.AI.NavMeshPath.ClearCorners(/* … */);
        goto B18;

    B9:

    B18:
        return Result();

    B11:
        UnresolvedCall();
    }

    private static bool IsCompleted(NPCBehaviourReferences reference, float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.destination;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B15;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.destination;
        goto B31;

    B15:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;

    B31:
        _ = Mysekai.NPCBehaviourReferences.Position;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // fcmp s0, s8
        return Result();

    B26:
        UnresolvedCall();
    }

    private static bool IsPositionStacked(NPCBehaviourReferences references, ref float lastPositionUpdateTime, ref Vector3 lastPosition)
    {
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B3;
        if (x21 == 0) goto B22;
        _ = Mysekai.NPCBehaviourReferences.Position;
        _ = UnityEngine.Time.time;
        goto B24;

    B3:
        if (x21 == 0) goto B22;

    B24:
        _ = Mysekai.NPCBehaviourReferences.Position;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B9;

    B6:
        _ = UnityEngine.Time.time;
        if (x8 != 0) goto B10;
        goto B22;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        if (x8 == 0) goto B22;

    B10:
        // cmp w8, #7
        if (ArmCondition.EQ) goto B13;
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B13:
        _ = Mysekai.NPCBehaviourReferences.Position;
        _ = UnityEngine.Time.time;

    B14:

    B28:
        return Result();

    B16:
        // fcmp s1, s2
        if (ArmCondition.GT) goto B29;
        // fcmp s1, s3
        if (ArmCondition.GT) goto B13;
        goto B28;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        goto B14;

    B22:
        UnresolvedCall();
    }

    private static AvatarMoveStatus IsStacked(NPCBehaviourReferences reference, CancellationToken ct, ref float lastPositionUpdateTime, ref Vector3 lastPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Threading.CancellationToken.ThrowIfCancellationRequested(/* … */);
        if (x21 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Threading.CancellationToken.ThrowIfCancellationRequested(/* … */);
        if (x21 == 0) goto B12;

    B6:
        if (x8 == 0) goto B12;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.NPCAvatarMoveExecutor.IsPositionStacked(/* … */);
        // cmp w0, #0
        return Result();

    B12:
        UnresolvedCall();
    }

    private static bool IsWithinBounds(FixtureController targetFixture, Vector3 targetPosition, NPCBehaviourReferences references, int margin = 1)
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
        if (x19 == 0) goto B67;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B67;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B67;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B67;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B67;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x20 == 0) goto B67;
        if (x0 == 0) goto B67;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        if (x21 == 0) goto B67;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B67;
        if (x9 == 0) goto B91;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B93;
        if (ArmCondition.NE) goto B89;

    B91:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B94;
        goto B67;

    B93:
        CallIndirect(x9);
        if (x0 == 0) goto B67;

    B94:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();

    B96:
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnityEngine.Debug.DrawRay(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        UnityEngine.Debug.DrawRay(/* … */);
        // fcmp s10, s9
        if (ArmCondition.LS) goto B33;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B67;
        if (x9 == 0) goto B101;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B15;

    B101:
        UnresolvedCall();
        goto B102;

    B33:
        goto B66;

    B34:

    B102:
        CallIndirect(x9);

    B36:
        if (x19 == 0) goto B68;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x20 == 0) goto B69;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if (x0 == 0) goto B71;
        if (x0 == 0) goto B70;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B36;
        if (x21 != 0) goto B58;
        goto B65;

    B57:
        if (x21 == 0) goto B65;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B65:
        if (x20 != 0) goto B74;

    B66:
        return Result();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B73;

    B69:
        UnresolvedCall();
        goto B73;

    B70:
        UnresolvedCall();
        goto B73;

    B71:
        UnresolvedCall();
        goto B73;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B58;
        goto B65;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask<AvatarMoveStatus> MoveAsync(float goalDistance, NPCBehaviourReferences reference, CancellationToken ct, Vector3 lookAtTarget)
    {
        // Async MoveNext: 5032 bytes, 415 blocks, 145 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x4
        // Async call: Sekai.Mysekai.NPCAvatarAutoMoveState.UpdatePosition x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.TryAddUnmovableFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.IfMoveTargetFixtureActionPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.IfMoveTargetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.<>c__DisplayClass4_0..ctor x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.ChangeStatus x1
        // Async call: Sekai.Mysekai.NPCAvatarStateMachine.get_CurrentState x3
        // Async call: Sekai.Mysekai.NPCBehaviourReferences.get_Position x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x5
        // Async call: UnityEngine.Transform.get_position x3
        // Async call: UnityEngine.Transform.get_rotation x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 4, 6232 bytes total.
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

    public static UniTask<AvatarMoveStatus> NoUseNavmeshMoveAsync(NPCAvatarPresenter npc, Vector3 targetPosition, Quaternion targetRotation, float speed, CancellationToken ct)
    {
        // Async MoveNext: 1632 bytes, 88 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Mysekai.MoveUtility.NoUseNavmeshMoveLerpAsync x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DOLocalRotateAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetIdleMotionName x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNonNavMesh x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Generated implementations: 2, 1724 bytes total.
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
        return Result();
    }

}

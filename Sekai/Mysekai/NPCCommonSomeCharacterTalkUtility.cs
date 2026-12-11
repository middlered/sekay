// Sekai.Mysekai.NPCCommonSomeCharacterTalkUtility
namespace Sekai.Mysekai;

class NPCCommonSomeCharacterTalkUtility
{
    public static bool CanVerifyReachability(NPCAvatarPresenter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B11;
        TailCall(UnityEngine.AI.NavMeshAgent.get_isOnNavMesh);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static bool IsAllMembersWithinImmediateDistance(IReadOnlyList<NPCAvatarPresenter> characters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B43;
        if (x9 == 0) goto B7;

    B4:

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B10;
        goto B42;

    B9:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B42;

    B10:
        goto B12;

    B11:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B42;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.LT) goto B19;
        goto B40;

    B18:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.GE) goto B40;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B26;
        goto B43;

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B43;

    B26:
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B33;
        goto B43;

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B43;

    B33:
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w8 == 0) goto B38;

    B35:
        if (w8 != 0) goto B11;
        goto B39;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B39:
        UnresolvedCall();
        goto B11;

    B40:
        if (x9 != 0) goto B4;
        goto B7;

    B42:
        // cmp w20, w22
        return Result();

    B43:
        UnresolvedCall();
    }

    private static bool IsAllReachable(IReadOnlyList<NPCAvatarPresenter> characters, List<Vector3> standPositions, HashSet<int> reachabilityDeferredUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B30;
        goto B5;

    B4:

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B12;
        goto B29;

    B11:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B29;

    B12:
        if (x19 == 0) goto B21;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B20;
        goto B30;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B20:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B28;
        goto B30;

    B27:
        CallIndirect(x8);
        if (x20 == 0) goto B30;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsReachable(/* … */);
        if (w0 != 0) goto B4;

    B29:
        // cmp w22, w23
        return Result();

    B30:
        UnresolvedCall();
    }

    private static bool IsGatherPositionsConnectedDirectly(Vector3 positionA, Vector3 positionB)
    {
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        return Result();
    }

    public static bool IsReachable(NPCAvatarPresenter character, Vector3 destination)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.NPCCommonSomeCharacterTalkUtility.CanVerifyReachability(/* … */);
        if (w0 == 0) goto B10;
        if (x19 == 0) goto B11;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (x8 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshPath.status;
        // cmp w0, #0

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private static void StartGatheringMove(NPCAvatarPresenter member, NPCAvatarAITalkData memberTalkData, NPCAvatarAITalkData mainPlanTalkData)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        if (x22 == 0) goto B14;
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<Mysekai.MoveToPositionUpperState>(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterruptWithUpperState);

    B14:
        UnresolvedCall();
    }

    private static bool TryDecideCirclePositions(IReadOnlyList<NPCAvatarPresenter> characters, Vector3 center, out List<Vector3> standPositions)
    {
        // Generated implementations: 1, 68 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B40;
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B22;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B40;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B19:
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        if (x27 == 0) goto B40;
        // cmp x24, x8
        if (ArmCondition.HS) goto B41;
        // cmp x24, x26
        if (ArmCondition.NE) goto B12;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B26;
        if (x21 == 0) goto B40;

    B25:
        UnresolvedCall();
        // cmp w20, w24
        if (ArmCondition.NE) goto B25;

    B26:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B40;
        // cmp w8, w9
        if (ArmCondition.HS) goto B41;
        // cmp w20, #1
        if (ArmCondition.LT) goto B37;

    B31:
        UnresolvedCall();
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B40;
        // cmp w8, w9
        if (ArmCondition.HS) goto B41;
        // cmp w23, w20
        // cmp w20, w23
        if (ArmCondition.NE) goto B31;
        goto B38;

    B37:

    B38:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        return Result();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private static bool TryDecideGatherCenter(IReadOnlyList<NPCAvatarPresenter> characters, out Vector3 center)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (x20 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B30;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B56;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x21 != 0) goto B14;

    B30:
        UnresolvedCall();
        goto B58;

    B31:
        if (x22 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x21 != 0) goto B59;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B48;
        _ = UnityEngine.AI.NavMeshHit.position;
        goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryDecideRandomWalkableCenter(/* … */);

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B32;
        goto B39;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryDecideGatherPositions(IReadOnlyList<NPCAvatarPresenter> characters, out List<Vector3> standPositions, HashSet<int> reachabilityDeferredUnitIds)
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
        if (x21 == 0) goto B67;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B10;
        goto B67;

    B9:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B67;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #5
        if (ArmCondition.LE) goto B17;
        goto B67;

    B16:
        CallIndirect(x8);
        // cmp w0, #5
        if (ArmCondition.GT) goto B67;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);

    B24:
        if (x22 == 0) goto B68;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x22 == 0) goto B69;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if (x0 != 0) goto B24;
        if (x23 != 0) goto B43;
        goto B50;

    B42:
        if (x23 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x22 != 0) goto B71;
        // cmp w8, #8
        if (ArmCondition.NE) goto B67;
        goto B54;

    B53:
        // cmp w22, #5
        if (ArmCondition.EQ) goto B67;

    B54:
        if (w22 == 0) goto B60;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryDecideGatherCenter(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        goto B64;

    B62:

    B63:
        CallIndirect(x8);
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryDecideRandomWalkableCenter(/* … */);
        if (w0 == 0) goto B53;

    B64:
        Mysekai.NPCCommonSomeCharacterTalkUtility.TryDecideCirclePositions(/* … */);
        if (w0 == 0) goto B53;
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsAllReachable(/* … */);
        if (w0 == 0) goto B53;
        UnresolvedCall();
        return Result();

    B67:
        return Result();

    B68:
        UnresolvedCall();
        goto B70;

    B69:
        UnresolvedCall();

    B70:

    B71:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B43;
        goto B50;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool TryDecideRandomWalkableCenter(NPCAvatarPresenter character, out Vector3 center)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x20 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        if (x21 == 0) goto B18;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;

    B10:
        return Result();

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B10;

    B12:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B16;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B17;
        _ = UnityEngine.AI.NavMeshHit.position;
        return Result();

    B16:
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static bool TryRecruitMember(NPCAvatarPresenter member, NPCAvatarAITalkData memberTalkData, NPCAvatarAITalkData mainPlanTalkData)
    {
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B17;
        // cmp w9, #4
        if (ArmCondition.NE) goto B17;
        return Result();

    B17:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (w0 != 0) goto B18;

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B18:
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp x8, x21
        if (ArmCondition.EQ) goto B12;

    B11:
        return Result();

    B12:
        if (x0 == 0) goto B15;
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if (w0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp x8, x2
        if (ArmCondition.NE) goto B26;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B15;
        UnresolvedCall();

    B26:
        Mysekai.NPCCommonSomeCharacterTalkUtility.StartGatheringMove(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool TrySampleNavMesh(Vector3 position, float radius, out Vector3 result)
    {
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B2;
        _ = UnityEngine.AI.NavMeshHit.position;
        return Result();

    B2:
        return Result();
    }

    public static bool TryStartGatheringFromReservation(NPCAvatarPresenter member, NPCTalkReservation reservation, out string failReason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        Mysekai.NPCCommonSomeCharacterTalkUtility.IsReachable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        Mysekai.NPCCommonSomeCharacterTalkUtility.StartGatheringMove(/* … */);
        return Result();

    B8:

    B9:
        UnresolvedCall();
        return Result();

    B10:
        goto B9;
    }

}

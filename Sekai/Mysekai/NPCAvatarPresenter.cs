// Sekai.Mysekai.NPCAvatarPresenter
namespace Sekai.Mysekai;

class NPCAvatarPresenter
{
    static NPCAvatarPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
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

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public NPCAvatarPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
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

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void ApplyInlineCommonTalkTweetExpression()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B13;
        // cmp w8, #0x13
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.NPCTweetUtility.ApplyCommonSomeCharacterTweetExpression(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void ApplyReceivedAITalkData(NPCAvatarAITalkData talkData, int tweetId)
    {
        if (x1 == 0) goto B25;
        if (x8 == 0) goto B14;
        if (x22 == 0) goto B14;
        if (w2 != 0) goto B1;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x23 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B26;
        goto B1;

    B25:
        return;

    B26:

    B1:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B28;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);

    B28:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.RefreshInlineTweetIfTweetIdArrivedLate);

    B14:
        UnresolvedCall();
    }

    private bool ApproachesActionPointForTalk(NPCAvatarAITalkData talkData)
    {
        if (x1 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

    private bool CanAgentReach(Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B11:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B14:
        if (x20 == 0) goto B22;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B7;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B7;
        if (x1 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();

    B19:
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B22;
        _ = UnityEngine.AI.NavMeshPath.status;
        // cmp w0, #0
        return Result();

    B22:
        UnresolvedCall();
    }

    private bool CanExecuteSomeCharacterCommunicationMain()
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B31;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B29:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B31:
        if ((w9 & (1UL << 0)) == 0) goto B29;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w20, #7
        if (ArmCondition.NE) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (x8 != 0) goto B1;
        goto B51;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        // cmp w20, #8
        if (x8 == 0) goto B51;

    B1:
        if (x8 == 0) goto B51;
        // cmp w12, w11
        if (ArmCondition.LO) goto B50;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B67;

    B50:
        // cmp w11, w10
        if (ArmCondition.HS) goto B65;

    B51:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationMainStateType(/* … */);
        if (x8 == 0) goto B13;

    B52:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B56;
        // cmp w8, #0xf
        if (ArmCondition.HI) goto B58;
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (x8 != 0) goto B59;
        goto B13;

    B56:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (x8 != 0) goto B59;
        goto B13;

    B58:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (x8 == 0) goto B13;

    B59:
        _ = UnityEngine.Time.time;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B6;
        goto B62;

    B6:
        if (x8 == 0) goto B13;
        _ = ClientConfig.Mysekai.CharacterCommunicationRefreshTime;
        _ = UnityEngine.Time.time;
        // fcmp s1, s0

    B62:
        // cmp w9, #0
        // fcmp s9, s0
        if ((w19 & (1UL << 0)) != 0) goto B64;
        _ = UnityEngine.Time.frameCount;

    B64:
        return Result();

    B65:
        // cmp x8, x9
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationMainStateType(/* … */);
        if (x8 != 0) goto B52;
        goto B13;

    B67:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationMainStateType(/* … */);
        if (x8 != 0) goto B52;

    B13:
        UnresolvedCall();
    }

    public bool CanExecuteSomeCharacterCommunicationSub()
    {
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B4;

    B28:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationSubStateType(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B9;
        // cmp w8, #0xf
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B19;

    B9:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.NE) goto B19;

    B18:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B34;

    B19:
        return Result();

    B4:
        return Result();

    B34:
        Mysekai.NPCAvatarPresenter.IsChangingSite(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    private bool CanReachActionPoint(FixtureAttachPoint actionPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshHit.position;
        goto B12;

    B11:

    B12:
        Mysekai.NPCAvatarPresenter.CanAgentReach(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool CanReachAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData)
    {
        if (x2 == 0) goto B2;
        // cmp x8, #0
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint);

    B2:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint);
    }

    public bool CanReachAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData, bool approachesActionPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w22 == 0) goto B15;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B15;

    B11:
        Mysekai.NPCAvatarPresenter.FindAssignedActionPoint(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachActionPoint);

    B13:
        return Result();

    B14:
        CallIndirect(x9);
        if (w0 != 0) goto B11;

    B15:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachNearFixture);

    B16:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B24;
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
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachActionPoint);

    B24:
        UnresolvedCall();
    }

    public bool CanReachFixtureActionPoint(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B32;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B32;

    B10:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B28;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w21, w0
        if (ArmCondition.LT) goto B19;
        goto B30;

    B18:
        CallIndirect(x9);
        // cmp w21, w0
        if (ArmCondition.GE) goto B30;

    B19:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x9);
        Mysekai.NPCAvatarPresenter.CanReachActionPoint(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 != 0) goto B12;

    B28:
        UnresolvedCall();

    B29:

    B30:
        return Result();

    B31:
        CallIndirect(x9);
        if (w0 != 0) goto B10;

    B32:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CanReachNearFixture);

    B33:
        return Result();
    }

    public bool CanReachNearFixture(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B30;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.FixtureController.LocatedSiteType;
        if (x21 == 0) goto B41;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B31;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B31;

    B12:
        _ = Mysekai.FixtureController.GlobalPosition;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B31;
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B21:
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B29;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        goto B32;

    B25:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B28:
        if (w8 == 0) goto B23;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B30:

    B31:
        return Result();

    B32:
        if (x22 == 0) goto B41;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B31;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B31;
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B41;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B41;
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.GetHorizontalDistanceToFixtureFootprint(/* … */);
        // fcmp s0, s1
        goto B31;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public void CancelFixtureTimeline()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel);
    }

    public void CaptureFixtureActionEndFacing()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask ChangeAnimation(string animName, bool hasExitTime, float animationBlendTime = 0.5, float animationSpeed = 1, bool playEndAnimation = true)
    {
        // Async MoveNext: 1312 bytes, 87 blocks, 39 conditional branches.
        // Async call: Sekai.Mysekai.NPCActionModel.DecrementAnimationChanging x1
        // Async call: Sekai.Mysekai.NPCActionModel.IncrementAnimationChanging x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_ActionModel x2
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeAnimationAsync x1
        // Generated implementations: 2, 1324 bytes total.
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

    public UniTask ChangeAnimationWithSuffixAsync(string animName, bool hasExitTime, NPCAvatarMotioSuffixType type, float animationBlendTime = 0.5, float animationSpeed = 1, bool playEndAnimation = true)
    {
        // Async MoveNext: 996 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeAnimationWithSuffixAsync x1
        // Generated implementations: 2, 1008 bytes total.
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

    public UniTask ChangeBrightnessAsync(float startBrightness, float endBrightness, float duration, CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1112 bytes total.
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

    public void ChangeEyePattern(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeEyePattern);

    B8:
        UnresolvedCall();
    }

    public void ChangeLipSyncPattern(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeLipSyncPattern);

    B8:
        UnresolvedCall();
    }

    public void ChangeMouthState(bool state, CriAtomExOutputAnalyzer analyzer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLipSyncEnabled);

    B8:
        UnresolvedCall();
    }

    public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void ChangeState(NPCActionStateType stateType)
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        return;

    B13:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w9, w11
        if (ArmCondition.LO) goto B19;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B28;

    B19:
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp w20, #0xf
        if (ArmCondition.EQ) goto B23;
        // cmp x8, x10
        if (ArmCondition.NE) goto B23;

    B22:
        Mysekai.NPCHFSMController.ForceStopToInactive(/* … */);

    B23:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        goto B27;

    B26:

    B27:
        Mysekai.NPCAvatarPresenter.HFSMInlineStateExit(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateCurrentStateType(/* … */);
        Mysekai.NPCAvatarPresenter.HFSMInlineStateEnter(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B28:
        // cmp w20, #0xe
        if (ArmCondition.NE) goto B22;
        goto B23;

    B6:
        UnresolvedCall();
    }

    public void ChangeState(NPCActionStateType stateType, CancellationToken objectiveCt)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B4:
        UnresolvedCall();
    }

    public void ChangeStateTypeOnly(NPCActionStateType stateType)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        Mysekai.NPCAvatarPresenter.UpdateCurrentStateType(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B4:
        UnresolvedCall();
    }

    public void ClearFixtureActionEndFacing()
    {
        return;
    }

    public void ClearReceivedAITalkData()
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B9;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B10;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);

    B6:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ClearAITalkData);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ClearUnmovableFixtureList()
    {
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private List<GridPosition> CollectNearbyWalkableGrids(List<GridPosition> gridData)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.NPCAvatarPresenter.GetCurrentSiteGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B72;
        if (x22 == 0) goto B42;
        goto B6;

    B5:
        if (ArmCondition.EQ) goto B71;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        goto B5;

    B42:

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (ArmCondition.NE) goto B43;

    B71:
        return Result();

    B72:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        CallConstructor<Mysekai.GridPosition>(/* … */);

    B75:
        UnresolvedCall();
    }

    private MasterMysekaiCharacterTalkMotion CreateDummyTalkMotion(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiCharacterTalkMotion>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private NPCLowerStateBase CreateFixtureLowerState(NPCUpperStateResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.NPCActionModel.ConsumePendingTalkData(/* … */);
        if (x0 == 0) goto B8;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        // cmp x0, x21
        if (ArmCondition.EQ) goto B14;

    B8:
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.NPCAvatarPresenter.LotteryFixtureTalkIdWithPriority(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CreateFixtureLowerStateFromTalkData);

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.IdleLowerState>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.GeneralTalkLowerState>(/* … */);
        return Result();

    B14:
        if (x2 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CreateFixtureLowerStateFromTalkData);

    B16:
        UnresolvedCall();
    }

    private NPCLowerStateBase CreateFixtureLowerStateFromTalkData(NPCUpperStateResult result, MasterMysekaiCharacterTalk masterTalk, NPCAvatarAITalkData talkData)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B57;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B22;
        if (w8 == 0) goto B20;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B22;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B57;
        // cmp w8, #2
        if (ArmCondition.LT) goto B22;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B13;
        // cmp w9, #0
        if (ArmCondition.GT) goto B30;

    B13:
        if (x8 == 0) goto B26;
        if (x24 == 0) goto B57;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B25;

    B20:
        _ = ApiData.MasterMysekaiCharacterTalkPreAction.IsWaitWithCommunication;
        if (w0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<Mysekai.CommunicationWhileDoingWaitLowerState>(/* … */);
        goto B23;

    B22:
        UnresolvedCall();
        CallConstructor<Mysekai.SingleFixtureActionLowerState>(/* … */);

    B23:
        return Result();

    B24:

    B25:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B30;

    B26:
        if (x21 == 0) goto B31;
        if (x19 == 0) goto B57;
        Mysekai.NPCAvatarPresenter.ValidateSubCharacters(/* … */);
        if (x0 == 0) goto B57;
        // cmp w8, #0
        if (ArmCondition.LE) goto B53;

    B30:
        UnresolvedCall();
        CallConstructor<Mysekai.MultiFixtureActionLowerState>(/* … */);
        goto B23;

    B31:
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B35;

    B34:
        // cmp x25, x8
        if (ArmCondition.GE) goto B53;

    B35:
        if (x8 == 0) goto B57;
        // cmp w24, w8
        if (ArmCondition.EQ) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x9 == 0) goto B57;
        if (x9 == 0) goto B57;
        // cmp w8, w9
        if (ArmCondition.NE) goto B34;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        // cmp w9, w11
        if (ArmCondition.LO) goto B48;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B34;

    B48:
        // cmp w9, w11
        if (ArmCondition.LO) goto B50;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B34;

    B50:
        // cmp w9, w11
        if (ArmCondition.LO) goto B30;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B34;
        goto B30;

    B53:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.NPCActionModel.DissolvePendingRecruitedSubCharacters(/* … */);

    B56:
        UnresolvedCall();
        CallConstructor<Mysekai.GeneralTalkLowerState>(/* … */);
        goto B23;

    B57:
        UnresolvedCall();
    }

    private NPCLowerStateBase CreateLowerState(NPCUpperStateResult result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;

    B6:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B33;
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.NPCAvatarAIModel.ForceSetAITalkData(/* … */);

    B17:
        if (x19 == 0) goto B33;
        // cmp w8, #3
        if (ArmCondition.GT) goto B23;
        // cmp w8, #1
        if (ArmCondition.GT) goto B27;
        if (w8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CreateFixtureLowerState);

    B23:
        // cmp w9, #2
        if (ArmCondition.LO) goto B29;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #5
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSiteLowerState>(/* … */);
        return Result();

    B27:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #3
        if (ArmCondition.NE) goto B32;

    B29:
        UnresolvedCall();
        CallConstructor<Mysekai.GeneralTalkLowerState>(/* … */);
        return Result();

    B30:
        UnresolvedCall();
        CallConstructor<Mysekai.GreetingLowerState>(/* … */);
        return Result();

    B31:
        UnresolvedCall();
        CallConstructor<Mysekai.RestLowerState>(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        CallConstructor<Mysekai.IdleLowerState>(/* … */);
        return Result();

    B33:
        UnresolvedCall();
    }

    private NPCUpperStateBase CreateUpperState(NPCUpperStateType type)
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
        // cmp w20, #2
        if (ArmCondition.LE) goto B7;
        // cmp w20, #4
        if (ArmCondition.GT) goto B18;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w20, #4
        if (ArmCondition.NE) goto B26;
        goto B39;

    B7:
        if (w20 == 0) goto B26;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #2
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (x20 == 0) goto B29;
        if (w9 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        goto B36;

    B18:
        // cmp w20, #5
        if (ArmCondition.EQ) goto B26;
        // cmp w20, #6
        if (ArmCondition.NE) goto B26;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        goto B28;

    B21:
        Mysekai.NPCAvatarPresenter.SelectTargetNPC(/* … */);
        if (x0 == 0) goto B38;

    B36:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        UnresolvedCall();
        goto B28;

    B23:
        Mysekai.NPCAvatarPresenter.SelectTargetFixture(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.FixtureController.TryReserve(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        Mysekai.NPCAvatarPresenter.GetFixtureActionPointPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        UnresolvedCall();
        goto B28;

    B26:

    B38:

    B39:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);

    B28:
        return Result();

    B29:
        if (w9 != 0) goto B14;
        goto B13;

    B31:
        UnresolvedCall();
    }

    public UniTask DOLocalRotateAsync(Vector3 endValue, CancellationToken ct, RotateMode mode = (RotateMode)0, float time = 0)
    {
        // Async MoveNext: 1888 bytes, 120 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetRotation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SyncRotateDurationToMotion x1
        // Async call: Sekai.Mysekai.NPCAvatarView.DOLocalRotateAsync x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 1900 bytes total.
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

    private void DestroyGuestCentralTweetTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B5;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        Mysekai.NPCHFSMController.Stop(/* … */);

    B24:
        UnresolvedCall();
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w2, #1
        if (ArmCondition.LT) goto B29;
        System.Array.Clear(/* … */);
        goto B29;

    B28:

    B29:
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B35;
        // cmp w2, #1
        if (ArmCondition.LT) goto B33;
        System.Array.Clear(/* … */);

    B33:
        if (w9 == 0) goto B36;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B35:
        if (w9 != 0) goto B34;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.Dispose(/* … */);
        UnresolvedCall();

    B20:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);
        TailCall(Sekai.Utility.AvatarUtility.DisposeNPCAvatarAssetBundle);

    B18:
        UnresolvedCall();
    }

    private static List<Vector3> DividePath(List<Vector3> positions, int divisions)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B33;
        // cmp w8, #1
        if (x22 == 0) goto B12;
        if (ArmCondition.LT) goto B15;
        goto B35;

    B34:
        if (w8 == 0) goto B11;

    B6:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GE) goto B16;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        if (ArmCondition.GE) goto B37;
        // cmp w20, #1
        if (ArmCondition.LE) goto B28;
        goto B33;

    B15:

    B16:
        // cmp w20, #1
        if (ArmCondition.LE) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B19:

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s11
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B20;
        goto B25;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B33;
        // fcmp s2, s9
        // fcmp s2, #0.0
        UnresolvedCall();

    B25:
        // cmp w24, w20
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #1
        if (ArmCondition.GE) goto B19;
        goto B25;

    B28:
        return Result();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public UniTask DoLookAtAsync(Vector3 towards, float duration, CancellationToken token, Ease ease = (Ease)12, Nullable<Vector3> up)
    {
        // Async MoveNext: 2188 bytes, 149 blocks, 61 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.NPCActionModel.DecrementRotating x1
        // Async call: Sekai.Mysekai.NPCActionModel.IncrementRotating x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SyncRotateDurationToMotion x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryGetRotateMotionToTarget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_ActionModel x2
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAtAsync x1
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

    public UniTask DoLookAtAsync(Vector3 towards, float duration, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        // Async MoveNext: 2196 bytes, 147 blocks, 60 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.NPCActionModel.DecrementRotating x1
        // Async call: Sekai.Mysekai.NPCActionModel.IncrementRotating x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SyncRotateDurationToMotion x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryGetRotateMotionToTarget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_ActionModel x2
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DoLookAtNoMotionAsync(Vector3 towards, float duration, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        // Async MoveNext: 1124 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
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

    public void EndSomeCharacterCommunication()
    {
        if (x8 == 0) goto B5;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B5:
        TailCall(Unresolved);
    }

    private void EndSomeCharacterCommunicationOnLeave(bool keepsTweetExpression)
    {
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w20 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B9:
        UnresolvedCall();
    }

    private void EndSomeCharacterCommunicationOnLeaveCore(bool keepsTweetExpression)
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B4;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w20 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B8:
        UnresolvedCall();
    }

    public void EnterEntryStandby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.EntryStandbyLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B4:
        return;
    }

    private void ExecuteGreeting()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateGreetingObjective(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Stop);

    B14:
        return;

    B5:
        UnresolvedCall();
    }

    public bool ExecuteRandomFixtureAction()
    {
        // Generated implementations: 1, 768 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiTalkUtility.GetUnReadFixtureActionTalkId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions(/* … */);
        if (x0 == 0) goto B61;
        // cmp w8, #1
        if (x19 == 0) goto B23;
        if (ArmCondition.LT) goto B35;
        goto B13;

    B64:
        // cmp x28, x8
        if (ArmCondition.GE) goto B35;

    B13:
        if (w8 == 0) goto B76;
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|380_0(/* … */);
        if (w0 == 0) goto B64;
        goto B17;

    B76:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|380_0(/* … */);
        if (w0 == 0) goto B64;

    B17:
        if (x23 == 0) goto B61;
        // cmp w8, w9
        if (ArmCondition.NE) goto B64;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        goto B64;

    B23:
        if (ArmCondition.LT) goto B35;
        goto B27;

    B25:
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B61;

    B26:
        // cmp x20, x8
        if (ArmCondition.GE) goto B35;

    B27:
        if (w8 == 0) goto B78;
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|380_0(/* … */);
        if (w0 == 0) goto B26;
        goto B31;

    B78:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|380_0(/* … */);
        if (w0 == 0) goto B26;

    B31:
        if (x23 == 0) goto B61;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();
        goto B25;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B61;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x20, #0
        // ccmp x19, #0, #4, ne
        if (ArmCondition.NE) goto B66;
        if (x20 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B61;
        if (x19 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        Mysekai.NPCAvatarPresenter.ForceExecuteReadTalkFixtureTalk(/* … */);
        goto B59;

    B66:
        _ = UnityEngine.Random.value;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B69;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B61;
        if (x19 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        Mysekai.NPCAvatarPresenter.ForceExecuteReadTalkFixtureTalk(/* … */);
        if (w0 == 0) goto B59;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        Mysekai.NPCAvatarPresenter.TrySetTalkDataSubCharacter(/* … */);
        goto B58;

    B69:
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        Mysekai.NPCAvatarPresenter.ForceExecuteNoneTalkFixtureActionObjective(/* … */);
        goto B58;

    B54:
        if (x19 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        Mysekai.NPCAvatarPresenter.ForceExecuteNoneTalkFixtureActionObjective(/* … */);
        goto B59;

    B58:

    B59:
        return Result();

    B61:
        UnresolvedCall();
    }

    private FixtureAttachPoint FindAssignedActionPoint(FixtureController fixture, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        if (x21 == 0) goto B22;
        if (x19 == 0) goto B23;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w24
        if (ArmCondition.EQ) goto B11;
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;
        goto B22;

    B11:
        if ((x24 & (1UL << 63)) != 0) goto B22;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.LE) goto B22;

    B18:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B23;
        UnresolvedCall();

    B20:
        return Result();

    B21:
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.GT) goto B18;

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private static FixtureController FindFixtureAtSamePosition(List<FixtureController> fixtureList, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B16;
        _ = Mysekai.FixtureController.GlobalPosition;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        goto B14;

    B13:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ForceCancelFixtureAction()
    {
        // Async MoveNext: 1424 bytes, 83 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x3
        // Async call: Sekai.Mysekai.NPCHFSMController.ForceStopToInactive x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 4, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ForceCancelSomeCharacterCommunication()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B4:
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceStopToInactive);

    B8:
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B10:
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B7:
        return;

    B14:
        UnresolvedCall();
    }

    public void ForceChangePhotoMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        // cmp w9, #0xf
        // ccmp w9, #0, #4, ls
        if (ArmCondition.EQ) goto B27;

    B26:
        return;

    B27:
        if (x9 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B33;

    B32:

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B26;

    B40:
        Mysekai.NPCAvatarPresenter.IsChangingSite(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        Mysekai.NPCAvatarPresenter.StartPhotoMode(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ForceExecuteNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarAIModel.ForceUpdateNoneTalkFixtureActionObjective(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ForceSetFixtureActionPointNearPosition);

    B36:
        return;

    B9:
        UnresolvedCall();
    }

    private bool ForceExecuteReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarAIModel.ForceUpdateReadTalkFixtureTalk(/* … */);
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        Mysekai.NPCAvatarPresenter.TrySetTalkDataSubCharacter(/* … */);
        Mysekai.NPCAvatarPresenter.ForceSetFixtureActionPointNearPosition(/* … */);

    B41:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceSetAITalkData);

    B3:
        UnresolvedCall();
    }

    private bool ForceSetFixtureActionPointNearPosition()
    {
        // Generated implementations: 4, 164 bytes total.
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

    B2:
        if (x8 == 0) goto B140;
        if (x9 == 0) goto B140;
        if (x9 == 0) goto B126;
        if (x0 == 0) goto B110;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B140;
        if (w8 == 0) goto B189;
        if (x1 != 0) goto B191;
        goto B11;

    B189:
        UnresolvedCall();
        if (x1 != 0) goto B191;

    B11:
        if (w9 != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B191:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B193;
        if (x1 != 0) goto B196;
        goto B194;

    B193:
        UnresolvedCall();
        if (x1 != 0) goto B196;

    B194:
        if (w9 != 0) goto B195;
        UnresolvedCall();

    B195:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B196:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B140;
        if (x20 == 0) goto B140;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x21 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass379_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B199;

    B153:
        if ((w9 & (1UL << 0)) != 0) goto B199;

    B34:
        UnresolvedCall();

    B199:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B75;
        UnresolvedCall();
        if (x20 == 0) goto B76;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B70;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B77;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B81;
        if (x9 == 0) goto B156;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B156:
        UnresolvedCall();
        goto B157;

    B57:

    B157:
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B78;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x21 == 0) goto B82;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        goto B29;

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B126;

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B205;

    B72:
        UnresolvedCall();
        goto B83;

    B73:
        UnresolvedCall();
        goto B83;

    B74:
        UnresolvedCall();
        goto B83;

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:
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

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B141;
        if (x8 == 0) goto B140;

    B110:
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B126;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B140;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B140;
        if (x9 == 0) goto B160;

    B122:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B161;
        if (ArmCondition.NE) goto B122;

    B160:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B129;
        goto B140;

    B126:

    B205:
        return Result();

    B161:
        CallIndirect(x9);
        if (x0 == 0) goto B140;

    B129:
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B140;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B205;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        goto B205;

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceSetPosition(Vector3 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B3;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarView.ForceSetPosition(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B13:
        if (w8 == 0) goto B20;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B3;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B18:
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B14;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B21:
        if (x20 == 0) goto B8;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B3;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B3;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(UnityEngine.AI.NavMeshAgent.set_velocity);

    B3:
        return;

    B8:
        UnresolvedCall();
    }

    public void ForceSetTweetData(int tweetId)
    {
        if (w1 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateAfterEditReactionObjective()
    {
        if (x8 == 0) goto B3;
        if (x21 == 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.AfterEditReactionLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B10:
        return;

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateBirthdayWaitTalk()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveBirthdayParty);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData aiModelAITalkData)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateCommunicationWhileDoingWaitObjective);

    B11:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateCutSceneObjective()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateCutSceneObjective);

    B10:
        UnresolvedCall();
    }

    public void ForceUpdateFreeWalkTutorialObjective(int defaultTalkId)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateTutorialRandomWalkObjective);

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateHighPriorityFixtureReactionObjective(MasterMysekaiCharacterTalk talk, FixtureController targetFixture)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateHighPriorityFixtureReactionObjective);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateObjective()
    {
        return;
    }

    public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateObjectiveByImmediatelyFixtureTimeline);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateRandomWalkBackObjective()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateRandomWalkBackTalkData);

    B11:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateSomeCharacterActionFixtureObjective);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateWaitingTutorialObjective);

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateWaitingTutorialObjective);

    B5:
        UnresolvedCall();
    }

    private List<Vector3> GeneratePath(Vector3 target)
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
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B12;
        if (x21 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B10:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;
        goto B53;

    B12:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (x8 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x20 == 0) goto B23;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B53;
        if (x21 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshPath.corners;
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B68;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B19;

    B68:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B43;

    B22:
        // cmp w8, #0
        if (ArmCondition.LE) goto B53;

    B23:
        UnresolvedCall();

    B70:
        CallIndirect(x9);
        if (x0 == 0) goto B43;

    B26:

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x19 == 0) goto B54;
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B43:
        UnresolvedCall();
        goto B56;

    B44:
        if (x21 == 0) goto B52;

    B45:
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

    B52:
        if (x20 != 0) goto B57;

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B45;
        goto B52;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public INPCAvatarAIModel GetAIModelForCreateTalk()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    internal Nullable<Vector3> GetActionPointPositionFromTalkData(FixtureController fixture, NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.ResolveActionPointFromTalkData(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B8;
        _ = UnityEngine.AI.NavMeshHit.position;
        goto B10;

    B7:
        return Result();

    B8:
        if (x19 == 0) goto B11;
        _ = Mysekai.FixtureController.GlobalPosition;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private static List<Vector3> GetCandidatePositions(List<Vector3> currentPositions, Vector3 forwardDirection)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B12;

    B11:
        // fcmp s15, s0
        if (ArmCondition.HI) goto B33;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x21 == 0) goto B41;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x21 == 0) goto B42;
        UnresolvedCall();
        // fcmp s15, s0
        if (ArmCondition.LS) goto B12;
        goto B34;

    B33:
        if (x21 == 0) goto B44;

    B34:
        if (w8 != 0) goto B37;
        if (x19 == 0) goto B45;
        UnresolvedCall();

    B37:
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();
        goto B4;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetCurrentAnimationName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string GetCurrentMoveTypeMotionName()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarModel.GetCurrentMoveTypeMotionName);

    B5:
        UnresolvedCall();
    }

    public GridPosition GetCurrentSiteGridPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B16;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B8;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B14;

    B11:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        _ = Mysekai.NPCAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition);

    B12:
        _ = Mysekai.NPCAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition);

    B17:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B14:
        UnresolvedCall();
    }

    private float GetDistance(List<Vector3> positions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B15;

    B14:
        if (w8 == 0) goto B10;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B10:
        UnresolvedCall();
        goto B5;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private Nullable<Vector3> GetFixtureActionPointPosition(FixtureController fixture)
    {
        if (x1 == 0) goto B9;
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.NPCAvatarPresenter.LotteryFixtureTalkIdWithPriority(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.NPCActionModel.SetPendingTalkData(/* … */);

    B7:
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void GetFixtureFootprintHalfExtents(FixtureController fixture, out float halfExtentX, out float halfExtentZ)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private float GetFixtureFootprintRadius(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void GetFixtureTalkList(List<FixtureController> result)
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
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        MasterDataManager.GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(/* … */);
        if (x0 == 0) goto B89;
        if (w8 == 0) goto B80;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if ((w9 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B82;
        if (x0 == 0) goto B85;
        MasterDataManager.GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(/* … */);
        if (x8 == 0) goto B83;
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B87;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B22;

    B31:

    B32:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B86;
        // cmp w28, #7
        if (ArmCondition.EQ) goto B35;
        if (w28 != 0) goto B73;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Mysekai.FixtureManager.AnyExistsFixturesNonAlloc(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B139;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B126:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B57;
        if (x0 == 0) goto B58;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        goto B41;

    B50:

    B51:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B93;
        // cmp w28, #3
        if (ArmCondition.EQ) goto B8;
        if (w28 == 0) goto B8;
        goto B73;

    B55:
        UnresolvedCall();
        goto B140;

    B56:
        UnresolvedCall();
        goto B140;

    B57:
        UnresolvedCall();
        goto B140;

    B58:
        UnresolvedCall();
        goto B140;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        goto B51;
        goto B131;
        goto B131;
        goto B131;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B72:

    B73:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B91;

    B133:
        // cmp w28, #0xa
        if (ArmCondition.EQ) goto B76;
        if (w28 != 0) goto B80;

    B76:
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);

    B80:
        return;

    B135:

    B136:
        UnresolvedCall();
        goto B142;

    B137:

    B138:
        UnresolvedCall();
        goto B142;

    B81:
        UnresolvedCall();
        goto B140;

    B82:
        UnresolvedCall();
        goto B140;

    B83:
        UnresolvedCall();
        goto B140;

    B84:
        UnresolvedCall();
        goto B140;

    B85:
        UnresolvedCall();
        goto B140;

    B86:
        UnresolvedCall();
        goto B140;

    B87:
        UnresolvedCall();
        goto B140;

    B88:
        UnresolvedCall();
        goto B140;

    B89:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B140;

    B139:
        UnresolvedCall();

    B140:
        goto B138;
        goto B136;
        goto B153;
        goto B153;
        goto B117;
        goto B117;
        goto B153;
        goto B153;
        goto B117;
        goto B153;
        goto B153;
        goto B153;

    B117:

    B142:
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;

    B153:
        // cmp w1, #1
        if (ArmCondition.NE) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B133;

    B91:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetHorizontalDistanceToFixtureFootprint(FixtureController fixture, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = Mysekai.FixtureController.CurrentGridSize;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Mysekai.FixtureController.GlobalPosition;
        // fcmp s0, #0.0
        // fcmp s2, #0.0
        return Result();

    B6:
        UnresolvedCall();
    }

    public string GetIdleMotionName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private string GetNameFromMaster(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterGameCharacter.FullName;
        TailCall(System.String.Concat);

    B7:
        UnresolvedCall();
    }

    private NPCAvatarPresenter GetNearNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        goto B7;

    B40:

    B41:
        if (w8 == 0) goto B21;

    B6:
        // fcmp s0, s14
        if (ArmCondition.MI) goto B5;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x22, x20
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        goto B40;

    B21:
        UnresolvedCall();
        goto B6;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private PlayerAvatarPresenter GetNearPlayer()
    {
        // Generated implementations: 2, 268 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B17;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B16:
        CallIndirect(x8);
        if (w0 != 0) goto B9;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public NPCRandomMoveRange GetRandomMoveDistance()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarModel.GetRandomMoveDistance);

    B5:
        UnresolvedCall();
    }

    private string GetRotateMotionFromTargetRotation(float angle)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s9, #0.0
        Mysekai.NPCAvatarPresenter.GetRotateMotionTable(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s8, s1
        // fcmp s8, s0
        if (x19 == 0) goto B19;
        // cmp w8, w9
        if (ArmCondition.HS) goto B20;
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private string GetRotateMotionName(bool isRightTurn, float absAngle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.GetRotateMotionTable(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s8, s1
        // fcmp s8, s0
        if (x19 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private static int GetRotateMotionStepIndex(float absAngle)
    {
        // fcmp s0, s2
        // fcmp s0, s1
        return Result();
    }

    private string[] GetRotateMotionTable(bool isRightTurn)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.UsesMaleRotateMotion(/* … */);
        if (w8 == 0) goto B7;
        if ((w19 & (1UL << 0)) == 0) goto B10;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();

    B7:
        if ((w19 & (1UL << 0)) == 0) goto B13;
        if (w9 == 0) goto B16;
        return Result();

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        UnresolvedCall();
        return Result();
    }

    public Transform GetViewTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Component.get_transform);

    B8:
        UnresolvedCall();
    }

    private void HFSMInlineGreetingEnter()
    {
        // Generated implementations: 2, 468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetAllMysekaiGreeting(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalk(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;

    B12:
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x20 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void HFSMInlineStateEnter(NPCActionStateType stateType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B10;

    B3:
        // cmp w20, #9
        if (ArmCondition.NE) goto B13;
        Mysekai.NPCTweetUtility.ResetTweetExpression(/* … */);
        Mysekai.NPCAvatarPresenter.TryShowGuestCentralTweet(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ApplyInlineCommonTalkTweetExpression);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        // cmp w20, #4
        if (ArmCondition.NE) goto B3;

    B10:
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;

    B29:
        return;

    B13:
        Mysekai.NPCTweetUtility.ResetTweetExpression(/* … */);
        // cmp w20, #0xd
        if (ArmCondition.GT) goto B19;
        // cmp w20, #6
        if (ArmCondition.LE) goto B30;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B49;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B50;
        // cmp w20, #0xc
        if (ArmCondition.EQ) goto B26;
        goto B29;

    B19:
        // cmp w20, #0x10
        if (ArmCondition.LE) goto B33;
        // cmp w20, #0x11
        if (ArmCondition.EQ) goto B26;
        // cmp w20, #0x13
        if (ArmCondition.EQ) goto B26;
        // cmp w20, #0x14
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.PlaySomeCharacterCommunication);

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B30:
        if (w20 == 0) goto B41;
        // cmp w20, #1
        if (ArmCondition.NE) goto B29;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B33:
        // cmp w20, #0xe
        if (ArmCondition.EQ) goto B46;
        // cmp w20, #0xf
        if (ArmCondition.NE) goto B29;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x20 == 0) goto B51;
        if (x8 == 0) goto B52;
        // cmp w10, w9
        if (ArmCondition.LO) goto B52;
        // cmp x8, x0
        if (ArmCondition.NE) goto B52;
        goto B29;

    B41:
        if (x8 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        Mysekai.NPCAvatarPresenter.IsOnNavMesh(/* … */);
        if (w0 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x20 == 0) goto B57;
        TailCall(UnityEngine.AI.NavMeshAgent.set_destination);

    B46:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x20 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSiteLowerState>(/* … */);
        goto B56;

    B49:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Stop);

    B50:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.HFSMInlineGreetingEnter);

    B51:

    B52:
        if (x21 == 0) goto B57;
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        CallConstructor<Mysekai.PhotoShotLowerState>(/* … */);

    B56:
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B57:
        UnresolvedCall();
    }

    private void HFSMInlineStateExit(NPCActionStateType stateType, NPCActionStateType nextStateType)
    {
        // cmp w1, #4
        if (ArmCondition.LE) goto B6;
        // cmp w1, #0x10
        if (ArmCondition.GT) goto B11;
        // cmp w1, #9
        if (ArmCondition.EQ) goto B27;
        // cmp w1, #0xa
        if (ArmCondition.EQ) goto B28;
        // cmp w1, #0xc
        if (ArmCondition.EQ) goto B21;

    B5:
        return;

    B6:
        // cmp w1, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w1, #4
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        return;

    B11:
        // cmp w1, #0x11
        if (ArmCondition.EQ) goto B21;
        // cmp w1, #0x13
        if (ArmCondition.EQ) goto B21;
        // cmp w1, #0x14
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B18;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B18:
        UnresolvedCall();
        // cmp w21, #4
        if (ArmCondition.NE) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B20:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ResetFacial);

    B21:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetNavMesh);

    B22:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B27:
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.DestroyGuestCentralTweetTransform);

    B28:
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        return;

    B35:
        UnresolvedCall();
    }

    private void HFSMInlineStateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCActionModel.IsRotating;
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B12:
        if (w8 == 0) goto B19;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B14:
        return;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B17:
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B13;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B20:
        if (x20 == 0) goto B36;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B36;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        Mysekai.NPCAvatarPresenter.GetCurrentMoveTypeMotionName(/* … */);
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.LE) goto B27;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        goto B33;

    B27:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B34;
        _ = UnityEngine.AI.NavMeshAgent.velocity;
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.PL) goto B34;
        if (x21 == 0) goto B36;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B36;

    B33:
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B34:
        _ = UnityEngine.AI.NavMeshAgent.obstacleAvoidanceType;
        if (w0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.LookAtNavMeshCorner(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    private void HFSMInlineTweetEnter()
    {
        Mysekai.NPCTweetUtility.ResetTweetExpression(/* … */);
        Mysekai.NPCAvatarPresenter.TryShowGuestCentralTweet(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B3:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ApplyInlineCommonTalkTweetExpression);

    B4:
        return;
    }

    private void HFSMInlineTweetExit()
    {
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.DestroyGuestCentralTweetTransform);
    }

    private bool HasAllRotateMotions(NPCAvatarView npcAvatarView, string[] motionTable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (x20 == 0) goto B9;
        if (ArmCondition.LT) goto B10;

    B6:
        System.String.Concat(/* … */);
        Mysekai.NPCAvatarView.HasAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B8:
        return Result();

    B9:
        if (ArmCondition.GE) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();

    B12:
        System.String.Concat(/* … */);
        UnresolvedCall();
    }

    private bool HasAutoMoveIntent()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B6;
        Mysekai.NPCAvatarPresenter.IsOnNavMesh(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.AI.NavMeshAgent.isStopped;
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool HasNearGroupMember(int[] unitIds)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B11;

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass350_0>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B15;
        if (x21 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B5;

    B11:
        goto B13;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private bool HasNoTweetMultiCharTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMysekaiCharacterTalkTogetherCommunication(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool HasTimelineTalkForFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x20 == 0) goto B32;
        goto B6;

    B5:

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B13;
        goto B31;

    B12:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B31;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B20;
        goto B32;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B32;

    B20:
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B5;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        goto B25;

    B24:
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w25, w0
        if (ArmCondition.GE) goto B5;

    B25:
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        // cmp w9, #2
        if (ArmCondition.NE) goto B24;
        // cmp w8, w19
        if (ArmCondition.NE) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B5;

    B31:
        // cmp w21, w22
        return Result();

    B32:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarView.Hide);

    B3:
        UnresolvedCall();
    }

    public void HideAndCancelObjective()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarView.Hide(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective);

    B3:
        UnresolvedCall();
    }

    public UniTask HideEmoticonAsync(bool isSendMultiplay = true)
    {
        // Async MoveNext: 1248 bytes, 83 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Exsits x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter.HideEmoticon x1
        // Generated implementations: 2, 1260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void InitializeHFSM()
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
        UnresolvedCall();
        CallConstructor<Mysekai.NPCHFSMController>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x21 == 0) goto B22;
        Mysekai.NPCHFSMController.SetUpperStateWeight(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.NPCHFSMController.SetUpperStateWeight(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.NPCHFSMController.SetUpperStateWeight(/* … */);
        goto B23;

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCObjectiveDecider>(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B23:
        if (x21 == 0) goto B22;
        if (x22 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCHFSMController.Start);

    B22:
        UnresolvedCall();
    }

    private void InitializeHFSMForGuest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCHFSMController>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B6;
        if (x20 == 0) goto B6;
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private bool IsChangingSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x10 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B10;

    B6:
        if (x9 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B8:
        return Result();

    B9:
        // cmp x9, x8
        return Result();

    B10:
        return Result();
    }

    public bool IsDisposed()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsEnableFreeLockOnIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x10
        return Result();

    B14:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsEnableNavigateTalkIcon()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.GetEnableTalkIcon);

    B8:
        UnresolvedCall();
    }

    private bool IsEnabledCancelCondition()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #4
        return Result();

    B7:
        return Result();
    }

    private static bool IsFixtureActionIdleStateType(NPCActionStateType stateType)
    {
        // cmp w0, #0x14
        return Result();
    }

    private bool IsFixtureActionState()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.HI) goto B10;

    B9:
        return Result();

    B10:
        return Result();
    }

    private bool IsGatheringForMultiCharacterAction()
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
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B8;
        // cmp w8, #6
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B43;
        _ = Mysekai.NPCHFSMController.CanBeRecruited;
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B16;
        // cmp w8, #0x13
        if (ArmCondition.NE) goto B16;
        return Result();

    B16:
        if (x8 == 0) goto B43;
        if (x9 == 0) goto B31;
        if (x8 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        // cmp w20, #0x13
        if (ArmCondition.NE) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B30;
        return Result();

    B30:
        if (x8 == 0) goto B43;

    B31:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B34;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        // cmp w19, #0
        if ((w8 & (1UL << 0)) == 0) goto B43;
        return Result();

    B43:
        return Result();

    B44:
        UnresolvedCall();
    }

    private bool IsGreetingBeforeState()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.HS) goto B9;

    B8:
        return Result();

    B9:
        // cmp w8, #5
        return Result();
    }

    private bool IsGuestCentralTweetTalkType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B12:
        return Result();

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #6
        // ccmp w8, #0x13, #4, ne
        return Result();

    B16:
        UnresolvedCall();
    }

    private bool IsGuestLocalPerformanceInterrupted(NPCActionStateType newStateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w9, w11
        if (ArmCondition.LO) goto B6;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B10;

    B6:
        // cmp w9, w11
        if (ArmCondition.HS) goto B8;
        // cmp w19, #0xf
        return Result();

    B8:
        // cmp x8, x10

    B9:
        // cmp w19, #0xf
        return Result();

    B10:
        // cmp w19, #0xe
        return Result();
    }

    private bool IsInSomeCharacterCommunicationLowerState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        // cmp x0, #0
        return Result();
    }

    private bool IsInTargetFixtureRange(GridPosition gridPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B10;
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        goto B10;

    B11:
        _ = Mysekai.FixtureController.SystemFixtureType;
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
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // cmp w21, #2
        // tst w9, w8
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Addition(/* … */);
        // cmp w24, w25, sxtb
        if (ArmCondition.GE) goto B22;
        if (w8 != 0) goto B27;
        goto B26;

    B22:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        // cmp w9, w8, sxtb
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        // cmp w8, w21, asr #24
        if (ArmCondition.GE) goto B29;
        goto B60;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, w20, asr #24

    B60:

    B10:
        return Result();

    B33:
        UnresolvedCall();
    }

    public bool IsInitialized()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        // cmp x8, #0
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool IsNavigable(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B6;
        _ = UnityEngine.AI.NavMeshHit.hit;

    B6:
        return Result();
    }

    private bool IsNeedTeleportCurrentPosition()
    {
        // Generated implementations: 1, 36 bytes total.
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
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B79;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B123;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B79;
        if (x9 == 0) goto B109;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B9;

    B109:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B111;
        goto B123;

    B110:
        CallIndirect(x9);
        if (x0 == 0) goto B123;

    B111:
        _ = Mysekai.NPCAvatarView.Position;
        if (x24 == 0) goto B123;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B123;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B123;
        if (x9 == 0) goto B116;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B116:
        UnresolvedCall();
        goto B117;

    B26:

    B117:
        CallIndirect(x9);

    B28:
        if (x22 == 0) goto B84;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B121;
        if (x25 == 0) goto B85;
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
        if (x0 == 0) goto B87;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B86;
        _ = Mysekai.NPCAvatarView.Position;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B28;
        if (x24 != 0) goto B68;
        goto B75;

    B121:
        if (x24 == 0) goto B75;

    B68:
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);

    B75:
        if (x23 != 0) goto B90;
        // cmp w8, #4
        if (ArmCondition.NE) goto B80;

    B77:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        if (x0 == 0) goto B123;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B81;

    B79:

    B80:
        return Result();

    B81:
        Mysekai.NPCAvatarPresenter.IsInTargetFixtureRange(/* … */);
        goto B80;

    B82:
        UnresolvedCall();
        goto B88;

    B83:
        UnresolvedCall();
        goto B88;

    B123:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        goto B88;

    B85:
        UnresolvedCall();
        goto B88;

    B86:
        UnresolvedCall();
        goto B88;

    B87:
        UnresolvedCall();

    B88:

    B90:
        UnresolvedCall();
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B68;
        goto B75;

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsOnNavMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B8;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.AI.NavMeshAgent.get_isOnNavMesh);

    B8:
        UnresolvedCall();
    }

    private bool IsOtherNPCUsingOrMovingToFixture(FixtureController fixture)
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
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        // cmp x8, x19
        if (ArmCondition.EQ) goto B17;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, x20
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B25;
        goto B18;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void IsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private bool IsOverlapOtherNpc()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B32:

    B33:
        if (w8 == 0) goto B18;

    B5:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B19;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x22, x19
        if (ArmCondition.EQ) goto B6;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x22 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;
        goto B20;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsOverlapWithOtherCharacter(Vector3 position)
    {
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.IsOverlapWithOtherCharacter);
    }

    private bool IsOverlapWithOtherCharacter(Vector3 position, float overlapDistance)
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
        if (x0 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B5:

    B6:
        if (w8 == 0) goto B26;

    B7:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B27;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x22, x19
        if (ArmCondition.EQ) goto B8;
        if (x22 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        goto B5;

    B26:
        UnresolvedCall();
        goto B7;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B40;
        goto B28;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsSomeCharacterTalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B14:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B16:
        if ((w9 & (1UL << 0)) == 0) goto B14;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        return Result();

    B23:
        Mysekai.NPCAvatarPresenter.IsGatheringForMultiCharacterAction(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B28;
        // cmp w8, #6
        // ccmp w8, #3, #4, ne
        return Result();

    B28:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsUnrecruitableUpperPhase()
    {
        if (x0 == 0) goto B4;
        if (w8 == 0) goto B3;
        return Result();

    B3:
        _ = Mysekai.NPCHFSMController.CanBeRecruited;

    B4:
        return Result();
    }

    private bool IsValidIKState()
    {
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, #0x14
        if (ArmCondition.HI) goto B3;
        // tst w10, w11
        if (ArmCondition.EQ) goto B4;
        return Result();

    B12:
        return Result();

    B4:
        // tst w8, w9
        if (ArmCondition.EQ) goto B3;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.NPCAvatarView.get_IsEnabledIK);

    B3:
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationEntryGate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B22;
        // cmp w9, #7
        if (ArmCondition.NE) goto B13;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        // cmp x20, x0
        if (ArmCondition.EQ) goto B30;
        if (x8 == 0) goto B17;

    B13:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #3
        // ccmp w8, #0x10, #4, ne
        return Result();

    B22:
        return Result();

    B30:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationMainStateType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B8;
        // cmp w13, w12
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B26;

    B18:
        // cmp w13, w12
        if (ArmCondition.LO) goto B20;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B26;

    B20:
        // cmp w13, w12
        if (ArmCondition.LO) goto B22;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B26;

    B22:
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x9, x10
        if (ArmCondition.EQ) goto B26;

    B8:
        if (x8 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LE) goto B4;
        // cmp w8, #0xb
        if (ArmCondition.HS) goto B26;
        return Result();

    B4:
        // cmp w8, #2
        if (ArmCondition.HS) goto B26;

    B25:
        return Result();

    B26:
        return Result();
    }

    private bool IsValidSomeCharacterCommunicationSubSingleFixture()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B11;
        return Result();

    B11:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationSubStateType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B17;
        // cmp w13, w12
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B21;

    B11:
        // cmp w13, w12
        if (ArmCondition.LO) goto B13;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B21;

    B13:
        // cmp w13, w12
        if (ArmCondition.LO) goto B15;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B21;

    B15:
        // cmp w12, w11
        if (ArmCondition.LO) goto B17;
        // cmp x9, x10
        if (ArmCondition.EQ) goto B21;

    B17:
        if (x8 == 0) goto B20;
        // cmp w8, #0x14
        if (ArmCondition.HI) goto B21;
        return Result();

    B20:
        return Result();

    B21:
        return Result();
    }

    private bool IsValidSomeCharacterCommunicationTalkType()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B10;
        // cmp w8, #0xf
        if (ArmCondition.HI) goto B8;
        return Result();

    B10:
        return Result();

    B8:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationTime()
    {
        if (x8 == 0) goto B5;
        _ = UnityEngine.Time.time;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        _ = ClientConfig.Mysekai.CharacterCommunicationRefreshTime;
        _ = UnityEngine.Time.time;
        // fcmp s1, s0
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool KeepsTweetExpression(NPCActionStateType stateType)
    {
        // cmp w0, #9
        // ccmp w0, #4, #4, ne
        return Result();
    }

    public void KillRotationTween()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.KillRotationTween);

    B8:
        UnresolvedCall();
    }

    public void LookAt(Vector3 targetPosition)
    {
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarView.LookAt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarView.ResetMagicaBoneCloth);

    B9:
        UnresolvedCall();
    }

    public void LookAtNavMeshCorner(float npcLookAtTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.LookAtNavMeshCorner);

    B5:
        UnresolvedCall();
    }

    private int LotteryFixtureTalkIdWithPriority(int fixtureId)
    {
        // Generated implementations: 4, 328 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass237_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B25;
        goto B7;

    B5:
        UnresolvedCall();

    B6:

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.LT) goto B14;
        goto B26;

    B13:
        CallIndirect(x8);
        // cmp w24, w0
        if (ArmCondition.GE) goto B26;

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
        if (w8 == 0) goto B23;
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B6;
        goto B24;

    B23:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.MatchesLotteryConditions(/* … */);
        if (w0 == 0) goto B6;

    B24:
        if (x19 != 0) goto B5;

    B25:
        UnresolvedCall();

    B26:
        if (x19 == 0) goto B25;
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B31:
        goto B51;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        if (x1 != 0) goto B48;
        if (w8 == 0) goto B42;
        if (x21 == 0) goto B43;

    B40:
        if (x22 != 0) goto B46;
        goto B25;

    B42:
        UnresolvedCall();
        if (x21 != 0) goto B40;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B25;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        if (x1 == 0) goto B52;

    B48:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B59;
        if (x8 == 0) goto B25;

    B50:

    B51:
        return Result();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        if (x1 == 0) goto B57;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B59;
        if (x8 != 0) goto B50;
        goto B25;

    B57:
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B50;
        goto B25;

    B59:
        UnresolvedCall();
    }

    private UniTask MoveNextPosition(MovePositionData nextPosition, CancellationToken moveStackCancellationToken, CancellationToken ct)
    {
        // Async MoveNext: 1280 bytes, 87 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetRecalcucatePathAndMove x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetDestinationIfMoving x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.set_autoBraking x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1292 bytes total.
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

    public UniTask<NPCAvatarMoveResult> MoveToTargetAsync(CancellationToken destroyCancellationToken)
    {
        // Async MoveNext: 2412 bytes, 167 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.IsDisposed x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.MoveNextPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryGeneratePath x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_destination x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Generated implementations: 2, 2504 bytes total.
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

    public UniTask MultiCreateFixtureTimelineForNPCAsync(NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, List<NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
    {
        // Async MoveNext: 1100 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1112 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public UniTask MultiCreateImmediateFixtureTimelineForNPCAsync(NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, List<NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
    {
        // Async MoveNext: 1080 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForNPCAsync x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1092 bytes total.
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

    private void OnCompleteSomeCharacterCommunication()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void OnMultiPlayUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarView.UpdateCollisionBox2D(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarView.UpdateView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B20;
        if (x8 == 0) goto B31;

    B20:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B31;

    B9:
        return;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B27:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType(/* … */);

    B30:
        Mysekai.NPCAvatarPresenter.UpdateNpcDither(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIK);

    B31:
        UnresolvedCall();
    }

    private void OnReceiveTweetUI(MysekaiEventDataBase obj)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass140_0>(/* … */);
        if (x20 == 0) goto B23;
        if (x22 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B9:
        return;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B12:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        return;

    B23:
        UnresolvedCall();
    }

    public void OnReservedFixtureDestroyed(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B6;
        // cmp x9, x20
        if (ArmCondition.NE) goto B6;
        Mysekai.NPCActionModel.SetTargetFixture(/* … */);
        if (x0 == 0) goto B10;

    B6:
        if (x9 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B10;

    B9:
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterrupt);

    B10:
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B51;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B7:
        if (x8 == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        _ = UnityEngine.Time.deltaTime;
        _ = Mysekai.NPCAvatarPresenter.Position;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B39;

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        goto B43;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B40:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        goto B44;

    B43:

    B44:
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarView.UpdateCollisionBox2D(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarView.UpdateView(/* … */);
        if (x0 == 0) goto B46;
        Mysekai.NPCHFSMController.OnUpdate(/* … */);

    B46:
        Mysekai.NPCAvatarPresenter.HFSMInlineStateUpdate(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w9 == 0) goto B50;

    B48:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B26;

    B49:
        UnresolvedCall();
        if (w9 != 0) goto B48;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B21:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateNpcDither(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateIK(/* … */);
        Mysekai.NPCAvatarPresenter.TryResetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.TryCancelIfCharacterOverlap(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        Mysekai.NPCAvatarPresenter.TrySomeCharacterCommunication(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B52;

    B51:
        return;

    B52:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.TryGreeting);

    B26:
        UnresolvedCall();
    }

    public void PauseForEdit()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        Mysekai.NPCAvatarPresenter.Stop(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCHFSMController.Stop(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCActionModel.SetSkipNextRest);

    B5:
        return;
    }

    private FixtureController PickFirstReachableNormalFixture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.NPCAvatarPresenter.ShuffleFixtures(/* … */);
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.ShuffleFixtures(/* … */);
        if (x0 == 0) goto B10;

    B6:

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.NPCAvatarPresenter.CanReachNearFixture(/* … */);
        if (w0 != 0) goto B12;
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return Result();

    B12:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private FixtureController PickFirstReachableTimelineFixture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.NPCAvatarPresenter.ShuffleFixtures(/* … */);
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.ShuffleFixtures(/* … */);
        if (x0 == 0) goto B10;

    B6:

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.NPCAvatarPresenter.CanReachFixtureActionPoint(/* … */);
        if (w0 != 0) goto B12;
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return Result();

    B12:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private bool PicksTimelineFixtureFirst()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B7;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B8;
        _ = UnityEngine.Random.value;
        // fcmp s0, s1
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask PlayAnimation(string animName, float animationSpeed = 1, float animationBlendTime = 0.5, CancellationToken ct)
    {
        // Async MoveNext: 968 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.PlayAnimationAsync x1
        // Generated implementations: 2, 980 bytes total.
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

    public void PlaySomeCharacterCommunication()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B9;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.SetUpAndPlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B11:
        UnresolvedCall();
    }

    private void RefreshInlineTweetIfTweetIdArrivedLate(int prevTweetId)
    {
        if (x1 == 0) goto B11;
        if (x9 == 0) goto B11;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #9
        if (ArmCondition.NE) goto B10;
        Mysekai.NPCTweetUtility.HideTweet(/* … */);
        Mysekai.NPCAvatarPresenter.DestroyGuestCentralTweetTransform(/* … */);
        Mysekai.NPCTweetUtility.ResetTweetExpression(/* … */);
        Mysekai.NPCAvatarPresenter.TryShowGuestCentralTweet(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        Mysekai.NPCTweetUtility.ShowTweet(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.NPCTweetUtility.PlayTweetAnimation(/* … */);

    B9:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ApplyInlineCommonTalkTweetExpression);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void RemoveTalkIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.RemoveTalkIcon);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void RepinIdleMotion()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarView.ClearLastPlayedAnimationName(/* … */);
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void ResetFacial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarView.ChangeLipSyncPattern(/* … */);

    B23:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B15:
        return;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B18:
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarView.ChangeEyePattern(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void ResetMagicaBoneCloth()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.ResetMagicaBoneCloth);

    B8:
        UnresolvedCall();
    }

    private FixtureAttachPoint ResolveActionPointFromTalkData(FixtureController fixture, NPCAvatarAITalkData talkData)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B24;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B23;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (x21 != 0) goto B12;
        goto B23;

    B11:
        CallIndirect(x9);
        if (x21 == 0) goto B23;

    B12:
        if (w8 == 0) goto B23;
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.LE) goto B26;

    B21:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        return Result();

    B23:
        return Result();

    B24:
        return Result();

    B25:
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.GT) goto B21;

    B26:
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x9);
        return Result();

    B34:
        UnresolvedCall();
    }

    private bool ResolveUsesMaleRotateMotion(NPCAvatarView npcAvatarView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B13;
        _ = MasterGameCharacter.Gender;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B12;
        Mysekai.NPCAvatarPresenter.HasAllRotateMotions(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.HasAllRotateMotions);

    B12:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.HasAllRotateMotions(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private UniTaskVoid RestartAfterCancelAsync()
    {
        // Async MoveNext: 596 bytes, 38 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.IsDisposed x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x1
        // Async call: Sekai.Mysekai.NPCHFSMController.Start x1
        // Generated implementations: 2, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void ResumeFromEdit()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.NPCHFSMController.RestartWithRest);

    B4:
        return;
    }

    private FixtureController SelectTargetFixture()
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
        if (x21 == 0) goto B86;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x22 == 0) goto B86;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x0 == 0) goto B86;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B21;
        goto B82;

    B20:
        CallIndirect(x9);
        if (x0 == 0) goto B82;

    B21:
        goto B23;

    B22:
        if (x20 == 0) goto B82;

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if (x20 == 0) goto B84;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B83;
        _ = Mysekai.FixtureController.IsReserved;
        if (w0 != 0) goto B22;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B49;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B85;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.LT) goto B49;
        Mysekai.FixtureController.IsPlayableActionPoints(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B49:
        Mysekai.NPCAvatarPresenter.IsOtherNPCUsingOrMovingToFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;

    B53:
        // cmp x20, x8
        if (ArmCondition.EQ) goto B22;
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.NPCAvatarPresenter.HasTimelineTalkForFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x0 == 0) goto B88;
        UnresolvedCall();
        goto B22;

    B57:
        if (x0 == 0) goto B87;
        UnresolvedCall();
        goto B22;

    B59:
        if (x21 == 0) goto B67;

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x20 != 0) goto B90;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B70;
        if (w22 != 0) goto B81;

    B70:
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x8 == 0) goto B86;
        if (w8 == 0) goto B79;
        if (x8 == 0) goto B86;
        if (w8 == 0) goto B77;
        _ = UnityEngine.Random.value;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B79;

    B77:
        Mysekai.NPCAvatarPresenter.PickFirstReachableTimelineFixture(/* … */);
        if (x0 != 0) goto B81;
        Mysekai.NPCAvatarPresenter.PickFirstReachableNormalFixture(/* … */);
        goto B81;

    B79:
        Mysekai.NPCAvatarPresenter.PickFirstReachableNormalFixture(/* … */);
        if (x0 != 0) goto B81;
        Mysekai.NPCAvatarPresenter.PickFirstReachableTimelineFixture(/* … */);

    B81:
        return Result();

    B82:
        UnresolvedCall();
        goto B89;

    B83:
        UnresolvedCall();
        goto B89;

    B84:
        UnresolvedCall();
        goto B89;

    B85:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();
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
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B60;
        goto B67;

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private NPCAvatarPresenter SelectTargetNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.LT) goto B9;
        goto B7;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x25, x19
        if (ArmCondition.EQ) goto B6;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0
        goto B6;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void SendNPCStateChangesData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x9);
        System.Int64.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        _ = Mysekai.MysekaiMultiplayPlayerController.IsSoloPlayer;
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B19:
        return;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B25;
        if (x9 == 0) goto B25;
        goto B26;

    B25:

    B26:
        if (x20 == 0) goto B34;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        return;

    B34:
        UnresolvedCall();
    }

    public void SetBirthdayLua(string lua)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetBlink(string patternName, bool state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetBlinkEnabled);

    B5:
        UnresolvedCall();
    }

    public void SetBlinkEnabled(bool isEnable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
    {
        if (x8 == 0) goto B5;
        if (x21 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetChangeSiteData(MysekaiSiteType targetSiteType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCompleteFirstTalk()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetDestinationIfMoving(MovePositionData target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B6:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w9 == 0) goto B32;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B28;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B30;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B15:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w9 == 0) goto B36;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B22:
        return;

    B35:
        UnresolvedCall();
        if (w9 != 0) goto B34;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B28:
        UnresolvedCall();
    }

    public void SetEnableStopWhenIdleState(bool state)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetEnableSyncTransformRotate(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B11;
        TailCall(CP.Realtime.NetworkTransformView.UpdateSyncInfo);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetEnableTalkIcon(bool enable)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.SetEnableTalkIcon);

    B8:
        UnresolvedCall();
    }

    public void SetEnableTransformView(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

    public void SetEnableTutorialTalkIcon(bool enable)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.SetEnableTutorialTalkIcon);

    B8:
        UnresolvedCall();
    }

    public void SetFreeLookIKSuppressed(bool isSuppressed)
    {
        return;
    }

    private void SetFreeLookIKTarget(Transform target)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void SetIKEnabled(bool isOn)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharacterIsEnableIK);

    B8:
        UnresolvedCall();
    }

    public void SetIKTarget(Transform target)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B2:
        UnresolvedCall();
    }

    public UniTask<bool> SetIKTargetAsync(Transform target, CancellationToken ct)
    {
        // Async MoveNext: 664 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.SetCharaIKTargetAsync x1
        // Generated implementations: 2, 756 bytes total.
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

    private bool SetIKTargetFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B60:
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        Mysekai.NPCAvatarPresenter.GetFixtureTalkList(/* … */);
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarView.GetIKTarget(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B14:
        if (x20 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Mysekai.NPCAvatarPresenter.FindFixtureAtSamePosition(/* … */);
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B21:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B24;

    B55:

    B56:
        if (w8 == 0) goto B35;

    B23:
        // fcmp s0, s14
        // fcmp s0, s15
        // cmp w8, #0

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B43;
        _ = Mysekai.FixtureController.GlobalPosition;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        goto B55;

    B35:
        UnresolvedCall();
        goto B23;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B37:
        if (x20 == 0) goto B41;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        goto B42;

    B41:

    B42:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool SetIKTargetNpc()
    {
        Mysekai.NPCAvatarPresenter.GetNearNPC(/* … */);
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B15:
        if (x19 != 0) goto B18;
        goto B13;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B13;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        // cmp x20, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public void SetLastSomeCharacterCommunicationTime(float time)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetLipSyncEnabled(bool state, CriAtomExOutputAnalyzer analyzer)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLipSyncEnabled);

    B5:
        UnresolvedCall();
    }

    public void SetLocalRotation(Quaternion euler)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLocalRotation);

    B5:
        UnresolvedCall();
    }

    public void SetMeshRendererUpdateWhenOffScreen(bool isEnable)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetMeshRendererUpdateWhenOffScreen);

    B5:
        UnresolvedCall();
    }

    public void SetNavMesh(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B9;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetParent);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays, Vector3 localPosition)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetParent);

    B5:
        UnresolvedCall();
    }

    public void SetSiteChangeObjective(NPCAvatarPresenter npc)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetSiteChangeObjective);

    B3:
        UnresolvedCall();
    }

    public void SetTalkEnabled(bool state)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetTalkIKEnabled(bool enabled)
    {
        return;
    }

    public void SetTransparencyEnabled(bool isShow)
    {
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarView.SetTransparencyEnabled(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetTutorialForceOccurRandomMove(bool state)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetTweetExpressionLocked(bool isLocked)
    {
        return;
    }

    public void SetUpForMulti(int characterId, NPCAvatarView npcAvatarView, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B78;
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

    B78:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiCharacterTalkMotion(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B79;
        Mysekai.NPCAvatarPresenter.CreateDummyTalkMotion(/* … */);
        UnresolvedCall();

    B79:
        Mysekai.NPCAvatarPresenter.GetNameFromMaster(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B50;
        if (x22 == 0) goto B50;
        if (x24 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B65;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B65:
        UnresolvedCall();
        goto B66;

    B61:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnityEngine.Debug.LogError(/* … */);
        Mysekai.NPCAvatarPresenter.CreateDummyTalkMotion(/* … */);
        UnresolvedCall();
        goto B94;

    B32:

    B66:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B87;

    B86:
        Mysekai.NPCAvatarPresenter.InitializeHFSM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B39;
        goto B50;

    B87:
        Mysekai.NPCAvatarPresenter.InitializeHFSMForGuest(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;

    B39:
        Mysekai.AvatarDataStore.SetNpc(/* … */);
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B50;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;

    B94:
        return;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B94;

    B47:
        if (x0 == 0) goto B50;
        TailCall(Sekai.Mysekai.NPCAvatarView.ResetMagicaBoneCloth);

    B50:
        UnresolvedCall();
    }

    public void SetVisitCount(int visitCount)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupMoveNavMesh(NPCAvatarMoveSpeedType moveSpeedType = (NPCAvatarMoveSpeedType)1)
    {
        if (x0 == 0) goto B12;
        Mysekai.NPCAvatarModel.GetMoveSpeed(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B12;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B11;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMeshParameter);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupMoveNavMeshParameter(float speed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B6:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_isStopped(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B25;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B27;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B14:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w9 == 0) goto B33;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B32:
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.AI.NavMeshAgent.set_speed);

    B25:
        UnresolvedCall();
    }

    public void SetupMoveNonNavMesh(NPCAvatarMoveSpeedType moveSpeedType = (NPCAvatarMoveSpeedType)2)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupUpperStateWeights()
    {
        if (x0 == 0) goto B4;
        Mysekai.NPCHFSMController.SetUpperStateWeight(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.NPCHFSMController.SetUpperStateWeight(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCHFSMController.SetUpperStateWeight);

    B4:
        UnresolvedCall();
    }

    private NPCAvatarView SetupViewObject(int characterUnitId, int categoryId, Transform parent)
    {
        TailCall(Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView);
    }

    private bool ShouldRestoreNavMeshAgentOnLeave(NPCActionStateType prev)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w20, #0x13
        if (ArmCondition.LS) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w20, #0x13
        if (ArmCondition.HI) goto B3;

    B6:
        // tst w9, w10
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarView.Show(/* … */);
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        Mysekai.NPCAvatarPresenter.IsNeedTeleportCurrentPosition(/* … */);
        if (w0 != 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B16:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.TryTeleportToNearestCharacterPosition);

    B17:
        Mysekai.NPCAvatarPresenter.TeleportToNearestMovablePosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;

    B19:
        return;

    B11:
        UnresolvedCall();
    }

    public void ShowEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarView.ShowEditor);

    B7:
        UnresolvedCall();
    }

    public UniTask ShowEmoticonAsync(string label, Camera targetCamera, bool isPlaySE = true, CancellationToken ct, bool isSendMultiplay = true, bool useRootTransform = false)
    {
        // Async MoveNext: 1836 bytes, 127 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Exsits x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter..ctor x1
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter.ShowEmoticonAsync x1
        // Async call: System.Threading.CancellationToken.op_Equality x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 1848 bytes total.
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

    public UniTask ShowWarpEffect(bool showsAvatar, float animationDelayTime, CancellationToken token, Action onFinish)
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ShowWarpEffect x1
        // Generated implementations: 2, 976 bytes total.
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

    public void ShowWarpEffectImmediately()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarView.ShowWarpEffectImmediately);

    B2:
        return;
    }

    private static void ShuffleFixtures(List<FixtureController> fixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w20, #1
        if (ArmCondition.HI) goto B5;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void StartNavMeshWalk(Vector3 destination, NPCAvatarMoveSpeedType speedType = (NPCAvatarMoveSpeedType)1)
    {
        Mysekai.NPCAvatarPresenter.SetupMoveNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B9:
        UnresolvedCall();
    }

    private void StartPhotoMode()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdatePhotoShotObjective);

    B18:
        return;

    B5:
        UnresolvedCall();
    }

    public void StartPoseContinuityBlend(float durationSeconds, bool blendHipsPosition)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.StartPoseContinuityBlend);

    B8:
        UnresolvedCall();
    }

    public void StartWithPlan(NPCObjectivePlan plan)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCHFSMController.StartWithPlan);

    B2:
        return;
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B17:
        if (w8 == 0) goto B22;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B19:
        if (w8 == 0) goto B25;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (x0 == 0) goto B12;
        Mysekai.NPCAvatarView.SetStopNavMeshAgent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B23:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B2;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B26:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B8;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B8;
        UnityEngine.AI.NavMeshAgent.ResetPath(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.AI.NavMeshAgent.set_velocity(/* … */);

    B8:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void StopMotion()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.StopMotion);

    B5:
        UnresolvedCall();
    }

    private float SyncRotateDurationToMotion(string rotateMotionName, float fallbackDuration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        System.String.Concat(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.NPCAvatarView.TryGetAnimationClipLength(/* … */);
        // cmp w0, #0

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void TeleportToNearestMovablePosition()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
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

    B57:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass283_0>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B51;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B8;

    B51:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B48;

    B12:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B16:
        if (w8 == 0) goto B37;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B47;

    B52:
        CallIndirect(x9);
        if (x0 == 0) goto B48;

    B23:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B47;
        Mysekai.NPCAvatarPresenter.GetCurrentSiteGridPosition(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x22 == 0) goto B48;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B48;
        if (x20 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B53:
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 != 0) goto B58;
        // cmp x22, x8
        if (ArmCondition.LT) goto B53;
        goto B47;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B58:
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    private void TeleportToNearestMovablePositionWithoutOverlap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B200;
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

    B200:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B143;
        if (x8 == 0) goto B143;
        if (x0 == 0) goto B143;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B177;
        if (x9 == 0) goto B165;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B176;
        if (ArmCondition.NE) goto B8;

    B165:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B177;

    B11:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B186;
        Mysekai.NPCAvatarPresenter.CollectNearbyWalkableGrids(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x22 == 0) goto B143;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B206;
        if (x20 == 0) goto B143;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B110:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B141;
        if ((w9 & (1UL << 0)) != 0) goto B175;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B115;
        goto B116;

    B175:
        if ((w9 & (1UL << 0)) != 0) goto B116;

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        _ = UnityEngine.AI.NavMeshHit.position;
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        Mysekai.NPCAvatarPresenter.IsOverlapWithOtherCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;
        if ((w8 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();

    B122:
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B138;
        if (x8 == 0) goto B148;
        goto B139;

    B176:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B177:
        if (x8 == 0) goto B183;
        if ((w8 & (1UL << 0)) == 0) goto B184;

    B179:
        if (w8 == 0) goto B63;

    B56:
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B180:
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B182;
        UnresolvedCall();

    B182:
        goto B210;

    B183:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B179;

    B184:
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B180;
        goto B58;

    B186:
        if (x8 == 0) goto B192;
        if ((w8 & (1UL << 0)) == 0) goto B193;

    B188:
        if (w8 == 0) goto B194;

    B189:
        if ((w8 & (1UL << 0)) == 0) goto B195;

    B190:
        if (w8 == 0) goto B196;

    B205:
        goto B209;

    B192:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B188;

    B193:
        UnresolvedCall();
        if (w8 != 0) goto B189;

    B194:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B190;

    B195:
        UnresolvedCall();
        if (w8 != 0) goto B205;

    B196:
        UnresolvedCall();
        goto B205;

    B206:
        if (x8 == 0) goto B211;
        if ((w8 & (1UL << 0)) == 0) goto B134;

    B129:
        if (w8 == 0) goto B135;

    B130:
        if ((w8 & (1UL << 0)) == 0) goto B136;

    B131:
        if (w8 == 0) goto B137;

    B208:

    B209:

    B210:
        TailCall(CP.LogUtility.LogError);

    B211:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B129;

    B134:
        UnresolvedCall();
        if (w8 != 0) goto B130;

    B135:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B131;

    B136:
        UnresolvedCall();
        if (w8 != 0) goto B208;

    B137:
        UnresolvedCall();
        goto B208;

    B138:

    B139:
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x19 == 0) goto B147;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);

    B141:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B212:
        return;

    B143:
        UnresolvedCall();

    B147:
        UnresolvedCall();
        goto B149;

    B148:
        UnresolvedCall();

    B149:
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;

    B160:
        // cmp w1, #1
        if (ArmCondition.NE) goto B163;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B212;
        UnresolvedCall();

    B163:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool TryCancelCurrentObjective()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B12:
        return Result();
    }

    private bool TryCancelIfCharacterOverlap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        Mysekai.NPCAvatarPresenter.IsSomeCharacterTalkData(/* … */);
        if (w0 != 0) goto B15;
        Mysekai.NPCAvatarPresenter.IsOverlapOtherNpc(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        _ = ClientConfig.Mysekai.CharacterOverlapTime;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B38;
        _ = UnityEngine.Time.deltaTime;

    B37:
        return Result();

    B38:
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B39;
        // cmp w8, #0x14
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B15;

    B39:
        Mysekai.NPCHFSMController.TryCancel(/* … */);
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B17;
        Mysekai.NPCHFSMController.ForceInterrupt(/* … */);
        return Result();

    B15:
        return Result();

    B17:
        UnresolvedCall();
    }

    public bool TryConsumeFixtureActionEndFacing(out float facingY)
    {
        // cmp w8, w9
        return Result();
    }

    public NPCObjectivePlan TryDecideObjectivePlan()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCHFSMController.TryDecideObjectivePlan);

    B2:
        return Result();
    }

    public bool TryFindPositionToAvoidOverlap(float requiredDistance, float maxMoveDistance, out Vector3 movePosition)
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
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.NPCAvatarPresenter.IsOverlapWithOtherCharacter(/* … */);
        if (w0 == 0) goto B36;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B36;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B36;

    B13:
        CallIndirect(x9);
        if (x0 == 0) goto B36;

    B14:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x23 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.NPCAvatarPresenter.CollectNearbyWalkableGrids(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        // fcmp s13, s1
        if (ArmCondition.GE) goto B19;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = UnityEngine.AI.NavMeshHit.position;
        UnityEngine.AI.NavMesh.Raycast(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.NPCAvatarPresenter.IsOverlapWithOtherCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = UnityEngine.AI.NavMeshHit.position;
        goto B19;

    B36:

    B37:
        return Result();

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B37;

    B39:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryGeneratePath()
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

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B73;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B73;
        Mysekai.NPCAvatarView.ClearMovePositions(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B19;
        Mysekai.NPCAvatarPresenter.GeneratePath(/* … */);
        if (x0 == 0) goto B73;
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        Mysekai.NPCAvatarPresenter.GetDistance(/* … */);
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B111;
        if (w8 == 0) goto B22;

    B16:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B23;

    B17:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B26;
        goto B25;

    B19:

    B110:
        return Result();

    B111:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B17;

    B23:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B27;

    B25:
        // tst x8, #1
        goto B28;

    B26:
        goto B28;

    B27:

    B28:
        // fcmp d0, d1
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.NPCAvatarPresenter.DividePath(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        goto B73;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;

    B36:
        if (x0 == 0) goto B73;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B73;
        _ = UnityEngine.Transform.forward;
        Mysekai.NPCAvatarPresenter.GetCandidatePositions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B47;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B99;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B45:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B40;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B102;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if (x21 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B114;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B57:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        // fcmp s4, s1
        if (ArmCondition.LE) goto B52;
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B52;

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B71:
        if (x0 == 0) goto B73;
        Mysekai.NPCAvatarView.UpdateMovePositionList(/* … */);
        goto B110;

    B73:
        UnresolvedCall();

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B49;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        goto B97;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B71;
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    internal bool TryGetActionPointStartLocRotationY(FixtureController fixture, NPCAvatarAITalkData talkData, out float rotationY)
    {
        Mysekai.NPCAvatarPresenter.ResolveActionPointFromTalkData(/* … */);
        if (x0 == 0) goto B4;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.eulerAngles;

    B4:
        // cmp x20, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool TryGetRotateMotionToTarget(Vector3 targetPosition, out string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B9;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // fcmp s1, s2
        if (ArmCondition.MI) goto B9;
        Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetRotation(/* … */);
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private NPCAvatarUpdateActionType TryGreeting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:

    B44:
        return Result();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B58;
        return Result();

    B58:
        Mysekai.NPCAvatarPresenter.IsSomeCharacterTalkData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        if (x8 == 0) goto B60;
        if (x9 == 0) goto B60;
        // cmp w9, #0xa
        if (ArmCondition.NE) goto B60;

    B49:
        return Result();

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();

    B62:
        if (x8 == 0) goto B17;
        if (x10 == 0) goto B66;
        // cmp w12, w11
        if (ArmCondition.LO) goto B66;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B54;

    B66:
        if (x9 == 0) goto B17;
        // cmp w11, w10
        if (ArmCondition.LO) goto B17;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B54;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B54;
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B54;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w8, #7
        if (ArmCondition.HI) goto B44;
        // tst w8, w9
        if (ArmCondition.EQ) goto B44;

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B54:
        return Result();

    B31:
        if (x8 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (x0 == 0) goto B40;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        // cmp w9, #2
        // ccmp w8, #5, #4, hs
        // cmp w9, #0xa
        goto B73;

    B72:

    B73:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B44;
        if (w20 != 0) goto B44;
        if (w8 == 0) goto B44;
        if (w9 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.ExecuteGreeting(/* … */);
        goto B49;

    B40:
        UnresolvedCall();
    }

    private bool TryNoTweetMultiFixtureInterrupt()
    {
        // Generated implementations: 1, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationMainStateType(/* … */);
        if (w0 == 0) goto B17;
        if (w8 == 0) goto B6;
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 != 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 == 0) goto B17;

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        _ = UnityEngine.Random.value;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterMysekaiCharacterTalkTogetherCommunication(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<Mysekai.MainCommunicationLowerState>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        return Result();

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private void TryResetFreeLockOnIK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B51;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B51;

    B16:
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B51;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        goto B9;

    B51:
        if (w9 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B9;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;

    B9:
        return;

    B46:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetFreeLookIKTarget);

    B47:
        UnresolvedCall();
    }

    private bool TryResetNavMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B18;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B18;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.AI.NavMeshAgent.destination;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.SetNavMeshAgentActive(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.SetNavMeshAgentActive(/* … */);
        return Result();

    B21:
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool TrySetIKTargetPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.GetNearPlayer(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B24;
        return Result();

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        goto B25;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B25;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B16:
        if (x20 == 0) goto B20;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B18:
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);

    B25:
        // cmp x20, #0
        return Result();

    B20:
        UnresolvedCall();
        if (x0 != 0) goto B18;

    B21:
        UnresolvedCall();
    }

    private static void TrySetTalkDataSubCharacter(NPCAvatarAITalkData talkData, int mainCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x20 == 0) goto B89;
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.LT) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B83;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B83;

    B11:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B24;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.NPCAvatarAIModel.ForceUpdateSomeCharacterActionFixtureObjective(/* … */);
        if (x8 == 0) goto B23;
        if (x22 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        UnresolvedCall();
        goto B6;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B89;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryShowGuestCentralTweet()
    {
        // Generated implementations: 1, 12 bytes total.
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

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        goto B36;

    B4:
        Mysekai.NPCAvatarPresenter.IsGuestCentralTweetTalkType(/* … */);
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x1 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B23:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        Mysekai.NPCAvatarPresenter.DestroyGuestCentralTweetTransform(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.MysekaiTalkUtility.GetCenterPosition(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B37;
        UnityEngine.Transform.set_position(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B37;
        Mysekai.EventDispatcher.Publish(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();
    }

    private NPCAvatarUpdateActionType TrySomeCharacterCommunication()
    {
        // Generated implementations: 5, 608 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B32:
        return Result();

    B50:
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
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B6:
        Mysekai.NPCAvatarPresenter.CanExecuteSomeCharacterCommunicationMain(/* … */);
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B47;
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 != 0) goto B51;

    B36:
        return Result();

    B47:
        UnresolvedCall();
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 == 0) goto B36;

    B51:
        if (w8 == 0) goto B55;
        if (x21 == 0) goto B56;

    B53:
        if (x20 != 0) goto B59;
        goto B20;

    B55:
        UnresolvedCall();
        if (x21 != 0) goto B53;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B59:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (w8 == 0) goto B63;
        if (x21 == 0) goto B64;

    B61:
        if (x20 != 0) goto B67;
        goto B20;

    B63:
        UnresolvedCall();
        if (x21 != 0) goto B61;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B67:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B77;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B70;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.IsAnyCharacterExecuting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w20 == 0) goto B77;
        if (w21 == 0) goto B78;

    B73:
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<Mysekai.MainCommunicationLowerState>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        goto B44;

    B77:
        return Result();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B45;
        Mysekai.NPCAvatarPresenter.TryStartCommonSomeCharacterTalkOnCommunication(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;

    B44:
        return Result();

    B45:
        return Result();

    B20:
        UnresolvedCall();
    }

    private bool TryStartCommonSomeCharacterTalkOnCommunication()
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
        if (x8 == 0) goto B52;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x31
        if (ArmCondition.GT) goto B52;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x21 == 0) goto B58;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        goto B15;

    B14:
        if (x21 == 0) goto B54;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B14;
        _ = ApiData.MasterMysekaiCharacterTalk.IsCommonSomeCharacterTalk;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B57;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        Mysekai.NPCAvatarPresenter.HasNearGroupMember(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x20 == 0) goto B59;
        UnresolvedCall();
        goto B14;

    B37:
        if (x22 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x21 != 0) goto B61;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B48;
        if (w23 != 0) goto B53;

    B48:
        if (x20 == 0) goto B58;
        if (w1 == 0) goto B52;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B58;
        Mysekai.NPCHFSMController.TryStartCommonSomeCharacterTalk(/* … */);
        goto B53;

    B52:

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B60;

    B55:
        UnresolvedCall();
        goto B60;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B38;
        goto B45;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TryTeleportToNearestCharacterPosition()
    {
        // Generated implementations: 1, 36 bytes total.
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
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B89;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B7;

    B89:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B63;

    B91:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B12:
        goto B14;

    B13:
        if (x22 == 0) goto B63;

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
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x22 == 0) goto B65;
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
        if (x0 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarView.Position;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B13;
        Mysekai.NPCAvatarPresenter.TeleportToNearestMovablePositionWithoutOverlap(/* … */);
        goto B13;

    B51:
        if (x20 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x19 != 0) goto B69;

    B60:
        return;

    B61:
        UnresolvedCall();
        goto B67;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B59;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TutorialResetMoveRest()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void UpdateCurrentSiteType(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B17;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B17:
        UnresolvedCall();
        goto B18;

    B11:

    B18:
        TailJumpIndirect(x4);

    B13:
        UnresolvedCall();
    }

    private void UpdateCurrentStateType(NPCActionStateType stateType)
    {
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.NPCActionModel.UpdateStateType(/* … */);
        // cmp w19, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Time.time;

    B4:
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        // cmp w22, w9
        if (ArmCondition.EQ) goto B35;
        // cmp w22, #4
        if (ArmCondition.EQ) goto B47;
        // cmp w22, #0x14
        if (ArmCondition.NE) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B36;

    B11:
        UnresolvedCall();
        if (x0 != 0) goto B16;

    B42:
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);
        UnresolvedCall();
        // cmp w19, #4
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B46:
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        goto B16;

    B47:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w22, #0x13
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B24;
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        Mysekai.NPCAvatarPresenter.SetNavMesh(/* … */);

    B24:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        Mysekai.NPCAvatarPresenter.HasAutoMoveIntent(/* … */);
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B38;
        Mysekai.NPCAvatarModel.GetCurrentMoveTypeMotionName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B32:
        Mysekai.NPCAvatarPresenter.SendNPCStateChangesData(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        CallIndirect(x9);

    B35:
        return;

    B36:
        UnresolvedCall();
        if (x0 != 0) goto B16;
        goto B42;

    B38:
        UnresolvedCall();
    }

    private void UpdateFreeLockOnIK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B3;

    B25:
        // cmp w9, #1
        if (ArmCondition.NE) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B14;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B34;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B31:
        if (x8 != 0) goto B16;
        goto B20;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharacterIsEnableIK);

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B35:
        if (x0 == 0) goto B23;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);
        if (x8 == 0) goto B20;

    B16:
        if (x8 == 0) goto B20;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        return;

    B20:
        Mysekai.NPCAvatarPresenter.TrySetIKTargetPlayer(/* … */);
        Mysekai.NPCAvatarPresenter.TryResetFreeLockOnIK(/* … */);
        Mysekai.NPCAvatarPresenter.IsEnableFreeLockOnIK(/* … */);
        if (w0 == 0) goto B3;
        Mysekai.NPCAvatarPresenter.SetIKTargetNpc(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetIKTargetFixture);

    B23:
        UnresolvedCall();
    }

    private void UpdateIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarView.IsWaitMoveIK;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B7:
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B11;

    B8:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B10:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B8;

    B11:
        _ = UnityEngine.Time.deltaTime;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B12:
        UnresolvedCall();
    }

    private void UpdateIKState()
    {
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w8, #0x14
        if (ArmCondition.HI) goto B7;
        // tst w8, w9
        if (ArmCondition.NE) goto B24;
        // tst w8, w9
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarView.IsEnabledIK;
        if (w8 == 0) goto B7;

    B24:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateFreeLockOnIK);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharacterIsEnableIK);

    B15:
        UnresolvedCall();
    }

    public void UpdateNpcAvatarFixtureTimelineData(string fixtureAssetBundleName, string fixtureTimelineAssetName, MysekaiUniqueID fixtureUniqueId, int characterUnitId, bool isImmediately, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if (x0 == 0) goto B25;
        TailCall(Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective);

    B25:
        UnresolvedCall();
    }

    private void UpdateNpcDither()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B21;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B21;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetDitherAlpha);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        // cmp w8, #8
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCAvatarView.UpdateDitherAlpha);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateStateMachine()
    {
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.HFSMInlineStateUpdate);
    }

    private bool UsesMaleRotateMotion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        Mysekai.NPCAvatarPresenter.ResolveUsesMaleRotateMotion(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();
    }

    private List<NPCAvatarPresenter> ValidateSubCharacters(NPCAvatarAITalkData talkData, FixtureController fixture)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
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
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B30;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B5;
        if (x9 == 0) goto B32;
        if (x9 == 0) goto B33;
        if (x8 == 0) goto B31;
        // cmp w9, w8
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w9, w11
        if (ArmCondition.LO) goto B22;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B5;

    B22:
        // cmp w9, w11
        if (ArmCondition.LO) goto B24;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B5;

    B24:
        // cmp w9, w11
        if (ArmCondition.LO) goto B26;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B5;

    B26:
        if (x19 == 0) goto B34;
        UnresolvedCall();
        goto B5;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        goto B35;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public NPCActionModel get_ActionModel()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public Vector3 get_Back()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.forward;
        return Result();

    B3:
        UnresolvedCall();
    }

    public NPCActionStateType get_BeforeStateType()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();
    }

    public string get_BirthDayLua()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CharacterUnitId()
    {
        return Result();
    }

    public ICollisionObject get_CollisionObject()
    {
        return Result();
    }

    public string get_CurrentObjectiveName()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public NPCObjectiveType get_CurrentObjectiveType()
    {
        return Result();
    }

    public MysekaiSiteType get_CurrentSiteType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public NPCActionStateType get_CurrentStateType()
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();
    }

    public float get_ElapsedTimeSinceInitialized()
    {
        return Result();
    }

    public bool get_EnableTalk()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public NPCHFSMController get_HFSMController()
    {
        return Result();
    }

    public Transform get_HipTransform()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsEnableTalkIK()
    {
        return Result();
    }

    public bool get_IsEntryStandby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B5:
        return Result();

    B6:
        // cmp x9, x8
        return Result();
    }

    public bool get_IsInFixtureTimeline()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsTalking()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsTweetExpressionLocked()
    {
        return Result();
    }

    public bool get_IsTweeting()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsVisible()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public FixtureController get_LastActionFixture()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        return Result();
    }

    public NPCAvatarModel get_Model()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public NpcBehaviourEditorDebugData get_NpcAvatarDebugData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Vector3 get_Position()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B3:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B5:
        if (w8 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Transform.get_position);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B20:
        UnresolvedCall();
        goto B6;

    B21:
        UnresolvedCall();
    }

    public NPCAvatarAITalkData get_PrevAITalkData()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public Nullable<Vector3> get_ReservedMovePosition()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_TalkData()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public FixtureController get_TargetFixture()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        return Result();
    }

    public MysekaiSiteType get_TargetMoveSiteType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ITimelineNPCView get_TimelineNpcCollisionObject()
    {
        return Result();
    }

    private MysekaiNetworkTransformView get_TransformView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_TweetId()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_UniqueID()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (x8 == 0) goto B14;
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    public IReadOnlyList<MysekaiUniqueID> get_UnmovableFixtureList()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_IsEnableTalkIK(bool value)
    {
        return;
    }

    public void set_IsInFixtureTimeline(bool value)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void set_IsTweetExpressionLocked(bool value)
    {
        return;
    }

    public void set_LastActionFixture(FixtureController value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCActionModel.SetLastActionFixture);

    B3:
        return;
    }

    private void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ReservedMovePosition(Nullable<Vector3> value)
    {
        return;
    }

    public void set_TargetFixture(FixtureController value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCActionModel.SetTargetFixture);

    B3:
        return;
    }

    // Generated implementations without a unique parent method: 4.
}

// Sekai.Mysekai.NPCAvatarAIController
namespace Sekai.Mysekai;

class NPCAvatarAIController
{
    static NPCAvatarAIController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NPCAvatarAIController()
    {
        TailCall(System.Object..ctor);
    }

    private bool CanInterruptTalkData(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B6;

    B6:
        return Result();

    B9:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanRunningAI(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B3;
        if (x9 == 0) goto B10;
        // cmp w9, #4
        if (ArmCondition.NE) goto B11;

    B3:
        return Result();

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B12;
        // cmp w8, #0xe
        return Result();

    B12:
        return Result();

    B10:
        UnresolvedCall();
    }

    private NPCObjectiveBase CreateInterruptTalkObjective(NPCBehaviourReferences reference)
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

    B2:
        if (x19 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w8, #8
        if (ArmCondition.GT) goto B45;
        // cmp w8, #5
        if (ArmCondition.LE) goto B50;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B62;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #8
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSubSomeCharacterCommunicationObjective>(/* … */);
        goto B65;

    B45:
        // cmp w8, #0xc
        if (ArmCondition.LE) goto B53;
        // cmp w8, #0xd
        if (ArmCondition.EQ) goto B66;
        // cmp w8, #0xe
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B63;

    B50:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #5
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        goto B63;

    B53:
        // cmp w8, #9
        if (ArmCondition.EQ) goto B61;
        // cmp w8, #0xc
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSubSomeCharacterFixtureActionCommunicationWhileDoingWait>(/* … */);
        goto B65;

    B62:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSubCharacterFixtureActionObjective>(/* … */);
        goto B65;

    B66:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarRandomWalkObjective>(/* … */);
        goto B65;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B63;

    B29:
        UnresolvedCall();

    B63:
        CallConstructor<Mysekai.NPCObjectiveBase>(/* … */);
        goto B65;

    B15:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B17:
        if (w8 == 0) goto B34;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.NPCAvatarModel.ForceUpdateObjective(/* … */);

    B64:
        UnresolvedCall();
        CallConstructor<Mysekai.NpcAvatarTalkObjective>(/* … */);

    B65:
        return Result();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B36:
        UnresolvedCall();
    }

    private NPCObjectiveBase DecideObjective(NPCBehaviourReferences reference)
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
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B52;
        // cmp w10, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPhotoShotObjective>(/* … */);
        return Result();

    B52:
        Mysekai.NPCAvatarModel.ForceUpdateObjective(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NpcAvatarTalkObjective>(/* … */);
        return Result();

    B9:
        // cmp w9, #8
        if (ArmCondition.EQ) goto B58;
        // cmp w9, #0xd
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();

    B12:
        CallConstructor<Mysekai.NPCObjectiveBase>(/* … */);
        return Result();

    B58:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarNoneTalkObjective>(/* … */);
        return Result();

    B14:
        if (x9 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        Mysekai.NPCAvatarAIController.CreateInterruptTalkObjective(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarAIModel.SetCanInterruptTalkData(/* … */);
        return Result();

    B19:
        if (x8 == 0) goto B22;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarCutSceneObjective>(/* … */);
        return Result();

    B22:
        Mysekai.NPCAvatarAIController.IsAlreadyChangeSiteObjective(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        goto B12;

    B24:
        Mysekai.NPCAvatarAIController.IsAfterEditLayoutReaction(/* … */);
        if (w0 == 0) goto B26;
        UnresolvedCall();
        goto B12;

    B26:
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x9 == 0) goto B40;
        // cmp w9, #0xb
        if (ArmCondition.NE) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B31:
        Mysekai.NPCAvatarAIController.IsAlreadySetSubSomeCharacterWhileDoingWait(/* … */);
        if (w0 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSubSomeCharacterFixtureActionCommunicationWhileDoingWait>(/* … */);
        return Result();

    B33:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B38;
        // cmp w8, #6
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarSubCharacterFixtureActionObjective>(/* … */);
        return Result();

    B38:
        TailCall(Sekai.Mysekai.NPCAvatarAIController.SelectObjective);

    B39:
        UnresolvedCall();
        goto B12;

    B40:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Mysekai.NPCAvatarAIController.TryCancelAndDisposeCurrentObjective(/* … */);
        return;
    }

    private UniTask ExecuteObjectiveAsync(NPCBehaviourReferences reference)
    {
        // Async MoveNext: 1380 bytes, 89 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarAIController.TryCancelAndDisposeCurrentObjective x1
        // Async call: Sekai.Mysekai.NPCObjectiveBase.Dispose x1
        // Generated implementations: 2, 1392 bytes total.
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

    private bool IsAfterEditLayoutReaction(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #0xc
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsAlreadyChangeSiteObjective(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w9, #0xe
        if (ArmCondition.EQ) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, #4
        // ccmp w8, #5, #0, eq
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsAlreadyCutSceneObjective(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #0xf
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsAlreadySetSubSomeCharacterWhileDoingWait(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #9
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsHighPriorityTalkObjective(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #0xd
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsNoneTalkObjective(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #8
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsSelectableObjective(NPCAvatarAITalkType type, NPCBehaviourReferences references)
    {
        // Generated implementations: 6, 560 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        // cmp w20, #8
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B23;
        if (x21 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x21 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B28:
        UnresolvedCall();
    }

    private bool IsTutorialFreeWalkingObjective(NPCBehaviourReferences reference)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #9
        if (ArmCondition.HI) goto B9;
        return Result();

    B9:
        return Result();

    B11:
        UnresolvedCall();
    }

    private UniTask PlayTutorialObjective(NPCBehaviourReferences reference)
    {
        // Async MoveNext: 4540 bytes, 318 blocks, 129 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarAIController.IsHighPriorityTalkObjective x2
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateTutorialRandomWalkObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarCutSceneObjective..ctor x1
        // Async call: Sekai.Mysekai.NPCAvatarTutorialWaitingObjective..ctor x3
        // Async call: Sekai.Mysekai.NPCObjectiveBase..ctor x2
        // Async call: Sekai.Mysekai.NpcAvatarTalkObjective..ctor x2
        // Generated implementations: 2, 4552 bytes total.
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

    private UniTask RestAsync(NPCBehaviourReferences reference)
    {
        // Async MoveNext: 1040 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.NpcAvatarRestObjective..ctor x1
        // Generated implementations: 2, 1052 bytes total.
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

    private NPCObjectiveBase SelectFixtureTalk(NPCBehaviourReferences npcBehaviourReferences)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Random.Range(/* … */);
        _ = ClientConfig.Mysekai.NPCLotteryNoneTalkFixtureActionPercent;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B7;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarModel.ForceUpdateNoneTalkObjective(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarNoneTalkObjective>(/* … */);
        return Result();

    B7:
        UnityEngine.Random.Range(/* … */);
        _ = ClientConfig.Mysekai.NPCLotteryAlreadyReadFixtureTalkPercentWhenHasNotRead;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B11;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarModel.ForceUpdateAlreadyReadTalkFixtureTalk(/* … */);
        goto B18;

    B11:
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarModel.ForceUpdateFixtureCommonTalkObjective(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.NpcAvatarTalkObjective>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private NPCObjectiveBase SelectObjective(NPCBehaviourReferences npcBehaviourReferences)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Random.Range(/* … */);
        _ = ClientConfig.Mysekai.NPCLotteryFixtureTalkPercent;
        // fcmp s0, s9
        if (ArmCondition.LE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B7:
        _ = ClientConfig.Mysekai.NPCLotteryFixtureTalkPercent;
        _ = ClientConfig.Mysekai.NPCLotteryAlreadyReadFixtureTalkPercent;
        // fcmp s0, s9
        if (ArmCondition.GT) goto B20;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarModel.ForceUpdateGeneralTalkObjective(/* … */);
        goto B23;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B20;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.NPCAvatarModel.ForceUpdateYetReadTalkFixtureTalk(/* … */);

    B23:
        UnresolvedCall();
        CallConstructor<Mysekai.NpcAvatarTalkObjective>(/* … */);
        return Result();

    B20:
        TailCall(Sekai.Mysekai.NPCAvatarAIController.SelectFixtureTalk);

    B21:
        UnresolvedCall();
    }

    private void SetInterruptFalse(NPCBehaviourReferences references)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetCanInterruptTalkData);

    B4:
        UnresolvedCall();
    }

    private void SetUp(NPCBehaviourReferences reference)
    {
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarAIModel.ForceUpdateEntrySiteObjective(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarAIModel.SetCanInterruptTalkData(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetImmediatelyExecuteNextObjective);

    B9:
        UnresolvedCall();
    }

    public UniTaskVoid StartAIAsync(NPCBehaviourReferences reference, CancellationToken disposeCancellationToken)
    {
        // Async MoveNext: 4136 bytes, 278 blocks, 120 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarAIController.DecideObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarAIController.SetUp x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateTutorialRandomWalkObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.ForceUpdateObjective x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 4148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void TryCancel(out bool isCanceled, Func<bool> isEnableCancel)
    {
        TailCall(Sekai.Mysekai.NPCAvatarAIController.TryCancelAndDisposeCurrentObjective);
    }

    private void TryCancelAndDisposeCurrentObjective(out bool isCanceled, Func<bool> isEnableCancel)
    {
        if (x2 == 0) goto B2;
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B19;
        Mysekai.NPCObjectiveBase.TryCancel(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B9;
        Mysekai.NPCObjectiveBase.Dispose(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B21;

    B8:
        UnresolvedCall();
        goto B21;

    B9:
        UnresolvedCall();
        goto B21;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask TryRest(NPCBehaviourReferences reference)
    {
        // Async MoveNext: 1356 bytes, 90 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetImmediatelyExecuteNextObjective x2
        // Generated implementations: 2, 1368 bytes total.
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

    private bool WithInTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public string get_CurrentObjectiveName()
    {
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool get_DebugEnableRest()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_DebugEnableRest(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}

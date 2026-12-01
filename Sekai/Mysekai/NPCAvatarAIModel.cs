// Sekai.Mysekai.NPCAvatarAIModel
namespace Sekai.Mysekai;

class NPCAvatarAIModel
{
    public NPCAvatarAIModel()
    {
        TailCall(System.Object..ctor);
    }

    public void ChangeFixtureCommonTalkObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateCommonFixtureActionAITalkData(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x1 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x22 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B29;
        goto B30;

    B28:
        goto B31;

    B29:

    B30:

    B31:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void ClearAITalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (w8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);
        UnresolvedCall();

    B12:
        if (x8 != 0) goto B21;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B21:
        return;

    B22:
        TailJumpIndirect(x3);

    B23:
        UnresolvedCall();
    }

    private void ForceInterruptNoneTalkFixtureAction(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIModel.<>c__DisplayClass136_0>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B31;
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.LastActionFixture;
        // cmp x21, x0
        if (ArmCondition.EQ) goto B31;
        if (x0 == 0) goto B16;
        Mysekai.NPCAvatarPresenter.CanReachAssignedActionPoint(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B16;
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        UnresolvedCall();
        Mysekai.FixtureController.TryReserve(/* … */);
        if (w0 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B17;
        Mysekai.NPCHFSMController.ForceInterruptWithUpperState(/* … */);
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.NPCActionModel.SetSkipNextRest);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B33;
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        Mysekai.FixtureController.Unreserve(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B30;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        goto B33;
        UnresolvedCall();
        goto B34;
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);

    B30:
        CP.LogUtility.LogException(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B11;
        goto B12;

    B11:

    B12:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B13:
        return;

    B8:
        UnresolvedCall();
    }

    public void ForceUpdateAfterEditReactionObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.AfterEditReactionLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B4:
        return;
    }

    public void ForceUpdateAlreadyReadTalkFixtureTalk()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if (x20 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterruptWithLowerStateOverride);

    B38:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiTalkUtility.LotteryAlreadyReadTalkId(/* … */);
        if (w21 == 0) goto B15;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B42;
        goto B43;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B45;
        goto B46;

    B42:

    B43:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B44:
        return;

    B45:

    B46:
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B25:
        UnresolvedCall();
    }

    public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData talkData)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B6;
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B6:
        return;

    B11:
        UnresolvedCall();
    }

    public void ForceUpdateCutSceneObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.CutSceneLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B9:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateCutSceneTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public void ForceUpdateEntrySiteObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.EntrySiteLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B9:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateEntrySiteTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public void ForceUpdateGeneralTalkObjective()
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
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B67;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterrupt);

    B67:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B19;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarPresenter.GetAIModelForCreateTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        if (x0 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B74;
        goto B75;

    B19:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B21:
        if (w8 == 0) goto B47;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        goto B73;

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B29:
        if (w8 == 0) goto B51;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);

    B35:
        return;

    B36:
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B38:
        if (w8 == 0) goto B55;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:

    B73:
        TailCall(CP.LogUtility.LogError);

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B74:

    B75:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B57:
        UnresolvedCall();
    }

    public void ForceUpdateGreetingObjective(NPCAvatarPresenter target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.GreetingLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateGreetingObjective);
    }

    public void ForceUpdateHighPriorityFixtureReactionObjective(MasterMysekaiCharacterTalk talk, FixtureController targetFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B8;
        Mysekai.FixtureController.TryReserve(/* … */);
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B9;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 != 0) goto B10;
        goto B15;

    B8:
        return;

    B9:
        if (x0 == 0) goto B15;

    B10:
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B13;
        Mysekai.NPCActionModel.SetPendingTalkData(/* … */);

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.HighPriorityFixtureReactionLowerState>(/* … */);
        if (x24 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B15:
        UnresolvedCall();
    }

    public void ForceUpdateNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
    {
        if (x8 == 0) goto B17;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceInterruptNoneTalkFixtureAction);

    B17:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    public bool ForceUpdateNoneTalkObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<Mysekai.IdleLowerState>(/* … */);
        Mysekai.NPCHFSMController.ForceTransitionToLower(/* … */);
        goto B12;

    B11:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B12:

    B13:
        return Result();
    }

    public void ForceUpdateObjective()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B2;
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        return;

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjective);

    B6:
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterrupt);
    }

    public void ForceUpdateObjectiveByImmediatelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x26 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.ImmediatelyTimelineLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveImmediattelyFixtureTimeline);
    }

    public void ForceUpdatePhotoShotObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B9:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreatePhotoShotTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public void ForceUpdateRandomWalkBackTalkData()
    {
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterrupt);

    B15:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateRandomWalkBackTalkData(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B17;
        goto B18;

    B17:

    B18:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    public bool ForceUpdateReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 7, 592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIModel.<>c__DisplayClass134_0>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIModel.<>c__DisplayClass134_1>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B56;
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        if (x0 != 0) goto B57;
        goto B75;

    B55:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B65;
        goto B27;

    B56:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        if (x0 == 0) goto B75;

    B57:
        Mysekai.FixtureController.TryReserve(/* … */);
        if (w0 == 0) goto B75;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        Mysekai.NPCAvatarPresenter.GetActionPointPositionFromTalkData(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B72;
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B73;
        goto B27;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B27;

    B65:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B22;
        Mysekai.NPCAvatarAIModel.GetNpcAvatarPresenters(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x27 == 0) goto B27;
        Mysekai.NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(/* … */);
        goto B71;

    B22:
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(/* … */);

    B71:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        goto B74;

    B72:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B27;

    B73:
        Mysekai.NPCHFSMController.ForceInterruptWithUpperState(/* … */);

    B74:

    B75:
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
    {
        // Generated implementations: 4, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B102;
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

    B102:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIModel.<>c__DisplayClass116_0>(/* … */);
        if (x21 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B105;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterruptWithLowerStateOverride);

    B105:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        if (x8 == 0) goto B54;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        // cmp w8, w21
        if (ArmCondition.LE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B54;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x8 == 0) goto B54;
        Mysekai.NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        goto B111;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B112;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B19:
        if (w8 == 0) goto B52;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B29;

    B27:
        if (w8 == 0) goto B44;

    B28:
        CP.LogUtility.LogError(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        goto B27;

    B44:
        UnresolvedCall();
        goto B28;

    B110:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B111:
        return;

    B112:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B54:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B111;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceUpdateTutorialRandomWalkObjective(int defaultTalkId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        if (x0 == 0) goto B55;
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);
        if (x0 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x21 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B53;
        goto B54;

    B52:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B31;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B10;
        goto B31;

    B53:

    B54:
        Mysekai.NPCAvatarAIModel.SetAITalkDataDirectly(/* … */);

    B55:
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterrupt);

    B9:
        CallIndirect(x8);
        if (x21 == 0) goto B31;

    B10:
        Mysekai.AvatarDataStore.IsExistNPC(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        if (w8 == 0) goto B16;
        Mysekai.MysekaiTalkUtility.LotteryTalkId(/* … */);
        if (w0 != 0) goto B17;
        goto B57;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryTalkId(/* … */);
        if (w0 == 0) goto B57;

    B17:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x32
        if (ArmCondition.LT) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);
        if (x0 == 0) goto B15;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B61;
        goto B62;

    B61:

    B62:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B28:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 != 0) goto B21;

    B15:
        return;

    B31:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x14
        if (ArmCondition.EQ) goto B22;
        if (x0 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B24;

    B22:
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCLowerStateBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B26:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (x23 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B27;

    B8:

    B27:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B10:
        UnresolvedCall();
    }

    public void ForceUpdateYetReadTalkFixtureTalk()
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x20 == 0) goto B65;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceInterruptWithLowerStateOverride);

    B65:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 == 0) goto B67;
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B68;
        goto B5;

    B67:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B68;

    B5:
        if (w8 == 0) goto B53;
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 == 0) goto B30;

    B68:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B41;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B70;
        if (x22 != 0) goto B71;
        goto B13;

    B70:
        UnresolvedCall();
        if (x22 != 0) goto B71;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B71:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x2 == 0) goto B74;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 != 0) goto B22;
        goto B78;

    B74:
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B78;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 == 0) goto B76;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B76;
        goto B77;

    B76:

    B77:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B78:
        return;

    B53:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 != 0) goto B68;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x21 == 0) goto B81;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B81;
        goto B82;

    B81:

    B82:
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B41:
        UnresolvedCall();
    }

    private Nullable<Vector3> GetCurrentSiteDoorPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        // cmp w8, #3
        if (ArmCondition.HI) goto B15;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B23;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 != 0) goto B15;
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B20;
        goto B23;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B16;

    B15:
        return Result();

    B16:
        if (x19 == 0) goto B23;
        if (x0 != 0) goto B22;
        goto B23;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B20:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;

    B22:
        _ = UnityEngine.Transform.position;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    private List<NPCAvatarPresenter> GetNpcAvatarPresenters(MasterMysekaiCharacterTalkSomeCharacterTalk someCharacterTalkTimeLine)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B19;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B19;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (x20 == 0) goto B13;
        if (ArmCondition.LT) goto B18;
        goto B10;

    B22:
        // cmp x23, x8
        if (ArmCondition.GE) goto B18;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        goto B22;

    B13:
        if (ArmCondition.LT) goto B18;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 != 0) goto B19;
        // cmp x23, x8
        if (ArmCondition.LT) goto B15;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public void Reset()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        return;
    }

    private void ResetAITalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B15;
        if (x22 == 0) goto B27;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);

    B15:
        if (x0 == 0) goto B26;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B26;
        if (x22 == 0) goto B27;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        Mysekai.FixtureController.ReleaseActionSlot(/* … */);

    B26:
        UnresolvedCall();
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
    }

    private void RetainPrevTalkData()
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        return;
    }

    private void SetAITalkData(NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B171;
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

    B171:
        if (x19 == 0) goto B92;
        UnresolvedCall();
        if (x0 == 0) goto B66;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B183;
        if (x0 == 0) goto B66;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x23 == 0) goto B66;
        if (x9 == 0) goto B56;

    B177:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B177;

    B56:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B59;
        goto B66;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();

    B150:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B66;
        _ = MasterGameCharacter.FullName;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B187;
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B25:
        if (w8 == 0) goto B64;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B105:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B181;
        UnresolvedCall();

    B181:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        UnresolvedCall();

    B183:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 != 0) goto B111;

    B49:
        return;

    B58:
        CallIndirect(x8);
        if (x8 == 0) goto B66;

    B59:
        if (x22 == 0) goto B66;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B49;

    B111:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(/* … */);
        if (x21 == 0) goto B66;
        if (x9 == 0) goto B41;

    B114:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B114;

    B41:
        UnresolvedCall();
        goto B186;

    B47:

    B186:
        CallIndirect(x8);
        return;

    B187:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B105;
        goto B28;

    B66:
        UnresolvedCall();
    }

    public void SetAITalkDataDirectly(NPCAvatarAITalkData talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(/* … */);
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B15;

    B13:
        return;

    B14:

    B15:
        TailJumpIndirect(x4);

    B16:
        UnresolvedCall();
    }

    public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    public void SetGreeting(bool isGreeting)
    {
        return;
    }

    public void SetHFSMController(NPCHFSMController controller, NPCAvatarPresenter presenter, NPCAvatarModel model)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetIsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)
    {
        return;
    }

    public void SetIsTalking(bool input)
    {
        return;
    }

    public void SetPhotoShotMode(bool isPhotoShotMode)
    {
        return;
    }

    public void SetRecalcucatePathAndMove(bool isReCalcucatePathAndMove)
    {
        return;
    }

    public void SetSiteChangeObjective(NPCAvatarPresenter presenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if (x8 == 0) goto B35;
        Mysekai.NPCAvatarAIModel.GetCurrentSiteDoorPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCUpperStateBase>(/* … */);
        if (x20 == 0) goto B22;
        Mysekai.NPCHFSMController.ForceInterruptWithUpperState(/* … */);
        return;

    B35:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.HI) goto B36;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B22;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B36:
        return;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B22;
        if (x0 != 0) goto B37;
        goto B22;

    B11:
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B22;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B22;

    B19:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;

    B37:
        _ = UnityEngine.Transform.position;
        Mysekai.NPCAvatarAITalkData.CreateCharacterChangeSiteTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B22:
        UnresolvedCall();
    }

    public void SetSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
    {
        return;
    }

    public void SetTutorialForceOccurRandomMove(bool state)
    {
        return;
    }

    public void SetTweetId(MasterMysekaiCharacterTalk masterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B9;
        return;

    B9:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetTweetId(int tweetId)
    {
        return;
    }

    public void SetTweetType(NPCAvatarTweetStateType type)
    {
        // cmp w1, #3
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.Time.time;

    B3:
        return;
    }

    public void Setup(int characterUnitId, float updateInterval, float pauseMilliSeconds, ITalkCharacter talkCharacter)
    {
        UnresolvedCall();
        return;
    }

    private bool ShouldNormalizeToIdleBeforeTutorialWait()
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x14
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        return Result();

    B5:
        UnresolvedCall();
    }

    public void UpdateCommunicationWhileDoingWaitType(NPCAvatarCommunicationWhileDoingWaitType type)
    {
        return;
    }

    public void UpdateCurrentSiteType(MysekaiSiteType siteType)
    {
        return;
    }

    private void UpdateCutSceneObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateCutSceneTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    private void UpdateGreetingObjective(NPCAvatarPresenter target)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateGreetingTalkData(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B14;
        goto B15;

    B14:

    B15:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    private void UpdateObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkData(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B15;
        goto B16;

    B15:

    B16:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    private void UpdateObjective(MysekaiUniqueID fixtureUID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIModel.<>c__DisplayClass101_0>(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B42;
        Mysekai.FixtureController.GetMotionArea(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B9:
        if (w8 == 0) goto B54;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B11:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        TailCall(CP.LogUtility.LogError);

    B63:
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        Mysekai.MysekaiTalkUtility.LotteryTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B27;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B48;

    B26:

    B27:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B42;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B37;
        Mysekai.NPCAvatarAIModel.GetNpcAvatarPresenters(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B42;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x27 == 0) goto B42;
        Mysekai.NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(/* … */);
        goto B41;

    B37:
        if (x8 == 0) goto B42;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(/* … */);

    B41:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        return;

    B42:
        UnresolvedCall();
    }

    public void UpdateObjectiveBirthdayParty(NPCAvatarPresenter targetCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<Mysekai.BirthdayPartyLowerState>(/* … */);
        TailCall(Sekai.Mysekai.NPCHFSMController.ForceTransitionToLower);

    B13:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateBirthdayTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateObjectiveImmediattelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> characters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.FixtureManager.GetFixture(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiCharacterTalkFixtureTimeline>(/* … */);
        if (x26 == 0) goto B12;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateImmediatelyTimelineTalkData(/* … */);
        if (x0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B20;
        goto B21;

    B20:

    B21:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B12:
        UnresolvedCall();
    }

    private void UpdatePhotoShotObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreatePhotoShotTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public NPCAvatarAITalkData get_AITalkData()
    {
        return Result();
    }

    public NPCAvatarInterruptData get_CanInterruptTalkData()
    {
        return Result();
    }

    public int get_CharacterUnitId()
    {
        return Result();
    }

    public NPCAvatarCommunicationWhileDoingWaitType get_CommunicationWhileDoingWaitType()
    {
        return Result();
    }

    public MysekaiSiteType get_CurrentSiteType()
    {
        return Result();
    }

    public int get_DefaultTutorialTalkId()
    {
        return Result();
    }

    public bool get_IsEnableGreeting()
    {
        return Result();
    }

    public bool get_IsOverPrioritySomeCharacter()
    {
        return Result();
    }

    public bool get_IsPhotoShotMode()
    {
        return Result();
    }

    public bool get_IsReCalcucatePathAndMove()
    {
        return Result();
    }

    public bool get_IsResting()
    {
        return Result();
    }

    public bool get_IsTalking()
    {
        return Result();
    }

    public float get_LastTweetCompletedTime()
    {
        return Result();
    }

    public NPCAvatarSomeCharacterCommunicationStateType get_NpcAvatarSomeCharacterCommunicationStateType()
    {
        return Result();
    }

    public NPCAvatarTweetStateType get_NpcAvatarTweetStateType()
    {
        return Result();
    }

    public float get_PauseTime()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_PrevAITalkData()
    {
        return Result();
    }

    public int get_TweetId()
    {
        return Result();
    }

    public float get_UpdateInterval()
    {
        return Result();
    }

    private void set_AITalkData(NPCAvatarAITalkData value)
    {
        TailCall(Unresolved);
    }

    private void set_CanInterruptTalkData(NPCAvatarInterruptData value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterUnitId(int value)
    {
        return;
    }

    private void set_CommunicationWhileDoingWaitType(NPCAvatarCommunicationWhileDoingWaitType value)
    {
        return;
    }

    private void set_CurrentSiteType(MysekaiSiteType value)
    {
        return;
    }

    private void set_IsEnableGreeting(bool value)
    {
        return;
    }

    private void set_IsOverPrioritySomeCharacter(bool value)
    {
        return;
    }

    private void set_IsPhotoShotMode(bool value)
    {
        return;
    }

    private void set_IsReCalcucatePathAndMove(bool value)
    {
        return;
    }

    private void set_IsResting(bool value)
    {
        return;
    }

    private void set_IsTalking(bool value)
    {
        return;
    }

    private void set_LastTweetCompletedTime(float value)
    {
        return;
    }

    private void set_NpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType value)
    {
        return;
    }

    private void set_NpcAvatarTweetStateType(NPCAvatarTweetStateType value)
    {
        return;
    }

    private void set_PauseTime(float value)
    {
        return;
    }

    private void set_PrevAITalkData(NPCAvatarAITalkData value)
    {
        TailCall(Unresolved);
    }

    private void set_TweetId(int value)
    {
        return;
    }

    private void set_UpdateInterval(float value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}

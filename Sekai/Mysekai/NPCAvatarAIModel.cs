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
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B21;

    B21:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void ChangeFixtureCommonTalkObjective(int fixtureId, MasterMysekaiCharacterTalk masterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B29;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x3 == 0) goto B16;
        if (x21 == 0) goto B29;
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B13;

    B13:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        UnresolvedCall();
        goto B24;

    B16:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if (w8 == 0) goto B27;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B29:
        UnresolvedCall();
    }

    public void DebugChangeCommonTalkObjective(int talkId)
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
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.GetAIModelForCreateTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B10:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B12:
        if (w8 == 0) goto B29;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B26;

    B18:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B20:
        if (w8 == 0) goto B33;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B35:
        UnresolvedCall();
    }

    public void DebugChangeFixtureActionObjective(int fixtureId)
    {
        // Generated implementations: 1, 52 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.FixtureManager.GetTargetSiteFixtures(/* … */);
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiTalkUtility.DebugLotteryTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMysekaiFixtureTimelinesByGroupId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        UnresolvedCall();
        goto B31;

    B23:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B25:
        if (w8 == 0) goto B34;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B36:
        UnresolvedCall();

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    public void DebugChangeNoneTalkFixtureActionObjective(int fixtureId)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B7;

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    public void ForceUpdateAlreadyReadTalkFixtureTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiTalkUtility.LotteryAlreadyReadTalkId(/* … */);
        if (w21 == 0) goto B15;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B14;

    B14:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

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
        if (x20 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B29;

    B29:
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B25:
        UnresolvedCall();
    }

    public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData talkData)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B16:
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 == 0) goto B6;

    B13:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B6:
        return;

    B17:
        Mysekai.NPCAvatarAITalkDataFactory.TryCreateWaitingWithCommunicationTalkData(/* … */);
        if (w0 != 0) goto B13;
        goto B6;

    B11:
        UnresolvedCall();
    }

    public void ForceUpdateCutSceneObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateCutSceneTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public void ForceUpdateEntrySiteObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateEntrySiteTalkData(/* … */);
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
        if (x0 == 0) goto B16;

    B16:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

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
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B44;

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
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:

    B44:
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
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateGreetingObjective);
    }

    public void ForceUpdateNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    public bool ForceUpdateNoneTalkObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B2:
        // cmp x20, #0
        return Result();
    }

    public void ForceUpdateObjective()
    {
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B2;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjective);

    B2:
        return;
    }

    public void ForceUpdateObjectiveByImmediatelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveImmediattelyFixtureTimeline);
    }

    public void ForceUpdatePhotoShotObjective()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreatePhotoShotTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);
    }

    public void ForceUpdateRandomWalkBackTalkData()
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateRandomWalkBackTalkData(/* … */);
        if (x0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B7;

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    public void ForceUpdateReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)
    {
        // Generated implementations: 4, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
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

    B33:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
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
        if (x8 != 0) goto B34;
        goto B27;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B27;

    B34:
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
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x27 == 0) goto B27;
        Mysekai.NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(/* … */);
        goto B26;

    B22:
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(/* … */);

    B26:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        return;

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
        // Generated implementations: 3, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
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
        if (x24 == 0) goto B54;
        if (x0 == 0) goto B71;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B78;

    B71:
        if (x8 != 0) goto B79;
        goto B54;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B75:
        UnresolvedCall();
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
        if ((w0 & (1UL << 0)) == 0) goto B77;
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

    B77:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B49;

    B78:
        if (x8 == 0) goto B54;

    B79:
        Mysekai.NPCAvatarAITalkDataFactory.CreateSomeCharacterFixtureTimelineAITalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B49:
        return;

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
        if (x19 == 0) goto B49;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceUpdateTutorialRandomWalkObjective(int defaultTalkId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        goto B19;

    B15:
        return;

    B16:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryTalkId(/* … */);
        if (w0 == 0) goto B19;

    B17:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0x32
        if (ArmCondition.LT) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);
        if (x0 == 0) goto B31;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B27;

    B27:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B28:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.MysekaiTalkUtility.GetRandomCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 != 0) goto B21;

    B31:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        goto B12;

    B8:

    B12:
        CallIndirect(x8);
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B10:
        UnresolvedCall();
    }

    public void ForceUpdateYetReadTalkFixtureTalk()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 == 0) goto B48;
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B50;
        goto B5;

    B48:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryNotYetReadFixtureTalkId(/* … */);
        if (w0 != 0) goto B50;

    B5:
        if (w8 == 0) goto B53;
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 == 0) goto B30;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if (x0 == 0) goto B41;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B52;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Mysekai.MysekaiTalkUtility.GetTargetCharacterTalkFixture(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 != 0) goto B22;
        goto B41;

    B52:
        Mysekai.NPCAvatarAITalkDataFactory.CreateAITalkDataByTalkId(/* … */);
        if (x0 == 0) goto B41;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B28;

    B28:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        return;

    B53:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.LotteryReadTalkId(/* … */);
        if (w0 != 0) goto B50;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x21 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B54;

    B54:
        Mysekai.NPCAvatarAITalkDataFactory.CreateGeneralTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B41:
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
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B38;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x21 == 0) goto B38;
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

    B38:
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x21 == 0) goto B26;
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

    private void SetAITalkData(NPCAvatarAITalkData talkData)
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

    B2:
        if (x20 == 0) goto B92;
        UnresolvedCall();
        if (x22 == 0) goto B66;
        if (x0 == 0) goto B110;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B110;
        if (x8 == 0) goto B110;
        if (x22 == 0) goto B66;
        if (x0 == 0) goto B90;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B117;

    B90:
        if (x23 != 0) goto B118;
        goto B66;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:
        // cmp w8, #1
        if (ArmCondition.NE) goto B98;
        if (x21 == 0) goto B66;
        _ = Mysekai.NPCAvatarPresenter.CurrentObjectiveName;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B101;
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialWaitingTalkData(/* … */);
        goto B46;

    B98:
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
        if (x8 == 0) goto B104;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B105;
        goto B28;

    B101:
        _ = Mysekai.NPCAvatarPresenter.CurrentObjectiveName;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterMysekaiTutorialCharacterTalk(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateTutorialFreeWalkTalkData(/* … */);

    B46:
        TailCall(Unresolved);

    B104:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B25:
        if (w8 == 0) goto B64;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B105:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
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

    B110:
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
        goto B116;

    B47:

    B116:
        CallIndirect(x8);

    B49:
        return;

    B117:
        if (x23 == 0) goto B66;

    B118:
        if (x9 == 0) goto B56;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B72;

    B56:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B59;
        goto B66;

    B58:
        CallIndirect(x8);
        if (x8 == 0) goto B66;

    B59:
        if (x22 == 0) goto B66;
        Mysekai.FixtureController.SetNPCOnlyTalkUsingFlag(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 != 0) goto B111;
        goto B49;

    B66:
        UnresolvedCall();
    }

    public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    public void SetGreeting(bool isGreeting)
    {
        return;
    }

    public void SetImmediatelyExecuteNextObjective(bool enable)
    {
        return;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        if (w8 == 0) goto B7;
        // cmp w8, #3
        if (ArmCondition.HI) goto B6;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B22;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        return;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B22;
        if (x0 != 0) goto B24;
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

    B24:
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
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B6;

    B6:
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
        return;
    }

    public void Setup(int characterUnitId, float updateInterval, float pauseMilliSeconds, ITalkCharacter talkCharacter)
    {
        UnresolvedCall();
        return;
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
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B7;

    B7:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        return;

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
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B7;

    B7:
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B8:
        UnresolvedCall();
    }

    private void UpdateObjective(MysekaiUniqueID fixtureUID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B45;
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

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B42;
        Mysekai.FixtureController.GetMotionArea(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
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

    B51:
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
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateFixtureAITalkData(/* … */);

    B41:
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        return;

    B42:
        UnresolvedCall();
    }

    public void UpdateObjective(NPCObjectiveBase objectiveBase)
    {
        TailCall(Unresolved);
    }

    public void UpdateObjectiveBirthdayParty(NPCAvatarPresenter targetCharacter)
    {
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateBirthdayTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);
    }

    private void UpdateObjectiveImmediattelyFixtureTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> characters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (x21 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B11;

    B11:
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

    public NPCObjectiveBase get_CurrentNPCObjective()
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

    public bool get_ImmediatelyExecuteNextObjective()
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

    private void set_ImmediatelyExecuteNextObjective(bool value)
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

    // Generated implementations without a unique parent method: 5.
}

// Sekai.Mysekai.NPCAvatarModel
namespace Sekai.Mysekai;

class NPCAvatarModel
{
    static NPCAvatarModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NPCAvatarModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void ClearUnmovableFixtureList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void CompleteRest()
    {
        return;
    }

    public void DebugForceUpdateFixtureActionObjective(int targetFixtureId)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.DebugChangeFixtureActionObjective);

    B6:
        UnresolvedCall();
    }

    public void DebugForceUpdateFixtureNoneTalkActionObjective(int targetFixtureId)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.DebugChangeNoneTalkFixtureActionObjective);

    B6:
        UnresolvedCall();
    }

    public void DebugUpdateCommonTalkObjective(int targetTalkId)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.DebugChangeCommonTalkObjective);

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        return;
    }

    public void ForceUpdateAlreadyReadTalkFixtureTalk()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateAlreadyReadTalkFixtureTalk);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateBirthdayWaitTalk(NPCAvatarPresenter targetNPC)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveBirthdayParty);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateCutSceneObjective()
    {
        if (x19 == 0) goto B10;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreateCutSceneTalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetAITalkData);

    B10:
        UnresolvedCall();
    }

    public void ForceUpdateFixtureCommonTalkObjective()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ChangeFixtureCommonTalkObjective);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateFixtureCommonTalkObjective(int targetFixtureId, MasterMysekaiCharacterTalk masterTalk)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ChangeFixtureCommonTalkObjective);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateGeneralTalkObjective()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateGeneralTalkObjective);

    B6:
        UnresolvedCall();
    }

    public bool ForceUpdateNoneTalkObjective()
    {
        if (x19 == 0) goto B14;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkDataFactory.CreateNoneTalkData(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B13:
        // cmp x20, #0
        return Result();

    B14:
        UnresolvedCall();
    }

    public void ForceUpdateObjective()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if (x19 == 0) goto B19;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjective);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if (x25 == 0) goto B10;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveImmediattelyFixtureTimeline);

    B10:
        UnresolvedCall();
    }

    public void ForceUpdateRandomWalkBackTalkData()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateRandomWalkBackTalkData);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateSomeCharacterActionFixtureObjective);

    B6:
        UnresolvedCall();
    }

    public void ForceUpdateYetReadTalkFixtureTalk()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateYetReadTalkFixtureTalk);

    B6:
        UnresolvedCall();
    }

    public string GetCurrentMoveTypeMotionName()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B6;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public float GetMoveSpeed(NPCAvatarMoveSpeedType moveSpeedType)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B6;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public NPCRandomMoveRange GetRandomMoveDistance()
    {
        if (x8 == 0) goto B5;
        // cmp w9, #3
        if (ArmCondition.HS) goto B3;
        _ = ClientConfig.Mysekai.CharacterRandomMoveMinDistanceInRoom;
        _ = ClientConfig.Mysekai.CharacterRandomMoveMaxDistanceInRoom;
        goto B4;

    B3:
        _ = ClientConfig.Mysekai.CharacterRandomMoveMinDistance;
        _ = ClientConfig.Mysekai.CharacterRandomMoveMaxDistance;

    B4:
        CallConstructor<Mysekai.NPCRandomMoveRange>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ResetMoveRestFlag()
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void SetBirthdayLua(string lua)
    {
        TailCall(Unresolved);
    }

    public void SetCompleteFirstTalk()
    {
        return;
    }

    public void SetEnableStopWhenIdleState(bool state)
    {
        return;
    }

    public void SetIsTweeting(bool tweetEventState)
    {
        return;
    }

    public void SetLastSomeCharacterCommunicationTime(float lastSomeCharacterCommunicationTime)
    {
        return;
    }

    public void SetPhotoShotMode(bool isPhotoShotMode)
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void SetSiteChangeObjective(NPCAvatarPresenter npc)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetSiteChangeObjective);

    B6:
        UnresolvedCall();
    }

    public void SetSiteChangingFlag(bool isSiteChanging)
    {
        return;
    }

    public void SetTalkEnable(bool state)
    {
        return;
    }

    public void SetVisible(bool state)
    {
        return;
    }

    public void SetVisitCount(int visitCount)
    {
        return;
    }

    public void Setup(int characterUnitId, float updateInterval, float pauseSeconds, ITalkCharacter talkCharacter, MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion, int visitCount)
    {
        if (x22 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B2:
        UnresolvedCall();
    }

    public void TryAddUnmovableFixture(MysekaiUniqueID fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void UpdateCurrentMoveSpeedType(NPCAvatarMoveSpeedType moveSpeedType)
    {
        return;
    }

    public void UpdateCurrentSiteType(MysekaiSiteType siteType)
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void UpdateTargetSiteType(MysekaiSiteType targetSiteType)
    {
        return;
    }

    public NPCAvatarAIModel get_AIModel()
    {
        return Result();
    }

    public string get_BirthdayLua()
    {
        return Result();
    }

    public int get_CharacterUnitId()
    {
        return Result();
    }

    private NPCAvatarMoveSpeedType get_CurrentMoveSpeedType()
    {
        return Result();
    }

    public MysekaiSiteType get_CurrentSiteType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool get_EnableSendReadAPI()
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

    public bool get_EnableStopWhenIdleState()
    {
        return Result();
    }

    public bool get_IsCompleteFirstTalk()
    {
        return Result();
    }

    public bool get_IsDisposed()
    {
        return Result();
    }

    public bool get_IsEnableTalk()
    {
        return Result();
    }

    public bool get_IsInFixtureTimeline()
    {
        return Result();
    }

    public bool get_IsRestCompleted()
    {
        return Result();
    }

    public bool get_IsSiteChanging()
    {
        return Result();
    }

    public bool get_IsTweeting()
    {
        return Result();
    }

    public bool get_IsVisible()
    {
        return Result();
    }

    public bool get_IsWaitingMove()
    {
        return Result();
    }

    public float get_LastSomeCharacterCommunicationTime()
    {
        return Result();
    }

    public MysekaiSiteType get_TargetMoveSiteType()
    {
        return Result();
    }

    public IReadOnlyList<MysekaiUniqueID> get_UnmovableFixtureList()
    {
        return Result();
    }

    public int get_VisitCount()
    {
        return Result();
    }

    private void set_BirthdayLua(string value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterUnitId(int value)
    {
        return;
    }

    private void set_CurrentMoveSpeedType(NPCAvatarMoveSpeedType value)
    {
        return;
    }

    private static void set_EnableSendReadAPI(bool value)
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

    private void set_IsCompleteFirstTalk(bool value)
    {
        return;
    }

    private void set_IsDisposed(bool value)
    {
        return;
    }

    private void set_IsEnableTalk(bool value)
    {
        return;
    }

    public void set_IsInFixtureTimeline(bool value)
    {
        return;
    }

    private void set_IsRestCompleted(bool value)
    {
        return;
    }

    private void set_IsSiteChanging(bool value)
    {
        return;
    }

    private void set_IsVisible(bool value)
    {
        return;
    }

    public void set_IsWaitingMove(bool value)
    {
        return;
    }

    private void set_LastSomeCharacterCommunicationTime(float value)
    {
        return;
    }

    private void set_TargetMoveSiteType(MysekaiSiteType value)
    {
        return;
    }

    private void set_VisitCount(int value)
    {
        return;
    }

}

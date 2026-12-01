// Sekai.Mysekai.NPCAvatarAITalkData
namespace Sekai.Mysekai;

class NPCAvatarAITalkData
{
    private NPCAvatarAITalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public static NPCAvatarAITalkData ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(NPCAvatarAITalkDataPayload payload)
    {
        // Generated implementations: 2, 108 bytes total.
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
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMysekaiFixtureTimeline(/* … */);
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x21 == 0) goto B39;
        Mysekai.FixtureManager.GetFixture(/* … */);
        UnresolvedCall();

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w8 == 0) goto B41;
        if (x1 != 0) goto B50;
        goto B23;

    B21:
        goto B38;

    B41:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B23:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B53;
        if (x1 != 0) goto B57;
        goto B54;

    B53:
        UnresolvedCall();
        if (x1 != 0) goto B57;

    B54:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B27:
        if (w8 == 0) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMysekaiCharacterTalkSomeCharacterTalk(/* … */);
        UnresolvedCall();

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreAction(/* … */);
        UnresolvedCall();

    B35:
        if (w8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureAction(/* … */);
        UnresolvedCall();

    B38:
        return Result();

    B39:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkDataPayload ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload(NPCAvatarAITalkData data, int tweetId)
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

    B2:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.NPCAvatarAITalkDataPayload>(/* … */);
        if (x21 == 0) goto B37;
        if (x8 == 0) goto B6;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B8:
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        goto B15;

    B14:

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B17:
        if (x22 == 0) goto B21;
        if (w8 == 0) goto B40;
        if (x1 != 0) goto B42;
        goto B24;

    B13:
        goto B36;

    B21:
        UnresolvedCall();
        if (x8 != 0) goto B28;
        goto B29;

    B40:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B24:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B28:

    B29:
        if (x8 == 0) goto B33;
        // cmp w12, w11
        if (ArmCondition.LO) goto B33;
        // cmp x10, x9
        if (ArmCondition.NE) goto B33;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateAfterEditTalkData(ITalkCharacter character, Vector3 characterPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateBirthdayTalkData(NPCAvatarPresenter targetCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateCharacterChangeSiteTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, NPCAvatarPresenter mainPresenter, Vector3 targetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateCharacterFixtureCommonTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, FixtureController targetFixture, Vector3 targetPosition, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateCharacterGeneralTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, Vector3 targetPosition, ITalkPreAction preAction, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateCharacterRandomWalkTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, Vector3 randomPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static NPCAvatarAITalkData CreateCharacterRestTalkData(NPCAvatarAITalkType NpcAvatarAITalkType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static NPCAvatarAITalkData CreateCharacterTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController fixtureController, MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, Vector3 targetPosition, ITalkPreAction preAction, MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool isImmediatelyPlayTimeline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateCommonSomeCharacterTalkData(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, ITalkPreAction preAction, Vector3 targetPosition, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateCutSceneTalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static NPCAvatarAITalkData CreateEntrySiteTalkData(ITalkCharacter talkCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateGreetingTalkData(MasterMysekaiCharacterTalk greetingTalkData, NPCAvatarPresenter character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateHighPriorityTalkData(NPCAvatarPresenter mainCharacter, Vector3 targetPosition, MasterMysekaiCharacterTalk highPriorityTalk, FixtureController targetFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateImmediatelyTimelineTalkData(FixtureController fixtureController, string immediatelyPlayTimelineAssetBundleName, string immediatelyPlayTimelineAssetName, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, MasterMysekaiCharacterTalkFixtureTimeline fixtureTimeline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static NPCAvatarAITalkData CreateNoneTalkData(NPCAvatarAITalkType npcAvatarAITalkType, FixtureController targetFixture, MasterMysekaiCharacterTalkFixtureTimeline targetFixtureTimelineId, MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction mysekaiCharacterTalkNoTalkMysekaiFixtureActions, Vector3 targetPosition, Quaternion locatorRotation, NPCAvatarPresenter talkCharacter, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B7;
        Mysekai.Timeline.FixtureTimelineFactory.TimelineExtractFixtureName(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreatePhotoShotTalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static NPCAvatarAITalkData CreateRandomWalkTalkData(ITalkCharacter talkCharacter, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        if (x19 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateSomeCharacterFixtureActionTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController fixtureController, MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, Vector3 targetPosition, Quaternion locatorRotation, ITalkPreAction preAction, MasterMysekaiCharacterTalkFixtureTimeline masterMysekaiCharacterTalkFixtureTimeline, NPCAvatarPresenter mainNpcAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters, MasterMysekaiCharacterTalkSomeCharacterTalk talk, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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

    public static NPCAvatarAITalkData CreateTutorialFreeWalkData(ITalkCharacter talkCharacter, Vector3 position, MasterMysekaiTutorialTalk tutorialTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        if (x20 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateTutorialWaitingTalkData(NPCAvatarAITalkType tutorial, ITalkCharacter character, Vector3 position, MasterMysekaiTutorialTalk tutorialTalk, NPCActionStateType nextActionStateType, Action onOverwiteTalk, bool restoreRotate = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B13;
        if (x23 == 0) goto B11;
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static NPCAvatarAITalkData CreateWaitingWithCommunicationTalkData(NPCAvatarAITalkType NpcAvatarAITalkType, FixtureController targetFixture, MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, ITalkPreAction preAction, Vector3 targetPosition, Quaternion locatorRotation, NPCAvatarPresenter mainAvatarPresenter, List<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ReplaceNPCAvatarCharacters(List<NPCAvatarPresenter> characters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;

    B4:
        TailCall(Unresolved);

    B5:
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B4;

    B6:
        UnresolvedCall();
    }

    public List<FixtureNpcActionLocateData> get_FixtureNpcActionLocateDataList()
    {
        return Result();
    }

    public string get_ForceLua()
    {
        return Result();
    }

    public bool get_HasFixutureTimeline()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_HasPreAction()
    {
        // cmp x8, #0
        return Result();
    }

    public string get_ImmediatelyPlayTimelineAssetBundleName()
    {
        return Result();
    }

    public string get_ImmediatelyPlayTimelineAssetName()
    {
        return Result();
    }

    public bool get_IsImmediatelyPlayTimeline()
    {
        return Result();
    }

    public bool get_IsRestoreRotationAfterTalk()
    {
        return Result();
    }

    public bool get_IsSomeNpcFixtureAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w8, #1
        return Result();

    B5:
        return Result();
    }

    public Quaternion get_LocatorRotation()
    {
        return Result();
    }

    public NPCAvatarPresenter get_MainNpcAvatarCharacter()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalk get_MasterMysekaiCharacterTalk()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction get_MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalkSomeCharacterTalk get_MasterMysekaiSomeCharacterTalkData()
    {
        return Result();
    }

    public MasterMysekaiTutorialTalk get_MasterMysekaiTutorialTalk()
    {
        return Result();
    }

    public List<NPCAvatarPresenter> get_NPCAvatarCharacters()
    {
        return Result();
    }

    public NPCAvatarAITalkType get_NpcAvatarAITalkType()
    {
        return Result();
    }

    public Action get_OnTutorialOverwiteTalk()
    {
        return Result();
    }

    public ITalkPreAction get_TalkPreAction()
    {
        return Result();
    }

    public FixtureController get_TargetFixture()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B3:
        return Result();

    B5:
        return Result();
    }

    public MasterMysekaiCharacterTalkFixtureTimeline get_TargetFixtureTimeline()
    {
        return Result();
    }

    public Vector3 get_TargetPosition()
    {
        return Result();
    }

    public NPCActionStateType get_TutorialNextActionStateType()
    {
        return Result();
    }

    public bool get_WaitWithCommunication()
    {
        return Result();
    }

    private void set_FixtureNpcActionLocateDataList(List<FixtureNpcActionLocateData> value)
    {
        TailCall(Unresolved);
    }

    private void set_ForceLua(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ImmediatelyPlayTimelineAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ImmediatelyPlayTimelineAssetName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsImmediatelyPlayTimeline(bool value)
    {
        return;
    }

    private void set_IsRestoreRotationAfterTalk(bool value)
    {
        return;
    }

    private void set_LocatorRotation(Quaternion value)
    {
        return;
    }

    private void set_MainNpcAvatarCharacter(NPCAvatarPresenter value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMysekaiCharacterTalk(MasterMysekaiCharacterTalk value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActions(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMysekaiSomeCharacterTalkData(MasterMysekaiCharacterTalkSomeCharacterTalk value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterMysekaiTutorialTalk(MasterMysekaiTutorialTalk value)
    {
        TailCall(Unresolved);
    }

    private void set_NPCAvatarCharacters(List<NPCAvatarPresenter> value)
    {
        TailCall(Unresolved);
    }

    private void set_NpcAvatarAITalkType(NPCAvatarAITalkType value)
    {
        return;
    }

    private void set_OnTutorialOverwiteTalk(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_TalkPreAction(ITalkPreAction value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetFixture(FixtureController value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetFixtureTimeline(MasterMysekaiCharacterTalkFixtureTimeline value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetPosition(Vector3 value)
    {
        return;
    }

    private void set_TutorialNextActionStateType(NPCActionStateType value)
    {
        return;
    }

    private void set_WaitWithCommunication(bool value)
    {
        return;
    }

}

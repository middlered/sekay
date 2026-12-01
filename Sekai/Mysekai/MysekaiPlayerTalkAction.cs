// Sekai.Mysekai.MysekaiPlayerTalkAction
namespace Sekai.Mysekai;

class MysekaiPlayerTalkAction
{
    private static void ChangeAvatarsStatusToFixtureActionIdle(ICollection<NPCAvatarPresenter> presenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B41;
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

    B10:
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x19 == 0) goto B38;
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
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.SetIKTarget(/* … */);
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        goto B10;

    B27:
        if (x20 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x19 != 0) goto B42;
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B28;
        goto B35;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ChangeAvatarsStatusToTalk(NPCAvatarPresenter[] presenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static void ChangeIdleState(NPCAvatarPresenter[] npcs)
    {
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B4;

    B3:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B6;

    B4:
        if (x20 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        // cmp w8, #2
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.NPCAvatarPresenter.ResetFacial(/* … */);
        goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeStateBasedOnBeforeState(NPCAvatarPresenter npc)
    {
        if (x0 == 0) goto B2;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        // cmp w8, #2
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B2:
        UnresolvedCall();
    }

    private static bool ExistsCharacters(int masterTalkMysekaiCharacterTalkTermId)
    {
        // Generated implementations: 2, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);
    }

    public static UniTask ForceBirthdayPartyTalk(MasterBirthdayParty masterBirthdayParty, int seq)
    {
        // Async MoveNext: 1472 bytes, 93 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterBirthdayScenario x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Generated implementations: 2, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ForcePlayTutorialTalk(NPCAvatarPresenter presenter, int tutorialTalkId)
    {
        // Async MoveNext: 1832 bytes, 112 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiTutorialCharacterTalk x1
        // Async call: Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_HipTransform x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1844 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static IEnumerable<NPCAvatarPresenter> GetAppearCharacters(int characterGroupId)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private static NPCActionStateType GetStateTypeForDecision(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.get_BeforeStateType);

    B3:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType);

    B4:
        UnresolvedCall();
    }

    private static bool HasMasterCharacterTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B3;
        // cmp x8, #0

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private static bool IsAfterEditLayoutTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B3;
        // cmp w8, #0xc
        return Result();

    B3:
        UnresolvedCall();
    }

    private static bool IsCommonSomeCharacterWaiting(NPCAvatarPresenter presenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B27;
        // cmp w8, #0x13
        if (ArmCondition.NE) goto B23;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B9:
        if (w8 == 0) goto B22;

    B10:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B24;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B22:
        UnresolvedCall();
        goto B10;

    B23:
        goto B26;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B37;
        goto B25;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsCommunicationWhileDoingWait(NPCAvatarPresenter presenter)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B95;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B95;
        // cmp w8, #6
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B95;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B95;
        if (x0 == 0) goto B95;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.ValueType.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B44;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x0 == 0) goto B44;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B79;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B79:
        UnresolvedCall();
        goto B80;

    B25:

    B80:
        CallIndirect(x9);
        if (x0 == 0) goto B47;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x0 == 0) goto B49;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B9;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        goto B9;

    B37:
        goto B42;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x19 == 0) goto B95;
        if (x20 == 0) goto B95;
        // cmp w8, w9

    B42:
        return Result();

    B43:
        UnresolvedCall();
        goto B52;

    B44:
        UnresolvedCall();
        goto B52;

    B95:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B52;

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();

    B52:
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B39;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsFreeWalkingTutorialTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        // cmp w8, #9

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool IsGeneralTalkState(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B9;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        goto B10;

    B9:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;

    B10:
        // cmp w0, #7
        // ccmp w0, #1, #4, ne
        // cmp w0, #5
        // cmp w0, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsOverwiteTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        // cmp x8, #0

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool IsPlayingFixtureState(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B2;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B6;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        // cmp w0, #0xc
        return Result();

    B6:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xc
        return Result();

    B2:
        UnresolvedCall();
    }

    private static bool IsPlayingNoneTalkFixtureAction(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B3;
        // cmp w8, #8
        return Result();

    B3:
        UnresolvedCall();
    }

    private static bool IsPlayingSingleCharacterFixtureTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B6;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        // cmp w0, #0xb
        // ccmp w0, #1, #4, ne
        return Result();

    B5:
        return Result();

    B6:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xb
        // ccmp w0, #1, #4, ne
        return Result();

    B7:
        UnresolvedCall();
    }

    private static bool IsPlayingSomeCharacterTalkFixture(NPCAvatarPresenter presenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.Timeline.FixtureTimelineDataStore.TryGetNPCFixtureTimelineData(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B15;
        if (x19 == 0) goto B15;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B14;

    B12:
        return Result();

    B13:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LE) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool IsRandomWalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B3;
        // cmp w8, #0xf
        return Result();

    B3:
        UnresolvedCall();
    }

    private static bool IsTutorialTalk(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();

    B9:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsWaitingBirthdayParty(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B3;
        // cmp w8, #0x12
        return Result();

    B3:
        UnresolvedCall();
    }

    private static bool IsWaitingFixtureTimelineState(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B2;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B6;
        _ = Mysekai.NPCAvatarPresenter.BeforeStateType;
        // cmp w0, #9
        return Result();

    B6:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #9
        return Result();

    B2:
        UnresolvedCall();
    }

    private static void LogTalkDecision(NPCAvatarPresenter presenter, string branch, int talkId)
    {
        return;
    }

    public static UniTask OnClickPlayerTalkAction(NPCAvatarPresenter presenter)
    {
        // Async MoveNext: 6852 bytes, 447 blocks, 168 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.GameStateManager.HasContext x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.HidePlayerInfo x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.HasMasterCharacterTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsAfterEditLayoutTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsCommonSomeCharacterWaiting x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsCommunicationWhileDoingWait x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsGeneralTalkState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsOverwiteTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsPlayingFixtureState x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsPlayingNoneTalkFixtureAction x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsPlayingSingleCharacterFixtureTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsPlayingSomeCharacterTalkFixture x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsRandomWalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsWaitingBirthdayParty x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.IsWaitingFixtureTimelineState x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayGeneralTalk x6
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayPlayingFixtureTalk x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlaySetTalk x5
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlaySomeCharacterTalkFixture x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayTutorialDefaultTalk x3
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayableDefaultTalkId x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.SendRoomAfterTalk x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_BirthDayLua x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x3
        // Generated implementations: 2, 6864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayAsync(MasterMysekaiCharacterTalk masterMySekaiTalk, FixtureController targetFixture, NPCAvatarPresenter[] characterArray)
    {
        // Async MoveNext: 4232 bytes, 266 blocks, 110 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x3
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiFixtureCharacter2ds x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKTarget x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.ResetTexts x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine..ctor x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeInMysekaiAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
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

    private static UniTask PlayAsync(string assetBundleName, string lua, NPCAvatarPresenter[] characterArray)
    {
        // Async MoveNext: 3980 bytes, 234 blocks, 93 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideEmoticonAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.ResetTexts x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine..ctor x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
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

    private static UniTask PlayGeneralTalk(NPCAvatarPresenter presenter)
    {
        // Async MoveNext: 2068 bytes, 131 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalk x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ExistsCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.GetAppearCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PublishShowTalkCameraPosition x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.IsGeneralTalk x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 3, 2156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayPlayingFixtureTalk(NPCAvatarPresenter presenter)
    {
        // Async MoveNext: 2076 bytes, 147 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalk x1
        // Async call: Sekai.Mysekai.FixtureController.get_IsDisposed x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ExistsCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.GetAppearCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PublishShowTalkCameraPosition x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.LotteryGeneralTalkId x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKEnabled x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKTarget x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 2, 2088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlaySetTalk(NPCAvatarPresenter presenter, bool sendReadTalkApi = true)
    {
        // Async MoveNext: 2252 bytes, 145 blocks, 55 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalk x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeIdleState x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ExistsCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.GetAppearCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.LogTalkDecision x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PublishShowTalkCameraPosition x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.SendAlreadyReadTalkAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x2
        // Async call: System.Int32.ToString x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlaySomeCharacterTalkFixture(NPCAvatarPresenter presenter)
    {
        // Async MoveNext: 2460 bytes, 157 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalk x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToFixtureActionIdle x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ExistsCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.GetAppearCharacters x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.LogTalkDecision x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PublishShowTalkCameraPosition x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.SendAlreadyReadTalkAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKTarget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x2
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineDataStore.TryGetNPCFixtureTimelineData x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.ChangeLoopFlag x1
        // Async call: Sekai.Mysekai.TweetHUDEvent..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 3, 2592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayTutorialDefaultTalk(NPCAvatarPresenter presenter, bool sendReadTalkApi)
    {
        // Async MoveNext: 2880 bytes, 200 blocks, 75 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiTutorialCharacterTalk x1
        // Async call: Sekai.Mysekai.Event.ChangeTalkCameraPositionEventData..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x2
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.ChangeAvatarsStatusToTalk x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.SendAlreadyReadTalkAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DOLocalRotateAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetAIModelForCreateTalk x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.HideEmoticonAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_HipTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 2892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool PlayableDefaultTalkId(NPCAvatarPresenter presenter)
    {
        if (x0 == 0) goto B19;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xa
        if (ArmCondition.HS) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B14:
        return Result();

    B17:
        // cmp w0, #7
        // ccmp w0, #0x14, #4, ne
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private static void PublishShowTalkCameraPosition(NPCAvatarPresenter presenter, int mysekaiGameCharacterUnitGroupId)
    {
        // Generated implementations: 1, 28 bytes total.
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
        Mysekai.MysekaiPlayerTalkAction.GetAppearCharacters(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x22 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.FixtureId;
        if (x23 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiFixtureCharacter2ds(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xc
        if (ArmCondition.NE) goto B25;
        if (w23 != 0) goto B26;
        goto B27;

    B25:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xb
        if (w23 == 0) goto B27;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeTalkCameraPositionEventData>(/* … */);
        if (x22 == 0) goto B23;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B23:
        UnresolvedCall();
    }

    private static UniTask SendAlreadyReadTalkAsync(int masterMySekaiTalkId)
    {
        // Async MoveNext: 1888 bytes, 104 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.API.NPCTalkFinishReadService..ctor x1
        // Async call: Sekai.Mysekai.API.NPCTalkFinishReadService.ExecuteTalkReadTalkApi x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiResourceUtility.NoticeCollectItem x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.MarkTalkAsRead x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void SendRoomAfterTalk(NPCAvatarPresenter presenter)
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B29:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B33;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B10;

    B33:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B15;
        goto B27;

    B35:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;

    B15:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B27;
        if (x20 == 0) goto B27;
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        Mysekai.Multi.MysekaiMultiplayNPCController.UpdateTalkingNPC(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetEnableSyncTransformRotate);

    B27:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}

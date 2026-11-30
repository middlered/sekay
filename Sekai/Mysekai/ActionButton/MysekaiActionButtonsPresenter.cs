// Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter
namespace Sekai.Mysekai.ActionButton;

class MysekaiActionButtonsPresenter
{
    public MysekaiActionButtonsPresenter(MysekaiActionButtonsView actionButtonsView, SelectFixtureHeadUpDisplayView viewSelectFixtureHeadUpDisplayView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButton.MysekaiActionButtonsModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void AddShowButtonStack(ICollisionObject collisionObject, bool isPriority = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetPlayerActionButtonType(/* … */);
        if (x22 == 0) goto B36;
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
        if (w8 == 0) goto B15;
        Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(/* … */);
        if (w0 == 0) goto B4;
        goto B16;

    B15:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(/* … */);
        if (w0 == 0) goto B4;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.IsCanActionFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.IsCanActionNPC(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B36;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (w20 == 0) goto B32;
        if (x8 == 0) goto B36;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B35;

    B31:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveShowButtonStack);

    B32:
        if (x8 == 0) goto B36;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B35:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    private void ChangeSite(MysekaiSiteType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B2:
        if (x0 == 0) goto B8;
        Mysekai.ActionButton.MysekaiActionButtonBase.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B2;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B8:
        UnresolvedCall();
    }

    public Action GetAction(PlayerActionButtonType actionButtonType)
    {
        // Generated implementations: 2, 188 bytes total.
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
        // cmp w21, #0x17
        if (ArmCondition.HI) goto B25;
        TailJumpIndirect(x10);
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B24;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();
        goto B23;
        UnresolvedCall();

    B23:

    B24:
        CallConstructor<System.Action>(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<PlayerActionButtonType> GetAddButton(PlayerActionButtonType actionButtonType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #7
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsView.GetView);

    B2:
        UnresolvedCall();
    }

    private string GetLeaveMysekaiMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w8 == 0) goto B8;
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B12;
        TailCall(System.String.Format);

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiMultiplayController.MysekaiUserName;
        TailCall(System.String.Format);

    B12:
        TailCall(System.String.Format);

    B13:
        UnresolvedCall();
    }

    private PlayerActionButtonType GetPlayerActionButtonType(ICollisionObject target)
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
        if (x19 == 0) goto B34;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.HI) goto B18;

    B8:
        TailJumpIndirect(x10);
        // cmp w11, w10
        if (ArmCondition.LO) goto B35;
        // cmp x9, x8
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B22;
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B15:

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.LS) goto B8;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B27;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B23:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.MysekaiFixtureUtility.IsTimeLineFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        return Result();

    B27:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.MysekaiPlayerActionTypeToPlayerActionButtonType);

    B28:
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B32:
        return Result();

    B33:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.MysekaiPlayerActionTypeToPlayerActionButtonType(/* … */);
        return Result();

    B34:
        UnresolvedCall();

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

    private void HideActionButtonIgnoreAddButtons()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsView.HideActionButtonIgnoreAddButtons);

    B3:
        UnresolvedCall();
    }

    public void HideAllActionButton()
    {
        if (x8 == 0) goto B2;
        if (x19 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        // cmp x20, x8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B2:
        UnresolvedCall();
    }

    public void HideDashButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B12:
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B8;

    B16:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B19;

    B8:
        if (x0 == 0) goto B10;
        // cmp w9, #0x10
        if (ArmCondition.NE) goto B16;
        CallIndirect(x9);
        goto B16;

    B19:
        return;

    B10:
        UnresolvedCall();
    }

    private bool IsCanActionFixture(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:

    B8:
        return Result();

    B9:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B24;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B24;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B18;
        Mysekai.MysekaiFixtureUtility.IsTimeLineFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B16:
        Mysekai.FixtureController.IsPlayableActionPoints(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FixtureController.CanPlayerTimelineAction);

    B18:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsTimeLineFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B19:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B22;
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsGimmickFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B23:
        _ = Mysekai.FixtureController.FixtureType;
        // cmp w0, #0
        // ccmp w0, #5, #4, ne
        return Result();

    B24:
        UnresolvedCall();
    }

    private bool IsCanActionNPC(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        goto B17;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B17;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.get_IsVisible);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool IsCantActionButtonInput()
    {
        _ = UnityEngine.Time.time;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B2;
        _ = UnityEngine.Time.time;

    B2:
        // fcmp s8, s0
        return Result();
    }

    private static PlayerActionButtonType MysekaiPlayerActionTypeToPlayerActionButtonType(MysekaiPlayerActionType actionType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        // cmp w19, #0xd
        if (ArmCondition.LS) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        // cmp w19, #0xd
        if (ArmCondition.HI) goto B19;

    B6:
        TailJumpIndirect(x11);
        return Result();
        return Result();
        return Result();
        // cmp w8, #0
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnChangeActionTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B19;
        _ = UnityEngine.Time.time;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveNotCollisionObject(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.LT) goto B19;
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnChangePrevActionButtonAction(PlayerActionButtonType prevActionButtonType, MysekaiUniqueID uid)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.TweetSelectingEvent>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnCharacterTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B32;
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        if (x19 == 0) goto B35;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B35;
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B28;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x19 == 0) goto B35;
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B34;

    B27:

    B28:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        if (x20 == 0) goto B35;
        Mysekai.Multi.MysekaiMultiplayNPCController.UpdateTalkingNPC(/* … */);

    B32:
        return;

    B33:

    B34:
        TailJumpIndirect(x4);

    B35:
        UnresolvedCall();
    }

    private UniTask OnClickBirthdayCutScene()
    {
        // Async MoveNext: 2188 bytes, 132 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.BirthdayPartyPresenter..ctor x1
        // Async call: Sekai.BirthdayPartyPresenter.ExecuteAsync x1
        // Async call: Sekai.BirthdayPartyPresenter.IsExecutable x1
        // Async call: Sekai.DialogUtility.ShowCommon1ButtonDialog x1
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x1
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.get_FirstShowButtonStack x2
        // Async call: Sekai.Mysekai.ActionButtonEventData..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.FixtureController.get_IsCutsceneAreaOverlap x1
        // Async call: Sekai.Mysekai.FixtureController.get_IsCutsceneAreaWithinGrid x1
        // Async call: Sekai.Mysekai.FixtureManager.GetFixture x1
        // Async call: Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayStartTime x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: UnityEngine.Time.get_time x2
        // Generated implementations: 2, 2200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickLeaveMysekai()
    {
        // Generated implementations: 2, 320 bytes total.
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
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if (x23 == 0) goto B17;

    B10:
        if (x19 != 0) goto B20;
        goto B22;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B22;

    B20:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetLeaveMysekaiMessage(/* … */);
        if (x19 == 0) goto B22;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B22:
        UnresolvedCall();
    }

    private UniTask OnClickPlayerTalkAction(NPCAvatarPresenter npc)
    {
        // Async MoveNext: 992 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveNotCollisionObject x1
        // Async call: Sekai.Mysekai.MysekaiPlayerTalkAction.OnClickPlayerTalkAction x1
        // Generated implementations: 2, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void OnDash()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x17
        if (ArmCondition.EQ) goto B9;
        // cmp w0, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnGateEdit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B17;
        _ = UnityEngine.Time.time;
        if (w8 == 0) goto B6;
        if (w8 != 0) goto B7;
        goto B18;

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B18;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B17:
        return;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiGateBootData>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.PushUIScreen(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B22:
        UnresolvedCall();
    }

    private void OnGateInvitation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiGateInvitation.BootArg>(/* … */);
        if (x19 == 0) goto B14;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B14:
        UnresolvedCall();
    }

    private void OnGimmickFixture()
    {
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B2;
        _ = UnityEngine.Time.time;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.ShowDisableFixtureActionDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        Mysekai.MysekaiPlayerFixtureAction.OnClickGimmickAction(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);
    }

    private void OnHouseEntry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.Event.ChangeSiteEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        UnresolvedCall();
    }

    private void OnOpenAvatarDressUp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B8:
        UnresolvedCall();
    }

    private void OnOpenChest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B8:
        UnresolvedCall();
    }

    private void OnOpenCraftTool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B8:
        UnresolvedCall();
    }

    private void OnOpenMysekaiBGMSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B16;
        _ = UnityEngine.Time.time;
        if (w8 == 0) goto B6;
        if (w8 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B9;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiTutorialManager.IsOpenMusicPlayer(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B9:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        if (x21 == 0) goto B17;
        Mysekai.FixtureManager.GetFixture(/* … */);
        Mysekai.MysekaiBGMSelectUtility.MoveScreenLayerMysekaiBGMSelect(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnOpenMysekaiConvert()
    {
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B2;
        return;

    B2:
        _ = UnityEngine.Time.time;
        Mysekai.MysekaiConvertUtility.MoveScreenLayerMysekaiConvert(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);
    }

    private void OnOpenMysekaiInfo()
    {
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        _ = UnityEngine.Time.time;
        Mysekai.MysekaiInfoUtility.TryMoveScreenLayerMysekaiInfo(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B3:
        return;
    }

    private void OnOpenOtherMysekai()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        _ = UnityEngine.Time.time;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
        UnresolvedCall();
    }

    private void OnOpenSecretShop()
    {
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B2;
        return;

    B2:
        _ = UnityEngine.Time.time;
        Mysekai.MysekaiSecretShopUtility.ShowSecretShopScreen(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);
    }

    private void OnReceiveActionButtonRefresh(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #0x2d
        if (ArmCondition.NE) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveNotCollisionObject(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B15:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B15;

    B6:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnReceiveGestureTimelineFixture(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.TimelineFixtureProcess(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveTimelineFixtureEvents);

    B8:
        return;
    }

    private void OnReceiveHideActionHeadUpDisplay(MysekaiEventDataBase obj)
    {
        if (x1 == 0) goto B5;
        // cmp w8, #0x40
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnReceiveJoyStickTimelineFixture(MysekaiEventDataBase data)
    {
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.TimelineFixtureProcess(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveTimelineFixtureEvents);
    }

    private void OnReceiveTweetUI(MysekaiEventDataBase obj)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x19 == 0) goto B17;
        // cmp w8, #0x19
        if (ArmCondition.NE) goto B13;
        // cmp w10, w9
        if (ArmCondition.LO) goto B18;
        // cmp x8, x1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B13;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B14;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetTweetSelecting(/* … */);

    B13:
        return;

    B14:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectNPC(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OnReceiveUpdateTalkButtonState(MysekaiEventDataBase obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack);
    }

    private void OnTimelineFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;
        _ = UnityEngine.Time.time;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.ShowDisableFixtureActionDialogIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.TimelineFixtureProcess(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SendPlayerStatusIconType);

    B10:
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B4;
        if (x1 == 0) goto B4;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.IsCanActionFixture(/* … */);
        if (w0 == 0) goto B4;
        goto B7;

    B15:
        UnresolvedCall();
    }

    private void OnUpdateGateModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.BackUIScreen(/* … */);
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiUtility.OnUpdateGateModel);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.OnUpdateGateModel);
    }

    private void PlayPrevActionButtonAction(PlayerActionButtonType prevActionButtonType)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.OnChangePrevActionButtonAction);

    B2:
        UnresolvedCall();
    }

    private void RegistrationPlayerLookAtData(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = Mysekai.FixtureController.ViewObject;
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetLookAtTarget);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void RegistrationPlayerTarget(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetTargetUniqueID);

    B6:
        UnresolvedCall();
    }

    private void RemoveNotCollisionObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp w20, #1
        if (ArmCondition.MI) goto B37;
        goto B10;

    B6:
        if (x8 == 0) goto B36;

    B7:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B9:
        // cmp w20, #0
        if (ArmCondition.LE) goto B37;

    B10:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.ObjectCollisionManager.IsCollisionObject(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B19;
        Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B20;

    B19:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsActionButtonTypeAvailable(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B20:
        if (x8 != 0) goto B7;
        goto B36;

    B37:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton(/* … */);
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (w9 != 0) goto B35;
        if (x8 == 0) goto B35;
        CallIndirect(x9);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public void RemoveShowButtonStack(ICollisionObject collisionObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetPlayerActionButtonType(/* … */);
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B13;
        goto B21;

    B12:
        CallIndirect(x8);
        if (x8 == 0) goto B21;

    B13:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B4;
        // cmp w20, #1
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetSelectingEvent>(/* … */);
        if (x22 == 0) goto B21;
        Mysekai.EventDispatcher.Publish(/* … */);

    B18:
        if (x8 == 0) goto B21;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void RemoveTimelineFixtureEvents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B5:
        UnresolvedCall();
    }

    public void RemoveUnusedShowButtonStack()
    {
        // Generated implementations: 1, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        if (x20 != 0) goto B11;
        goto B15;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.ActionButton.MysekaiActionButtonsView.HideActionButtonIgnoreAddButtons(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.UpdateShowButtonStack);

    B15:
        UnresolvedCall();
    }

    public void ResetFollowTarget()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B2:
        UnresolvedCall();
    }

    public void ResetFollowTargetHeadUpDisplay()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B2:
        UnresolvedCall();
    }

    private void SendPlayerStatusIconType(PlayerActionButtonType playerActionButtonType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.ConvertActionButtonTypeToStatusIconType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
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
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private void SetChangeButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B6;
        if (x8 != 0) goto B13;
        goto B9;

    B6:
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (x8 == 0) goto B9;

    B13:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B17;

    B16:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B20;

    B17:
        if (x0 == 0) goto B9;
        // cmp w9, #0xc
        if (ArmCondition.NE) goto B16;
        CallIndirect(x9);
        goto B16;

    B20:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetLockActionButton(bool isLock)
    {
        if (x8 == 0) goto B9;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton);

    B9:
        UnresolvedCall();
    }

    private void SetTweetSelecting(ValueTuple<PlayerActionButtonType, MysekaiUniqueID> target, TweetHUDEvent tweetEvent)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = Mysekai.NPCAvatarPresenter.IsTweeting;
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.NPCAvatarPresenter.UniqueID;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.TweetSelectingEvent>(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetupButtons(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B15;

    B17:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.SelectFixtureHeadUpDisplayView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B10:
        UnresolvedCall();
    }

    private void SetupButtons()
    {
        if (x8 == 0) goto B8;
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetAction(/* … */);
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowActionButton(PlayerActionButtonType actionButtonType, MysekaiUniqueID uid, bool isSwitch)
    {
        // Generated implementations: 2, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x23 == 0) goto B23;
        if (x25 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B4:
        if (x0 == 0) goto B23;
        // cmp w8, w22
        CallIndirect(x9);
        // cmp x26, x8
        if (ArmCondition.LT) goto B4;

    B30:
        Mysekai.ActionButton.MysekaiActionButtonsView.UpdateAddButtons(/* … */);
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.GetAddButton(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B23;
        Mysekai.ActionButton.MysekaiActionButtonsView.UpdateAddButtons(/* … */);

    B10:
        if (x8 == 0) goto B23;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.OnChangePrevActionButtonAction(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B23;
        // cmp w26, #0x17
        if (ArmCondition.HI) goto B42;
        // tst w8, w9
        if (ArmCondition.EQ) goto B38;
        if (x0 == 0) goto B23;
        Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectFixture(/* … */);

    B37:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        return;

    B38:
        if (w26 == 0) goto B37;
        // cmp w26, #1
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B23;
        Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectNPC(/* … */);
        goto B37;

    B42:
        if (x0 == 0) goto B23;
        Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget(/* … */);
        goto B37;

    B23:
        UnresolvedCall();
    }

    private void ShowAddButtonOnly()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsView.ShowAddButtonOnly);

    B3:
        UnresolvedCall();
    }

    public void ShowDashButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.ActionButton.MysekaiActionButtonsView.UpdateAddButtons(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private bool ShowDisableFixtureActionDialogIfNeeded()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B11;
        goto B33;

    B10:
        CallIndirect(x8);
        if (x20 == 0) goto B33;

    B11:
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.NE) goto B25;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1d
        if (ArmCondition.NE) goto B25;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B24:
        UnresolvedCall();
        goto B29;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B28:
        if (w8 == 0) goto B24;

    B29:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B33;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        goto B26;

    B33:
        UnresolvedCall();
    }

    private UniTask TimelineFixtureFinishAsync()
    {
        // Async MoveNext: 1372 bytes, 85 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveNotCollisionObject x1
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.RemoveTimelineFixtureEvents x1
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton x1
        // Async call: Sekai.Mysekai.ActionButton.MysekaiActionButtonsView.HideActionButtonIgnoreAddButtons x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ResetScreenShotMode x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TimelineFixtureProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        if (x0 != 0) goto B6;
        goto B36;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        if (x0 == 0) goto B36;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B15;

    B12:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.AddShowButtonStack(/* … */);

    B18:
        if (x8 == 0) goto B36;

    B40:
        if (x9 == 0) goto B42;
        CallIndirect(x8);
        if (x8 == 0) goto B36;

    B42:
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.SetChangeButton(/* … */);
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        Mysekai.MysekaiPlayerFixtureAction.OnClickTimelineFixtureAction(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B24:
        UnresolvedCall();
        goto B38;

    B25:
        UnresolvedCall();
        goto B38;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B40;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Update()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.UpdateFollowTargetPos);

    B2:
        UnresolvedCall();
    }

    private void UpdateShowButtonStack(bool isSwitch)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.ActionButton.MysekaiActionButtonsView.ShowAddButtonOnly(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B8:
        _ = Mysekai.ActionButton.MysekaiActionButtonsPresenter.FirstShowButtonStack;
        Mysekai.ActionButton.MysekaiActionButtonsPresenter.RegistrationPlayerLookAtData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.PlayerStateActionData.SetTargetUniqueID(/* … */);
        TailCall(Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter.ShowActionButton);

    B14:
        UnresolvedCall();
    }

    private ValueTuple<PlayerActionButtonType, MysekaiUniqueID> get_FirstShowButtonStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public IReadOnlyList<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> get_OnShowButtonStack()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}

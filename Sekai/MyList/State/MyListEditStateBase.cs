// Sekai.MyList.State.MyListEditStateBase
namespace Sekai.MyList.State;

class MyListEditStateBase
{
    protected MyListEditStateBase(ScreenLayerMyList screen)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override void Dispose()
    {
        return;
    }

    private bool IsEdited()
    {
        // Generated implementations: 2, 16 bytes total.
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
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B12;
        if (x21 == 0) goto B13;

    B6:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B7:
        if (w8 == 0) goto B17;
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B7;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B9;

    B18:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.SequenceEqual<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnBackButton(bool _)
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
        MyList.State.MyListEditStateBase.IsEdited(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B11;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B14;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Sekai.MyList.State.MyListEditStateBase.OnClickNotSaveExit);

    B13:

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    private void OnCallBackRegisterMyList(APICore<PutUserMusicMyListRequest, PutUserMusicMyListResponse> apiCore)
    {
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B11;
        MyList.ScreenLayerMyList.ClearMusicCheckList(/* … */);
        if (x19 == 0) goto B11;
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickNotSaveExit()
    {
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B7;
        MyList.ScreenLayerMyList.ClearMusicCheckList(/* … */);
        if (x19 == 0) goto B7;
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MyList.State.MyListEditStateBase.Save);
    }

    private void OnClickSaveMyList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MyList.State.MyListEditStateBase.IsEdited(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.MyList.State.MyListEditStateBase.Save);

    B4:
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B11;
        MyList.ScreenLayerMyList.ClearMusicCheckList(/* … */);
        if (x19 == 0) goto B11;
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MyList.State.MyListEditStateBase.IsEdited(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnEnter()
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
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x19 == 0) goto B16;
        TailCall(Sekai.ScreenLayerHeader.set_EnableMenuButton);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B20;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x20 == 0) goto B20;
        ScreenLayerHeader.set_EnableMenuButton(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    private void Save(APICore<A, B>.OnAPIEventHandler callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MyList.MusicMyListInfoContent.GetCurrentMyListName(/* … */);
        TailCall(Sekai.UserMusicMyListService.PutMusicMyList);

    B8:
        UnresolvedCall();
    }

}

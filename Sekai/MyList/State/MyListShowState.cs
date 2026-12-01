// Sekai.MyList.State.MyListShowState
namespace Sekai.MyList.State;

class MyListShowState
{
    public MyListShowState(ScreenLayerMyList screen)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void ClearMyList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.UserMusicMyListService.PatchMusicMyList);

    B4:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    private void OnCallBackPatchMusicMyList(APICore<EmptyRequest, PatchUserMusicMyListResponse> apiCore)
    {
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        return;

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    private void OnCallBackPutMusicMyList(APICore<PutUserMusicMyListRequest, PutUserMusicMyListResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicUtility.GetMyList(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.MusicSelectUnitTabList.UpdateTabText);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void OnClickEditMyList()
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B6;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x19 == 0) goto B6;
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    public void OnClickResetMyList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        TailCall(Sekai.MyListResetDialog.Setup);

    B11:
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

    B2:
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicUtility.ExistsMyList(/* … */);
        if (x20 == 0) goto B15;
        MyList.MusicMyListInfoContent.Setup(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    public void OnValidateMyListName(string name)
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
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B13;
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B14;

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 != 0) goto B27;
        goto B26;

    B13:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B5;

    B14:
        UnresolvedCall();
        CallConstructor<UserMusicMyList>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B6;

    B16:
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B21;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        if (x8 == 0) goto B26;

    B27:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        return;

    B21:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x20 == 0) goto B26;
        // cmp w8, #0xb
        if (ArmCondition.LT) goto B25;
        System.String.Substring(/* … */);

    B25:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UserMusicMyListService.PutMusicMyList(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

}

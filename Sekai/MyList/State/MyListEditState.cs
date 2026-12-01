// Sekai.MyList.State.MyListEditState
namespace Sekai.MyList.State;

class MyListEditState
{
    public MyListEditState(ScreenLayerMyList screen)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnChangePreviewTab(bool isOn)
    {
        if (w1 == 0) goto B6;
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void OnCheckMusic(bool isCheck, MusicViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MyList.MusicMyListInfoContent.SetMusicCount);

    B7:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MyList.State.MyListEditStateBase.OnEnter(/* … */);
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B13;
        MusicSelect.CreateCheckListFromCurrentList(/* … */);
        if (x20 == 0) goto B13;

    B8:
        ScreenLayerMusicSelectBase.ClearCategoryTab(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B13;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.ExistsMyList(/* … */);
        if (x19 == 0) goto B13;
        TailCall(Sekai.MyList.MusicMyListInfoContent.Setup);

    B13:
        UnresolvedCall();
    }

}

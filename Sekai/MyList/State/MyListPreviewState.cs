// Sekai.MyList.State.MyListPreviewState
namespace Sekai.MyList.State;

class MyListPreviewState
{
    public MyListPreviewState(ScreenLayerMyList screen)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    protected override void OnChangePreviewTab(bool isOn)
    {
        if ((w1 & (1UL << 0)) != 0) goto B6;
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

    B2:
        MyList.State.MyListEditStateBase.OnEnter(/* … */);
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B10;
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x3);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        MyList.State.MyListEditStateBase.OnExit(/* … */);
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

}

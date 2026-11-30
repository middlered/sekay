// Sekai.ReceiveFriendInviteViewData
namespace Sekai;

class ReceiveFriendInviteViewData
{
    public ReceiveFriendInviteViewData(UserInvitation data)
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B5;
        if (x1 != 0) goto B6;

    B5:

    B6:
        UnresolvedCall();
        _ = UserInvitation.InvitationType;
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B42;

    B10:
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LS) goto B20;
        goto B15;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B13:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LS) goto B20;

    B15:
        return Result();

    B16:
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w9 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.HI) goto B15;

    B20:
        TailJumpIndirect(x10);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B41;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        goto B41;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B41;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:

    B41:
        return Result();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    public InvitationType get_InvitationType()
    {
        return Result();
    }

    public Color get_InvitationTypeColor()
    {
        return Result();
    }

    public string get_InvitationTypeSpriteName()
    {
        return Result();
    }

    public string get_InvitationTypeTitleText()
    {
        return Result();
    }

    public long get_InvitedAt()
    {
        return Result();
    }

    public CardThumbnailViewDataBase get_LeaderCardInfo()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public PlayerFrameModel get_PlayerFrameModel()
    {
        return Result();
    }

    public UserInvitation get_Source()
    {
        return Result();
    }

    private void set_InvitationType(InvitationType value)
    {
        return;
    }

    private void set_InvitationTypeColor(Color value)
    {
        return;
    }

    private void set_InvitationTypeSpriteName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_InvitationTypeTitleText(string value)
    {
        TailCall(Unresolved);
    }

    private void set_InvitedAt(long value)
    {
        return;
    }

    private void set_PlayerFrameModel(PlayerFrameModel value)
    {
        TailCall(Unresolved);
    }

}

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
        if (x8 == 0) goto B67;
        if (x22 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B42;

    B67:
        UnresolvedCall();
        if (x8 != 0) goto B70;

    B68:
        goto B72;

    B47:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B13:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B69;

    B16:
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w9 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);

    B69:
        UnresolvedCall();
        if (x8 == 0) goto B68;

    B70:
        if (x0 == 0) goto B72;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);

    B72:
        // cmp w8, #1
        if (ArmCondition.GT) goto B56;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        goto B59;

    B56:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B36;
        // cmp w8, #3
        if (ArmCondition.NE) goto B61;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        return Result();

    B31:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        goto B59;

    B36:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        goto B59;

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

    public bool get_IsOtherUserMemorialAnimationEnabled()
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

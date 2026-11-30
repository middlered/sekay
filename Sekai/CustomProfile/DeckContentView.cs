// Sekai.CustomProfile.DeckContentView
namespace Sekai.CustomProfile;

class DeckContentView
{
    public DeckContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B21;

    B6:
        // cmp w27, w8
        if (ArmCondition.GE) goto B22;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        if (x8 == 0) goto B23;
        // cmp w27, w9
        if (ArmCondition.HS) goto B24;
        if (x22 == 0) goto B23;
        if (x9 == 0) goto B23;
        // cmp w27, w10
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x8 == 0) goto B23;
        // cmp w27, w9
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B23;
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);
        if (x8 == 0) goto B23;
        // cmp w27, w9
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B23;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B6;
        goto B23;

    B21:
        // cmp w8, #0
        if (ArmCondition.GT) goto B23;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B2:
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B3:
        if (x8 == 0) goto B32;
        if (x19 == 0) goto B46;

    B6:
        // cmp w27, w8
        if (ArmCondition.GE) goto B47;
        if (x22 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<DeckView.DeckData>(/* … */);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x21 == 0) goto B32;
        if (x9 == 0) goto B32;
        // cmp w27, w10
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.UpdateLeaderDisplay(/* … */);
        if (x8 == 0) goto B32;
        // cmp w27, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B6;
        goto B32;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B23:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.TryTakeOutDeckDataFrom(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B24:
        if (x8 == 0) goto B32;

    B26:
        // cmp w23, w9
        if (ArmCondition.GE) goto B33;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B32;
        CallIndirect(x9);
        if (x8 == 0) goto B32;
        // cmp w23, w9
        if (ArmCondition.HS) goto B52;
        if (x0 == 0) goto B32;
        DeckCardViewBase.set_EnableToutch(/* … */);
        if (x8 != 0) goto B26;

    B32:
        UnresolvedCall();

    B33:
        if (x19 == 0) goto B32;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B40:
        if (w8 == 0) goto B50;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);
        goto B47;

    B46:
        // cmp w8, #1
        if (ArmCondition.GE) goto B53;

    B47:
        return;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    public override bool get_LongPressableOnViewer()
    {
        if (x9 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x10 == 0) goto B8;
        if (x10 == 0) goto B8;
        // cmp w10, #0
        if (ArmCondition.NE) goto B3;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public override void set_LongPressableOnViewer(bool value)
    {
        if (x9 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B7;
        if (x10 == 0) goto B7;
        if (ArmCondition.NE) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}

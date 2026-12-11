// Sekai.Mysekai.NPCTalkReservationUtility
namespace Sekai.Mysekai;

class NPCTalkReservationUtility
{
    public static bool CanReserve(NPCAvatarPresenter member, MysekaiSiteType siteType)
    {
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B14;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        // cmp w0, w20
        if (ArmCondition.NE) goto B10;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xe
        if (ArmCondition.NE) goto B7;

    B6:
        return Result();

    B7:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B10:
        return Result();

    B11:
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B13;
        // cmp x8, #0
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static List<NPCAvatarPresenter> ClearReservations(IEnumerable<NPCAvatarPresenter> reservedMembers, long planId)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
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
        if (x0 == 0) goto B42;
        goto B12;

    B11:
        if (x21 == 0) goto B42;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x21 == 0) goto B43;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B11;
        // cmp x8, x20
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (x19 == 0) goto B45;
        UnresolvedCall();
        goto B11;

    B32:
        if (x21 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x20 != 0) goto B47;

    B41:
        return Result();

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void DiscardReservationForPlan(NPCAvatarPresenter member, NPCAvatarAITalkData mainPlanTalkData)
    {
        if (x0 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp x8, x20
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public static bool IsHoldingOtherPlanReservation(NPCAvatarPresenter member, NPCAvatarAITalkData mainPlanTalkData)
    {
        if (x0 == 0) goto B6;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B4;
        // cmp x8, x19
        goto B5;

    B4:

    B5:

    B6:
        return Result();
    }

    public static bool IsHoldingReservation(NPCAvatarPresenter member, long planId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B7;

    B6:

    B7:
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp x20, x19

    B15:
        return Result();
    }

    public static bool IsReservationValid(NPCTalkReservation reservation, out string invalidReason)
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

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x22 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x0, x8
        if (ArmCondition.EQ) goto B22;

    B12:
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B18;

    B14:
        goto B17;

    B15:
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        return Result();

    B18:
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B29;

    B21:
        CallIndirect(x8);
        // cmp x0, x8
        if (ArmCondition.NE) goto B12;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        goto B40;

    B28:

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp x20, x21
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        goto B14;

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;

    B40:
        return Result();

    B41:
        goto B17;

    B42:
        UnresolvedCall();
    }

    public static long IssuePlanId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool TryReserve(NPCAvatarPresenter member, NPCTalkReservation reservation)
    {
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B9;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B4;
        if (x8 == 0) goto B10;

    B9:
        return Result();

    B4:
        return Result();

    B10:
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool TryStartFromReservation(NPCAvatarPresenter member, NPCTalkReservation reservation, out string failReason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B9;
        TailCall(Sekai.Mysekai.NPCCommonSomeCharacterTalkUtility.TryStartGatheringFromReservation);

    B7:
        TailCall(Sekai.Mysekai.NPCMultiFixtureRecruitUtility.TryStartSubFromReservation);

    B12:
        TailCall(Sekai.Mysekai.CommunicationWhileDoingWaitLowerState.TryStartSubFromReservation);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

}

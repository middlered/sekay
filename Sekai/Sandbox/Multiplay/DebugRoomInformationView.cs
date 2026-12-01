// Sekai.Sandbox.Multiplay.DebugRoomInformationView
namespace Sekai.Sandbox.Multiplay;

class DebugRoomInformationView
{
    public DebugRoomInformationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AppendPlayerStatusInformation(List<PlayerInfo> playerInfos, List<string> players)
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
        if (x8 == 0) goto B33;
        if (x20 == 0) goto B30;
        goto B7;

    B6:
        if (x8 == 0) goto B33;

    B7:
        // cmp x22, x9
        if (ArmCondition.GE) goto B31;
        // cmp x22, x9
        if (ArmCondition.GE) goto B6;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B33;
        if (w8 == 0) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B16;
        goto B18;

    B16:
        if (x27 == 0) goto B33;
        // cmp w8, #0xa
        System.String.Substring(/* … */);
        System.String.Concat(/* … */);

    B18:
        // cmp w8, #2
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B32;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        // cmp w8, #4
        if (ArmCondition.HI) goto B25;
        goto B32;

    B24:
        // cmp w8, #4
        if (ArmCondition.LS) goto B32;

    B25:
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        if (x19 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #6
        if (ArmCondition.LS) goto B32;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x25 == 0) goto B33;
        CallIndirect(x9);
        goto B6;

    B30:
        // cmp w8, #0
        if (ArmCondition.GT) goto B33;

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public void AppendPlayerStatusInformation(PlayerInfo playerInfo, string playerStatus, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B18;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        goto B13;

    B11:
        if (x22 == 0) goto B19;
        // cmp w8, #0xa
        System.String.Substring(/* … */);
        System.String.Concat(/* … */);

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x20 == 0) goto B19;
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private string ClampString(string targetString, int maxLength = 10)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        if (x19 == 0) goto B6;
        // cmp w8, w20
        System.String.Substring(/* … */);
        TailCall(System.String.Concat);

    B6:
        UnresolvedCall();
    }

    public void ShowPlayersInformation(List<PlayerInfo> playerInfos)
    {
        // Generated implementations: 1, 184 bytes total.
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

    B2:
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        if (x8 == 0) goto B29;
        goto B10;

    B9:
        CallIndirect(x9);
        if (x8 == 0) goto B29;

    B10:
        // cmp x21, x9
        if (ArmCondition.GE) goto B23;
        // cmp x21, x9
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, #0
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        goto B7;

    B17:
        if (x24 == 0) goto B29;
        goto B9;

    B15:
        if (x26 == 0) goto B29;
        // cmp w8, #0xa
        System.String.Substring(/* … */);
        System.String.Concat(/* … */);

    B7:
        System.String.Concat(/* … */);
        if (x24 == 0) goto B29;
        goto B9;

    B19:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w8 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B23:
        return;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B29:
        UnresolvedCall();
    }

    public void ShowRoomId(string roomId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;

    B3:
        goto B8;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x20 == 0) goto B10;
        // cmp w8, #0x11
        System.String.Substring(/* … */);
        System.String.Concat(/* … */);

    B8:
        System.String.Concat(/* … */);
        if (x19 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        UnresolvedCall();
    }

    public void ShowRoomStep(string currentRoomStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        System.String.Concat(/* … */);
        if (x19 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

}

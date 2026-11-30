// Sekai.HeaderUtility
namespace Sekai;

class HeaderUtility
{
    public HeaderUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static void HideBackUIScreen(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.HideBackUIScreen);

    B12:
        UnresolvedCall();
    }

    public static void HideHeader(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.HideScreen);

    B12:
        UnresolvedCall();
    }

    public static void HideMenuButton(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.HideMenuButton);

    B12:
        UnresolvedCall();
    }

    public static void SetDisplayHeader(ScreenLayerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B65;
        if (w8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B65;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        // cmp w8, #3
        if (ArmCondition.HI) goto B24;
        TailJumpIndirect(x10);
        if (x20 == 0) goto B65;
        ScreenLayerHeader.ShowScreen(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B18;
        goto B24;
        if (x20 == 0) goto B65;
        ScreenLayerHeader.ShowScreen(/* … */);
        // cmp w8, #5
        if (ArmCondition.EQ) goto B24;

    B18:
        ScreenLayerHeader.SetActivePlayerInfoHeader(/* … */);
        goto B24;
        if (x20 == 0) goto B65;
        goto B23;
        if (x20 == 0) goto B65;

    B23:
        ScreenLayerHeader.HideScreen(/* … */);

    B24:
        // cmp w8, #4
        if (ArmCondition.HI) goto B37;
        TailJumpIndirect(x10);
        if (x20 == 0) goto B65;
        goto B30;
        if (x20 == 0) goto B65;

    B30:
        ScreenLayerHeader.ShowCurrentHeaderType(/* … */);
        // cmp w8, #3
        if (ArmCondition.LS) goto B38;
        goto B51;
        if (x20 == 0) goto B65;
        goto B36;
        if (x20 == 0) goto B65;

    B36:
        ScreenLayerHeader.HidePlayerInfo(/* … */);

    B37:
        // cmp w8, #3
        if (ArmCondition.HI) goto B51;

    B38:
        TailJumpIndirect(x10);
        if (x20 == 0) goto B65;
        goto B43;
        if (x20 == 0) goto B65;

    B43:
        ScreenLayerHeader.ShowBackUIScreen(/* … */);
        goto B52;
        if (x20 == 0) goto B65;
        goto B48;
        if (x20 == 0) goto B65;

    B48:
        ScreenLayerHeader.HideBackUIScreen(/* … */);
        goto B52;
        if (x20 == 0) goto B65;
        ScreenLayerHeader.HeaderSwap(/* … */);
        // cmp w8, #3
        if (ArmCondition.LS) goto B38;

    B51:
        if (x20 == 0) goto B65;

    B52:
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        // cmp w8, #3
        if (ArmCondition.HI) goto B60;
        TailJumpIndirect(x10);
        goto B56;

    B56:
        ScreenLayerHeader.ShowScreenName(/* … */);
        goto B60;
        goto B59;

    B59:
        ScreenLayerHeader.HideScreenName(/* … */);

    B60:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B62;
        ScreenLayerHeader.SetScreenName(/* … */);

    B62:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B64;
        ScreenLayerHeader.SetScreenSubName(/* … */);

    B64:
        ScreenLayerHeader.DeactiveFriendButton(/* … */);
        ScreenLayerHeader.DetectiveCommunityReportButton(/* … */);
        ScreenLayerHeader.DeactiveBlockListButton(/* … */);
        TailCall(Sekai.ScreenLayerHeader.DeactiveIdCopyButton);

    B65:
        UnresolvedCall();
    }

    public static void SetEnableHeader(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        TailCall(Sekai.ScreenLayerHeader.set_EnableButton);

    B12:
        UnresolvedCall();
    }

    public static void SetScreenSubNameText(string screenName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.SetScreenSubNameText);

    B12:
        UnresolvedCall();
    }

    public static void ShowBackUIScreen(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.ShowBackUIScreen);

    B12:
        UnresolvedCall();
    }

    public static void ShowHeader(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.ShowScreen);

    B12:
        UnresolvedCall();
    }

    public static void ShowMenuButton(bool isAnim = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.ShowMenuButton);

    B12:
        UnresolvedCall();
    }

}

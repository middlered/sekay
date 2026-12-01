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

    public static void HidePlayerInfo(bool isAnim = true)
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
        TailCall(Sekai.ScreenLayerHeader.HidePlayerInfo);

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
        if ((w0 & (1UL << 0)) == 0) goto B99;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B99:
        // cmp w8, #2
        if (ArmCondition.LE) goto B67;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B106;
        // cmp w8, #6
        if (ArmCondition.NE) goto B72;
        if (x20 == 0) goto B65;
        ScreenLayerHeader.ShowScreenImmediate(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B71;
        goto B72;

    B67:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #2
        if (ArmCondition.NE) goto B72;
        if (x20 == 0) goto B65;
        ScreenLayerHeader.ShowScreen(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B71;
        goto B72;

    B19:
        if (x20 == 0) goto B65;
        goto B108;

    B106:
        if (x20 == 0) goto B65;

    B108:
        ScreenLayerHeader.HideScreen(/* … */);
        goto B72;

    B21:
        if (x20 == 0) goto B65;
        ScreenLayerHeader.ShowScreen(/* … */);
        // cmp w8, #5
        if (ArmCondition.EQ) goto B72;

    B71:
        ScreenLayerHeader.SetActivePlayerInfoHeader(/* … */);

    B72:
        // cmp w8, #2
        if (ArmCondition.LE) goto B81;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #5
        if (ArmCondition.NE) goto B83;
        if (x20 == 0) goto B65;
        ScreenLayerHeader.HeaderSwap(/* … */);
        // cmp w8, #2
        if (ArmCondition.LE) goto B84;
        goto B87;

    B81:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B44;
        // cmp w8, #2
        if (ArmCondition.NE) goto B83;
        if (x20 == 0) goto B65;
        goto B86;

    B32:
        if (x20 == 0) goto B65;
        goto B36;

    B34:
        if (x20 == 0) goto B65;

    B36:
        ScreenLayerHeader.HidePlayerInfo(/* … */);

    B83:
        // cmp w8, #2
        if (ArmCondition.GT) goto B87;

    B84:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w8, #2
        if (ArmCondition.NE) goto B90;
        if (x20 == 0) goto B65;
        goto B43;

    B41:
        if (x20 == 0) goto B65;

    B43:
        ScreenLayerHeader.ShowBackUIScreen(/* … */);
        goto B93;

    B44:
        if (x20 == 0) goto B65;

    B86:
        ScreenLayerHeader.ShowCurrentHeaderType(/* … */);
        // cmp w8, #2
        if (ArmCondition.LE) goto B84;

    B87:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B46;
        // cmp w8, #4
        if (ArmCondition.NE) goto B90;
        if (x20 == 0) goto B65;
        goto B92;

    B90:
        if (x20 != 0) goto B93;
        goto B65;

    B46:
        if (x20 == 0) goto B65;

    B92:
        ScreenLayerHeader.HideBackUIScreen(/* … */);

    B93:
        ScreenLayerHeader.set_EnableBackUIScreen(/* … */);
        // cmp w8, #2
        if (ArmCondition.GT) goto B97;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #2
        if (ArmCondition.NE) goto B60;
        goto B56;

    B97:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B58;
        // cmp w8, #4
        if (ArmCondition.NE) goto B60;
        goto B59;

    B55:

    B56:
        ScreenLayerHeader.ShowScreenName(/* … */);
        goto B60;

    B58:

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

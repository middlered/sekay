// Sekai.APIExecutor
namespace Sekai;

class APIExecutor
{
    public APIExecutor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CallRetry<A, B>(APICore<A, B> apiCore)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<APIExecutor.<>c__DisplayClass9_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        // cmp w8, #0x19
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.UserAccountManager.Authentication);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.APIManager.CallRetry<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B13:
        UnresolvedCall();
    }

    private void ErrorToTitle()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.DialogUtility.ShowApiError1ButtonDialog);
    }

    public APICoreParam Execute<A, B>(IAPICaller<A, B> caller, APICore<A, B>.OnAPIEventHandler onCallBackResponse, Action onInterruption, APICoreParam.AfterErrorDetectionType errorDialogType, APICoreParam.AfterInterruptionType afterInterruptionType, bool showLoadingIndicator = true, bool enableExecutingTap = false, Action onRetry)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if (w23 == 0) goto B12;

    B3:
        if (w8 == 0) goto B6;
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B12;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        goto B12;

    B11:
        UnresolvedCall();
        if (w23 != 0) goto B3;

    B12:
        APIExecutor.ExecutingTapEnable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        _ = UserAccountManager.IsLogin;
        if (w0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B17;
        APIExecutor.Recertification(/* … */);

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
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
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        APIManager.GetExecutingAPI(/* … */);
        if (x0 != 0) goto B55;
        UnresolvedCall();
        CallConstructor<APICoreParam>(/* … */);

    B55:
        return Result();

    B56:
        UnresolvedCall();
    }

    public APICoreParam ExecuteFirst<A, B>(IAPICaller<A, B> caller, APICore<A, B>.OnAPIEventHandler onCallBackResponse, Action onInterruption, APICoreParam.AfterErrorDetectionType errorDialogType, APICoreParam.AfterInterruptionType afterInterruptionType, bool showLoadingIndicator = true, bool enableExecutingTap = false)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B2:
        if (w23 == 0) goto B12;

    B3:
        if (w8 == 0) goto B6;
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B12;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        goto B12;

    B11:
        UnresolvedCall();
        if (w23 != 0) goto B3;

    B12:
        APIExecutor.ExecutingTapEnable(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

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
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        APIManager.GetExecutingAPI(/* … */);
        if (x0 != 0) goto B50;
        UnresolvedCall();
        CallConstructor<APICoreParam>(/* … */);

    B50:
        return Result();

    B51:
        UnresolvedCall();
    }

    public void ExecutingTapEnable(bool isEnable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B10;

    B3:
        if (w19 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B15;
        TailCall(Sekai.ScreenManager.DisableTapScreen);

    B15:
        UnresolvedCall();
    }

    private void OnApiFinished<A, B>(APICore<A, B> apiCore)
    {
        if (x8 != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<APIExecutor.<>c__DisplayClass8_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B351;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B352;
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B360;
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);

    B14:
        APIExecutor.ExecutingTapEnable(/* … */);
        if (x8 == 0) goto B353;
        // cmp w8, #0x12
        if (ArmCondition.EQ) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<APIExecutor.<>c__DisplayClass8_1<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B354;
        UnresolvedCall();
        if (x8 == 0) goto B355;
        if (x8 == 0) goto B356;
        if (x8 == 0) goto B357;
        // cmp w8, #4
        if (ArmCondition.LE) goto B28;
        // cmp w8, #0x10
        if (ArmCondition.HI) goto B35;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B47;

    B28:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #4
        if (ArmCondition.NE) goto B35;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B47;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B47;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B47;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        goto B47;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B47:
        if (x8 == 0) goto B358;
        if (x0 == 0) goto B359;
        _ = APICoreParam.ErrorHandlingMessageChange;
        if (x0 == 0) goto B60;
        if (x8 == 0) goto B361;
        if (x0 == 0) goto B362;
        _ = APICoreParam.ErrorHandlingMessageChange;
        if (x8 == 0) goto B363;
        if (x8 == 0) goto B364;
        if (x9 == 0) goto B365;
        if (x0 == 0) goto B366;
        CallIndirect(x9);
        if (x0 == 0) goto B60;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;

    B59:

    B60:
        // cmp w25, #2
        if (ArmCondition.NE) goto B62;

    B61:
        return;

    B62:
        if (x23 == 0) goto B367;
        if (x0 == 0) goto B368;
        if (x8 == 0) goto B369;
        // cmp w8, #0x12
        if (ArmCondition.HI) goto B284;
        TailJumpIndirect(x10);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B372;
        if (w9 == 0) goto B289;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x24 != 0) goto B89;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();

    B89:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (x0 == 0) goto B371;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B378;
        if (w8 == 0) goto B61;
        Multiplay.MultiLiveUtility.DisconnectMultiLive(/* … */);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if (x24 != 0) goto B115;
        if ((w8 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();

    B106:
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();

    B112:
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        UnresolvedCall();

    B115:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();

    B121:
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();

    B125:
        if (x23 != 0) goto B137;
        if ((w8 & (1UL << 0)) != 0) goto B128;
        UnresolvedCall();

    B128:
        if (w8 != 0) goto B130;
        UnresolvedCall();

    B130:
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();

    B134:
        if ((w8 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();

    B137:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B141;
        UnresolvedCall();

    B141:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B143;
        UnresolvedCall();

    B143:
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        if ((w8 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();

    B147:
        if (x23 != 0) goto B159;
        if ((w8 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();

    B150:
        if (w8 != 0) goto B152;
        UnresolvedCall();

    B152:
        if ((w8 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();

    B154:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();

    B156:
        if ((w8 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();

    B158:
        UnresolvedCall();

    B159:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        FriendUtility.ShowSimpleDialog(/* … */);
        goto B61;
        UnresolvedCall();
        if (x8 == 0) goto B373;
        if (x8 == 0) goto B374;
        if (x8 == 0) goto B166;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B311;

    B166:
        if (w8 != 0) goto B168;
        UnresolvedCall();

    B168:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B377;
        goto B315;
        if (w8 != 0) goto B172;
        UnresolvedCall();

    B172:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B174;
        UnresolvedCall();

    B174:
        if (w8 != 0) goto B176;
        UnresolvedCall();

    B176:
        if ((w8 & (1UL << 0)) != 0) goto B178;
        UnresolvedCall();

    B178:
        if (x23 != 0) goto B190;
        if ((w8 & (1UL << 0)) != 0) goto B181;
        UnresolvedCall();

    B181:
        if (w8 != 0) goto B183;
        UnresolvedCall();

    B183:
        if ((w8 & (1UL << 0)) != 0) goto B185;
        UnresolvedCall();

    B185:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B187;
        UnresolvedCall();

    B187:
        if ((w8 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();

    B189:
        UnresolvedCall();

    B190:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B194;
        UnresolvedCall();

    B194:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();

    B196:
        if (w8 != 0) goto B198;
        UnresolvedCall();

    B198:
        if ((w8 & (1UL << 0)) != 0) goto B200;
        UnresolvedCall();

    B200:
        if (x23 != 0) goto B212;
        if ((w8 & (1UL << 0)) != 0) goto B203;
        UnresolvedCall();

    B203:
        if (w8 != 0) goto B205;
        UnresolvedCall();

    B205:
        if ((w8 & (1UL << 0)) != 0) goto B207;
        UnresolvedCall();

    B207:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B209;
        UnresolvedCall();

    B209:
        if ((w8 & (1UL << 0)) != 0) goto B211;
        UnresolvedCall();

    B211:
        UnresolvedCall();

    B212:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B216;
        UnresolvedCall();

    B216:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B218;
        UnresolvedCall();

    B218:
        if (w8 != 0) goto B220;
        UnresolvedCall();

    B220:
        if ((w8 & (1UL << 0)) != 0) goto B222;
        UnresolvedCall();

    B222:
        if (x24 != 0) goto B234;
        if ((w8 & (1UL << 0)) != 0) goto B225;
        UnresolvedCall();

    B225:
        if (w8 != 0) goto B227;
        UnresolvedCall();

    B227:
        if ((w8 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();

    B229:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B231;
        UnresolvedCall();

    B231:
        if ((w8 & (1UL << 0)) != 0) goto B233;
        UnresolvedCall();

    B233:
        UnresolvedCall();

    B234:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B238;
        UnresolvedCall();

    B238:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B240;
        UnresolvedCall();

    B240:
        if (w8 != 0) goto B242;
        UnresolvedCall();

    B242:
        if ((w8 & (1UL << 0)) != 0) goto B244;
        UnresolvedCall();

    B244:
        if (x23 != 0) goto B256;
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();

    B247:
        if (w8 != 0) goto B249;
        UnresolvedCall();

    B249:
        if ((w8 & (1UL << 0)) != 0) goto B251;
        UnresolvedCall();

    B251:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B253;
        UnresolvedCall();

    B253:
        if ((w8 & (1UL << 0)) != 0) goto B255;
        UnresolvedCall();

    B255:
        UnresolvedCall();

    B256:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B260;
        UnresolvedCall();

    B260:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B375;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;
        if (w8 != 0) goto B264;
        UnresolvedCall();

    B264:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B266;
        UnresolvedCall();

    B266:
        if (w8 != 0) goto B268;
        UnresolvedCall();

    B268:
        if ((w8 & (1UL << 0)) != 0) goto B270;
        UnresolvedCall();

    B270:
        if (x24 != 0) goto B282;
        if ((w8 & (1UL << 0)) != 0) goto B273;
        UnresolvedCall();

    B273:
        if (w8 != 0) goto B275;
        UnresolvedCall();

    B275:
        if ((w8 & (1UL << 0)) != 0) goto B277;
        UnresolvedCall();

    B277:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B279;
        UnresolvedCall();

    B279:
        if ((w8 & (1UL << 0)) != 0) goto B281;
        UnresolvedCall();

    B281:
        UnresolvedCall();

    B282:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;

    B284:
        // cmp w25, #3
        if (ArmCondition.EQ) goto B347;
        // cmp w25, #1
        if (ArmCondition.EQ) goto B345;
        if (w25 != 0) goto B61;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        DialogUtility.ShowApiError1ButtonDialog(/* … */);
        if (x0 == 0) goto B384;
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        goto B61;

    B289:
        if (w8 != 0) goto B291;
        UnresolvedCall();

    B291:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B293;
        UnresolvedCall();

    B293:
        if (w8 != 0) goto B295;
        UnresolvedCall();

    B295:
        if ((w8 & (1UL << 0)) != 0) goto B297;
        UnresolvedCall();

    B297:
        if (x24 != 0) goto B309;
        if ((w8 & (1UL << 0)) != 0) goto B300;
        UnresolvedCall();

    B300:
        if (w8 != 0) goto B302;
        UnresolvedCall();

    B302:
        if ((w8 & (1UL << 0)) != 0) goto B304;
        UnresolvedCall();

    B304:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B306;
        UnresolvedCall();

    B306:
        if ((w8 & (1UL << 0)) != 0) goto B308;
        UnresolvedCall();

    B308:
        UnresolvedCall();

    B309:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;

    B311:
        if (x8 == 0) goto B381;
        if (x9 == 0) goto B382;
        if (x9 == 0) goto B383;

    B315:
        if (x8 == 0) goto B376;
        if (w8 == 0) goto B322;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        if (w8 != 0) goto B320;
        UnresolvedCall();

    B320:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B379;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        goto B61;

    B322:
        if (w8 != 0) goto B324;
        UnresolvedCall();

    B324:
        _ = ScreenManager.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B326;
        UnresolvedCall();

    B326:
        if (w8 != 0) goto B328;
        UnresolvedCall();

    B328:
        if ((w8 & (1UL << 0)) != 0) goto B330;
        UnresolvedCall();

    B330:
        if (x25 != 0) goto B342;
        if ((w8 & (1UL << 0)) != 0) goto B333;
        UnresolvedCall();

    B333:
        if (w8 != 0) goto B335;
        UnresolvedCall();

    B335:
        if ((w8 & (1UL << 0)) != 0) goto B337;
        UnresolvedCall();

    B337:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B339;
        UnresolvedCall();

    B339:
        if ((w8 & (1UL << 0)) != 0) goto B341;
        UnresolvedCall();

    B341:
        UnresolvedCall();

    B342:
        if (x20 == 0) goto B370;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B380;
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        goto B61;

    B345:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        DialogUtility.ShowApiError2ButtonDialog(/* … */);
        if (x0 == 0) goto B386;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        goto B61;

    B347:
        if (w8 != 0) goto B349;
        UnresolvedCall();

    B349:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B385;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        goto B61;

    B351:
        UnresolvedCall();

    B352:
        UnresolvedCall();
        goto B534;

    B353:
        UnresolvedCall();
        goto B534;

    B354:
        UnresolvedCall();
        goto B534;

    B355:
        UnresolvedCall();
        goto B534;

    B356:
        UnresolvedCall();
        goto B534;

    B357:
        UnresolvedCall();
        goto B534;

    B358:
        UnresolvedCall();
        goto B534;

    B359:
        UnresolvedCall();
        goto B534;

    B360:
        UnresolvedCall();
        goto B534;

    B361:
        UnresolvedCall();
        goto B534;

    B362:
        UnresolvedCall();
        goto B534;

    B363:
        UnresolvedCall();
        goto B534;

    B364:
        UnresolvedCall();
        goto B534;

    B365:
        UnresolvedCall();
        goto B534;

    B366:
        UnresolvedCall();
        goto B534;

    B367:
        UnresolvedCall();
        goto B534;

    B368:
        UnresolvedCall();
        goto B534;

    B369:
        UnresolvedCall();
        goto B534;

    B370:
        UnresolvedCall();
        goto B534;

    B371:
        UnresolvedCall();
        goto B534;

    B372:
        UnresolvedCall();
        goto B534;

    B373:
        UnresolvedCall();
        goto B534;

    B374:
        UnresolvedCall();
        goto B534;

    B375:
        UnresolvedCall();
        goto B534;

    B376:
        UnresolvedCall();
        goto B534;

    B377:
        UnresolvedCall();
        goto B534;

    B378:
        UnresolvedCall();
        goto B534;

    B379:
        UnresolvedCall();
        goto B534;

    B380:
        UnresolvedCall();
        goto B534;

    B381:
        UnresolvedCall();
        goto B534;

    B382:
        UnresolvedCall();
        goto B534;

    B383:
        UnresolvedCall();
        goto B534;

    B384:
        UnresolvedCall();
        goto B534;

    B385:
        UnresolvedCall();
        goto B534;

    B386:
        UnresolvedCall();
        goto B534;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;
        goto B528;

    B528:
        // cmp w1, #1
        if (ArmCondition.NE) goto B535;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B533;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B532;
        UnresolvedCall();

    B532:
        TailCall(CP.LogUtility.LogException);

    B533:
        UnresolvedCall();
        UnresolvedCall();

    B534:
        UnresolvedCall();

    B535:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishRetryAuthentication<A, B>(APICore<A, B> apiCore, bool isSuccess)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B5;

    B2:
        if (w21 == 0) goto B6;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.APIManager.CallRetry<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        if (w21 != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SceneManager.RequestScene);

    B8:
        UnresolvedCall();
    }

    private void OpenStoreURL()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Application.OpenURL);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Application.OpenURL);
    }

    private void Recertification()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = UserAccountManager.DeviceId;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserAuthAPI>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        APIManager.GetExecutingAPI(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupInstance(APIExecutor apiexec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public static APIExecutor get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnityEngine.GameObject.Find(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 18.
}

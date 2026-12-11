// Sekai.CaptchaCoordinator
namespace Sekai;

class CaptchaCoordinator
{
    static CaptchaCoordinator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static void CallOnEnd(bool resend)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B3;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B8:
        CallIndirect(x9);
        goto B3;

    B9:
        UnresolvedCall();
        goto B17;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogException(/* … */);
        return;

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetToken()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private static void InvokeSafely(Action action)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(CP.LogUtility.LogException);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsWaiting(string apiId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        if (x0 == 0) goto B16;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B23;
        goto B13;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void OnDialogFinished(CaptchaResult result, string newToken)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B54;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        if (w19 == 0) goto B14;
        // cmp w19, #4
        if (ArmCondition.NE) goto B28;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        CaptchaCoordinator.CallOnEnd(/* … */);
        TailCall(Sekai.CaptchaCoordinator.ResumeSerialQueue);

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CaptchaCoordinator.CallOnEnd(/* … */);
        if (x21 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B18:
        CaptchaCoordinator.InvokeSafely(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        CaptchaCoordinator.CallOnEnd(/* … */);
        if (x21 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B33;

    B32:
        CaptchaCoordinator.InvokeSafely(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B32;
        UnresolvedCall();
        goto B32;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CaptchaCoordinator.ResumeSerialQueue(/* … */);

    B46:
        return;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CaptchaCoordinator.ResumeSerialQueue(/* … */);
        if (x22 == 0) goto B46;
        CallIndirect(x8);
        goto B46;

    B52:
        UnresolvedCall();
        goto B60;

    B53:
        UnresolvedCall();
        goto B60;

    B54:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogException(/* … */);
        return;

    B59:
        UnresolvedCall();
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B75;
        goto B67;
        goto B71;
        goto B67;
        goto B71;
        goto B67;
        goto B71;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void Request(string apiId, Action onToken, Action onInterrupted, Action<CaptchaResult> showFailure)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x9 == 0) goto B10;
        if (w8 == 0) goto B13;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B25;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B14:
        if (w9 == 0) goto B17;
        if (x8 != 0) goto B19;
        goto B22;

    B17:
        UnresolvedCall();
        if (w9 == 0) goto B26;
        if (x8 == 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B29;

    B21:
        CallIndirect(x9);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CaptchaCoordinator.ShowDialog(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        if (x8 != 0) goto B19;
        goto B22;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B39;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(Sekai.CaptchaCoordinator.OnDialogFinished);

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ResumeSerialQueue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        APIManager.DequeueSerialExecuteAPI(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
        goto B13;
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogException);

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ShowDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = UniWebView.IsWebViewSupported;
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B3:
        if (w8 == 0) goto B20;

    B4:
        TailCall(Sekai.CaptchaCoordinator.OnDialogFinished);

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = UniWebView.IsWebViewSupported;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B12:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B14:
        if (w8 == 0) goto B26;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogErrorNoPrefix(/* … */);
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        TailCall(Sekai.CaptchaCoordinator.OnDialogFinished);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B22:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B28;
        TailCall(Unresolved);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B28:
        UnresolvedCall();
    }

    public static bool get_IsRequesting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static int get_WaitingCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}

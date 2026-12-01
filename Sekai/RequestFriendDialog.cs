// Sekai.RequestFriendDialog
namespace Sekai;

class RequestFriendDialog
{
    public RequestFriendDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickCancel()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickCancel);
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        RequestFriendDialog.Validate(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x1 == 0) goto B12;
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);

    B10:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(long targetUserId, Action<string> onRequest, Action onCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B20;

    B5:
        UnresolvedCall();

    B6:

    B20:
        UnresolvedCall();
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x1
        if (ArmCondition.NE) goto B17;
        // cmp x9, x1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B16;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B13:
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x0 == 0) goto B16;
        TailCall(TMPro.TMP_InputField.set_characterLimit);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    protected bool Validate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.String.Trim(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w8, w9
        if (ArmCondition.LE) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B14;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

}

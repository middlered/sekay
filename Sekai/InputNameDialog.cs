// Sekai.InputNameDialog
namespace Sekai;

class InputNameDialog
{
    public InputNameDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void ExecuteAPI()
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
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        // cmp w8, #0
        if (ArmCondition.GT) goto B12;
        if (x0 == 0) goto B11;
        CallIndirect(x9);

    B12:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        CallConstructor<UserNameAPIRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<PatchUserNameAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B12;
        InputNameDialog.Validate(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.InputNameDialog.ExecuteAPI);

    B12:
        TailCall(Sekai.Common1ButtonDialog.OnClickOK);

    B13:
        UnresolvedCall();
    }

    private void OnFinishUserNameAPI(APICore<UserNameAPIRequest, UserNameAPIResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B9;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        Common1ButtonDialog.OnClickOK(/* … */);
        _ = TutorialManager.IsTutorial;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(AdjustManager.TrackEvent);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        return;

    B8:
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
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.String.Trim(/* … */);
        TMPro.TMP_InputField.set_text(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #0xb
        if (ArmCondition.GE) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        NGWordChecker.CheckNGWords(/* … */);
        if (w0 == 0) goto B16;
        NGWordChecker.ShowNGWordSubWindow(/* … */);
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B17;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

}

// Sekai.InheritConfirmDialog
namespace Sekai;

class InheritConfirmDialog
{
    public InheritConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public static string CreateInheritLimitMessage(string baseMessage, UserRestrictInfo restrictInfo, int inheritLimitRestCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Concat(/* … */);
        InheritConfirmDialog.GetWarningAppendString(/* … */);
        TailCall(System.String.Concat);
    }

    private APIErrorHandleActionAssign ErrorHandledInheritPlatform(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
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
        if (x20 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w8, #0x199
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #0x195
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0x194
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        goto B21;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        InheritConfirmDialog.ShowSubWindow(/* … */);
        UnresolvedCall();
        goto B20;

    B13:
        EventUtility.GetInheritLimitEndString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B16:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.GetFormat(/* … */);
        InheritConfirmDialog.ShowSubWindow(/* … */);
        WordingManager.Get(/* … */);
        UnresolvedCall();

    B20:

    B21:
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecutePlatformInherit()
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

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<PutUserPlatformInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B11;

    B7:
        UnresolvedCall();
        CallConstructor<PostPlatformInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B9:
        if (x8 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private static string GetWarningAppendString(UserRestrictInfo restrictInfo, bool isWarningTextNull, int restTransferCount)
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

    B2:
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B15;
        // cmp w19, #1
        if (ArmCondition.LT) goto B16;
        // cmp w8, #0
        // cmp w21, #0
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B8:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.GetFormat(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        // cmp w8, #0
        // cmp w21, #0
        UnresolvedCall();
        EventUtility.GetInheritLimitEndString(/* … */);
        if (x21 == 0) goto B23;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B19:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.WordingManager.GetFormat);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InheritIDPassSetup(string inheritId, string password, UserGamedata userGamedata, PlatformInheritResponse inheritData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x1 == 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetWordingText(/* … */);
        InheritConfirmDialog.SetupInheritLimitText(/* … */);
        if (x8 == 0) goto B14;
        TailCall(Sekai.InheritConfirmDialog.SeupViewContents);

    B14:
        UnresolvedCall();
    }

    public void InheritPlatformSetup(InheritConfirmDialog.WriteMode writeMode, UserGamedata userGamedata, UserRestrictInfo userRestrictInfo, InheritConfirmDialog.InheritType inheritType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int64.ToString(/* … */);
        if (x23 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B13;
        if (w21 != 0) goto B17;
        if (x0 == 0) goto B19;
        goto B16;

    B13:
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B19;

    B16:
        UI.CustomTextMesh.SetWordingText(/* … */);

    B17:
        InheritConfirmDialog.SetupInheritLimitText(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.InheritConfirmDialog.SeupViewContents);

    B19:
        UnresolvedCall();
    }

    protected override void OnClickOK()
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

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B9;
        TailCall(Sekai.InheritConfirmDialog.ExecutePlatformInherit);

    B6:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B7:
        UnresolvedCall();
        CallConstructor<PostUserInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B21;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void OnFinishIPassInherit(APICore<EmptyRequest, PlatformInheritResponse> param)
    {
        // Generated implementations: 1, 36 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B8;
        InheritLimitData.Delete(/* … */);
        MVOnlyDeckCacheData.InitMVOnlyDeckCache(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B15;
        TailCall(AppLovinManager.InheritSuccessProgress);

    B8:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x195
        if (ArmCondition.NE) goto B12;
        return;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        TailCall(Sekai.InheritConfirmDialog.ShowSubWindow);

    B15:
        UnresolvedCall();
    }

    private void OnFinishInheritPlatform(APICore<EmptyRequest, PlatformInheritResponse> param)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        InheritLimitData.Delete(/* … */);
        MVOnlyDeckCacheData.InitMVOnlyDeckCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(AppLovinManager.InheritSuccessProgress);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnFinishRegisterPlatformAccount(APICore<UserInheritRequest, UserInheritResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w22, #0x12
        WordingManager.Get(/* … */);
        TailCall(Sekai.InheritConfirmDialog.ShowSubWindow);

    B7:
        UnresolvedCall();
    }

    private void PreparePlatformInherit()
    {
        TailCall(Sekai.InheritConfirmDialog.ExecutePlatformInherit);
    }

    public void RegisterSetup(InheritConfirmDialog.WriteMode writeMode, UserRestrictInfo restrictInfo, InheritConfirmDialog.InheritType inheritType, string descriptionMessageKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B26;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x22 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B22;
        if (w21 != 0) goto B25;
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetText(/* … */);
        goto B25;

    B22:
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B25:
        InheritConfirmDialog.SetupInheritLimitText(/* … */);
        TailCall(Sekai.InheritConfirmDialog.SeupViewContents);

    B26:
        UnresolvedCall();
    }

    private void SetupInheritLimitText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x20 == 0) goto B13;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        System.Text.StringBuilder.AppendLine(/* … */);
        if (x0 == 0) goto B13;
        DialogSizeFitter.Setup(/* … */);
        if (x22 == 0) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x22 == 0) goto B13;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B10:
        InheritConfirmDialog.GetWarningAppendString(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x19 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SeupViewContents(bool isInheritLimit)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B10;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        goto B9;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        if (w20 == 0) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void ShowInheritSuccessDialog(string bodyKey)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B9;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        System.String.Concat(/* … */);
        InheritConfirmDialog.GetWarningAppendString(/* … */);
        System.String.Concat(/* … */);

    B9:
        TailCall(Sekai.InheritConfirmDialog.ShowSubWindow);
    }

    private void ShowSubWindow(string message)
    {
        // Generated implementations: 1, 276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B7:
        UnresolvedCall();
    }

    public void UnregisterSetup(InheritConfirmDialog.WriteMode writeMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Int64.ToString(/* … */);
        if (x21 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B20:
        TailCall(Sekai.InheritConfirmDialog.SeupViewContents);

    B21:
        UnresolvedCall();
    }

}

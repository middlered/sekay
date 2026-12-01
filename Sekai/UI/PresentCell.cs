// Sekai.UI.PresentCell
namespace Sekai.UI;

class PresentCell
{
    public PresentCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    private void OnClickAdRewardRecieveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.AdRewardManager.DisplayAd);

    B4:
        UnresolvedCall();
    }

    private void OnClickReceiveButton()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnFinishedCompletedReward()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Setup(UserPresentData userPresent, int indexNumber, Action<string, int> onClickReceive)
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
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        UI.PresentCellView.SetThumbnail(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LE) goto B7;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        goto B8;

    B7:

    B8:
        if (x23 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp x9, #0
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        if (w9 == 0) goto B42;
        System.TimeSpan.op_Inequality(/* … */);
        if (w0 != 0) goto B43;

    B16:
        _ = UserPresentData.ReceiveStatus;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B37;

    B17:
        // cmp w0, #1
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);

    B21:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UserPresentData.ReceiveStatus;
        if (x21 == 0) goto B39;
        // cmp w0, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B39;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        TailCall(UnityEngine.GameObject.SetActive);

    B42:
        UnresolvedCall();
        System.TimeSpan.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        Extensions.TimeSpanExtensions.ToDisplayString(/* … */);
        // cmp x0, #0
        _ = UserPresentData.ReceiveStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;

    B37:
        if (w8 != 0) goto B20;
        goto B19;

    B39:
        UnresolvedCall();
    }

    public void SetupAdReward(int indexNumber, Action onClickAdRewardRecieve, MasterAdReward masterDataReward, int adRewardDailyCount)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B51;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B51;
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x0 == 0) goto B51;
        UI.PresentCellView.SetThumbnail(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B47;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B51;
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TimeUtility.GetCurrentTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = System.DateTime.Hour;
        // cmp w8, w20
        if (ArmCondition.GE) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = System.DateTime.Date;
        goto B52;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = System.DateTime.Date;
        System.DateTime.AddDays(/* … */);

    B52:
        System.DateTime.AddHours(/* … */);
        if (w9 == 0) goto B56;
        System.DateTime.op_Subtraction(/* … */);
        if (w9 == 0) goto B57;

    B54:
        Extensions.TimeSpanExtensions.ToDisplayString(/* … */);
        if (x19 != 0) goto B58;
        goto B51;

    B47:
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B24;
        goto B23;

    B56:
        UnresolvedCall();
        System.DateTime.op_Subtraction(/* … */);
        if (w9 != 0) goto B54;

    B57:
        UnresolvedCall();
        Extensions.TimeSpanExtensions.ToDisplayString(/* … */);
        if (x19 == 0) goto B51;

    B58:
        if (x0 == 0) goto B51;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B51:
        UnresolvedCall();
    }

    private void ShowAdRewardDialog(AdRewardManager.AdRewardState state, UserResource[] userResources)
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
        if (w20 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B43;
        // cmp w8, #1
        if (x22 == 0) goto B12;
        if (x20 == 0) goto B19;
        if (ArmCondition.LT) goto B26;

    B9:
        if (x23 == 0) goto B43;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B9;
        goto B26;

    B12:
        if (x20 == 0) goto B25;
        if (ArmCondition.LT) goto B26;

    B15:
        if (x23 == 0) goto B43;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B43;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B15;
        goto B26;

    B19:
        if (ArmCondition.LT) goto B26;

    B21:
        if (x23 == 0) goto B43;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B21;
        goto B26;

    B25:
        if (ArmCondition.GE) goto B41;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x22 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UIUtility.ShowRewardDialog(/* … */);
        if (x20 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        if (x21 == 0) goto B43;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B43;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B37:
        if (x8 == 0) goto B39;
        CallIndirect(x9);

    B39:
        if (x21 == 0) goto B43;
        TailCall(Sekai.ChainDialogPlayer.Play);

    B41:
        if (x8 == 0) goto B43;
        System.String.op_Equality(/* … */);

    B43:
        UnresolvedCall();
    }

}

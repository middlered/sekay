// Sekai.ScreenLayerPlayerProfile
namespace Sekai;

class ScreenLayerPlayerProfile
{
    public ScreenLayerPlayerProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private TotalPowerDataModel CreateTotalPowerDataModel()
    {
        TailCall(Sekai.EventUtility.CreateCurrentEventTotalPowerDataModel);
    }

    public override object GetStackObject()
    {
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B67;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;

    B6:
        ScreenManager.ShowBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.IsExistInScreenMap(/* … */);
        if (w0 == 0) goto B17;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x20 == 0) goto B67;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.set_EnableScreenShot(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        UnresolvedCall();
        if (w8 == 0) goto B27;
        if (x8 == 0) goto B31;
        // cmp w12, w10
        if (ArmCondition.HS) goto B33;
        // cmp w12, w10
        if (ArmCondition.LO) goto B34;

    B25:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B57;
        goto B67;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B67;
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        goto B53;

    B31:
        UnresolvedCall();
        if (x8 != 0) goto B57;
        goto B67;

    B33:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B25;

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B57:
        // cmp w10, #1
        if (ArmCondition.NE) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        if ((w22 & (1UL << 0)) != 0) goto B65;
        goto B68;

    B60:
        if ((w9 & (1UL << 0)) == 0) goto B54;

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        _ = CustomProfile.CustomProfileUtility.IsSetToCustomProfile;
        if (x8 == 0) goto B67;
        if ((w22 & (1UL << 0)) == 0) goto B68;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B68;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        if (x8 == 0) goto B67;
        CustomProfile.CustomProfileUtility.GetCardGroupData(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileViewer.BootArgs>(/* … */);
        if (x8 != 0) goto B71;

    B67:
        UnresolvedCall();

    B68:
        if ((w22 & (1UL << 0)) == 0) goto B70;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B48;
        goto B71;

    B70:

    B71:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        ScreenLayer.ScreenBootDone(/* … */);
        return;
    }

    private void OnCopyUserId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.Int64.ToString(/* … */);
        if (x19 == 0) goto B13;
        IDCopyCompleteSubWindowDialog.Setup(/* … */);
        if (w8 == 0) goto B12;
        TailCall(UnityEngine.GUIUtility.set_systemCopyBuffer);

    B12:
        UnresolvedCall();
        TailCall(UnityEngine.GUIUtility.set_systemCopyBuffer);

    B13:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        TailCall(Sekai.ScreenLayer.OnExitScene);
    }

    protected override void OnExitStart()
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
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B46;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        goto B16;

    B60:

    B16:
        // cmp x25, x9
        if (ArmCondition.GE) goto B55;
        if (x9 == 0) goto B60;
        if (x8 == 0) goto B61;
        goto B22;

    B20:
        _ = CustomProfile.CommentContentView.Value;

    B21:
        if (x8 == 0) goto B61;

    B22:
        // cmp x25, x9
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B61;
        // cmp w23, w9
        if (ArmCondition.GE) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B61;
        // cmp x25, x9
        if (ArmCondition.HS) goto B57;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B61;
        // cmp w9, w11
        if (ArmCondition.LO) goto B61;
        // cmp x11, x10
        if (ArmCondition.NE) goto B61;
        // cmp w10, #4
        if (ArmCondition.EQ) goto B38;
        // cmp w10, #1
        if (ArmCondition.NE) goto B21;
        // cmp w9, w11
        if (ArmCondition.LO) goto B61;
        // cmp x8, x10
        if (ArmCondition.NE) goto B61;
        _ = CustomProfile.TwitterContentView.Value;
        goto B21;

    B38:
        // cmp w9, w11
        if (ArmCondition.LO) goto B61;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B20;

    B61:
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B61;
        _ = UserProfileView.Comment;
        if (x0 == 0) goto B61;
        _ = UserProfileView.Twitterid;
        ScreenLayerPlayerProfile.UpdateProfielAPI(/* … */);
        if (x8 == 0) goto B61;
        if (x9 == 0) goto B61;

    B46:
        if (w8 != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B54;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B61;
        ScreenManager.RemoveScreen(/* … */);

    B54:
        return;

    B55:
        ScreenLayerPlayerProfile.UpdateProfielAPI(/* … */);
        if (w8 != 0) goto B48;
        goto B47;

    B57:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        if (x0 == 0) goto B6;
        UserProfileView.Release(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        ScreenLayer.OnFinishStartAnimation(/* … */);
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UserProfileView.PlayMemorialAnimation);

    B6:
        UnresolvedCall();
    }

    private void OnFinishUserProfileAPI(APICore<PutUserProfileRequest, SuiteUserCommonResponse> apiCore)
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B51;
        // cmp w9, #1
        if (ArmCondition.NE) goto B51;
        // cmp x8, #0
        if (x0 != 0) goto B52;
        goto B46;

    B51:
        if (x0 == 0) goto B46;

    B52:
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x8 == 0) goto B46;
        // cmp w9, #1
        if (ArmCondition.NE) goto B23;
        if (x9 == 0) goto B23;
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        // cmp w9, #1
        if (ArmCondition.LT) goto B41;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        // cmp w8, #0
        ScreenManager.AddScreen(/* … */);
        if (w8 != 0) goto B26;
        goto B25;

    B23:
        if (x0 == 0) goto B46;
        UserProfileView.Setup(/* … */);
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B33;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B31:
        if (x20 == 0) goto B46;
        ScreenLayerHeader.DeactiveFriendButton(/* … */);
        ScreenLayerHeader.DetectiveCommunityReportButton(/* … */);
        ScreenLayerHeader.DeactiveBlockListButton(/* … */);

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x20 == 0) goto B46;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B46;
        UserProfileView.SetChangedPlayerNameAction(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.ForceBackUIScreen(/* … */);
        if (w8 != 0) goto B26;
        goto B25;

    B46:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 1760 bytes, 102 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: Sekai.UserProfileView.DisposeMoviesAsync x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateProfielAPI(string newCommenct, string newTwitterId)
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
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B4:
        UnresolvedCall();
        CallConstructor<PutUserProfileRequest>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B6;

    B6:
        if (x22 == 0) goto B12;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;

    B13:
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserProfileAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public bool get_ShowCustomProfile()
    {
        if (x8 == 0) goto B3;
        // cmp w9, #1
        if (ArmCondition.NE) goto B3;
        // cmp x8, #0
        return Result();

    B3:
        return Result();
    }

}

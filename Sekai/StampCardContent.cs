// Sekai.StampCardContent
namespace Sekai;

class StampCardContent
{
    public StampCardContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddMissionButton(StampMissionData missionData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        StampCardMissionButton.Setup(/* … */);
        if (x0 == 0) goto B18;
        _ = StampCardData.CardAssetBundleName;
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B18;
        TailCall(Sekai.StampCardCompleteMissionIcon.Setup);

    B13:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        StampCardMissionButton.Setup(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Unresolved);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private bool CanOpenMissionDetailDialog(StampMissionData missionData)
    {
        if (x1 == 0) goto B4;
        if (w8 == 0) goto B3;
        return Result();

    B3:
        _ = StampMissionData.Progress;
        _ = StampMissionData.Requirement;
        // cmp w20, w0
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ExecuteApi(int id, MissionType missionType, Action<APICore<UserMissionReceiveRequest, UserMissionReceiveResponse>> onAPICallBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.StampCardContent.ExecuteApi);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    private void ExecuteApi(int[] ids, MissionType missionType, Action<APICore<UserMissionReceiveRequest, UserMissionReceiveResponse>> onAPICallBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserMissionReceiveRequest>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserMissionReceiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void HideUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private bool IsInSeason()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B8:
        UnresolvedCall();
    }

    private bool IsProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnClickAllReceiveButton()
    {
        // Generated implementations: 3, 788 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        StampCardContent.IsInSeason(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B28;
        if (x23 == 0) goto B29;
        if (w8 != 0) goto B6;
        _ = StampMissionData.Progress;
        _ = StampMissionData.Requirement;
        // cmp w24, w0
        if (ArmCondition.LT) goto B6;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        goto B6;

    B18:
        TailCall(Sekai.StampCardContent.ShowReceiveErrorDialog);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (w8 == 0) goto B23;
        if (x22 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x22 != 0) goto B27;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        StampCardContent.ShowUICover(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StampCardContent.ExecuteApi(/* … */);
        return;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickMissionButton(StampCardMissionButton button)
    {
        // Generated implementations: 3, 576 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        StampCardContent.IsInSeason(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B55;
        UnresolvedCall();
        if (x22 == 0) goto B55;
        if (w8 != 0) goto B8;
        _ = StampMissionData.Progress;
        _ = StampMissionData.Requirement;
        // cmp w23, w0
        if (ArmCondition.GE) goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B55;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B55;
        TailCall(Sekai.PanelMissionDetailDialog.Setup);

    B13:
        TailCall(Sekai.StampCardContent.ShowReceiveErrorDialog);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B18;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B54;

    B18:
        if (x22 == 0) goto B55;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x23 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B56;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B58;
        UnresolvedCall();
        goto B36;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        StampCardContent.ShowUICover(/* … */);
        if (x8 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        if (x0 == 0) goto B55;
        if (w8 == 0) goto B60;
        StampCardContent.ExecuteApi(/* … */);

    B54:
        return;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask PlayCompleteAnimation()
    {
        // Async MoveNext: 1184 bytes, 74 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Generated implementations: 2, 1196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(StampCardData data, AssetBundleLoader loader, Action onClickChangeCard)
    {
        if (x23 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        TailCall(Sekai.StampCardContent.ShowChangeCardButtonIfNeeded);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupAllReceiveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = StampCardData.IsDummy;
        if (x20 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        StampCardContent.UpdateAllReceiveButton(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsCommonButton.SetDefaultFontDB);

    B8:
        UnresolvedCall();
    }

    public override void SetupContent()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x8 == 0) goto B34;
        if (x20 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        StampCardContent.AddMissionButton(/* … */);
        goto B6;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B34;
        _ = StampCardData.CardAssetBundleName;
        if (x21 == 0) goto B34;
        StampCardBoard.Setup(/* … */);
        StampCardContent.SetupAllReceiveButton(/* … */);
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #0
        if (x0 != 0) goto B31;
        goto B34;

    B28:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;

    B31:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        BaseStampCardContent.SetupCardNumber(/* … */);
        CallIndirect(x9);

    B33:
        return;

    B34:
        UnresolvedCall();
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void SetupCover()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.gameObject;
        if (w21 == 0) goto B16;
        goto B20;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.gameObject;

    B16:
        StampCardContent.IsProgress(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B20;

    B18:
        if (x0 == 0) goto B22;
        _ = StampCardData.IsDummy;

    B20:
        if (x20 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    private void ShowChangeCardButtonIfNeeded(Action onClickChangeCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = StampCardData.IsDummy;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B11;
        StampCardContent.IsProgress(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ShowCharacterRankExpRewardDialogIfNeeded()
    {
        // Async MoveNext: 3868 bytes, 237 blocks, 96 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.CharacterRankExpRewardDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StampCardContent.ShowCharacterRankUpAnimation x1
        // Async call: Sekai.StampCardContent.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetCharacter x1
        // Async call: System.Action..ctor x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 3912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowCharacterRankUpAnimation(UserCharacter before, UserCharacter after, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCharacterRank(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerCharacterRankUp.ViewData>(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        TailCall(Sekai.ScreenLayerCharacterRankUp.SetData);

    B13:
        UnresolvedCall();
    }

    private void ShowReceiveErrorDialog()
    {
        // Generated implementations: 1, 88 bytes total.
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
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private void ShowRewardDialog(int characterId, int before, int after, Action onFinish)
    {
        // Generated implementations: 2, 108 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B100;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        MasterDataManager.GetMasterChallengeLiveSlotReleaseLevels(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B100;
        MasterDataManager.GetMasterCharacterRanks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (x23 == 0) goto B10;

    B7:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B13;
        goto B100;

    B9:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B100;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B77;

    B18:

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();

    B38:
        if (x22 == 0) goto B97;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B43;

    B41:
        if (ArmCondition.GE) goto B94;

    B42:
        // cmp x21, x8
        if (ArmCondition.GE) goto B52;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B89;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x27 == 0) goto B92;
        // cmp w8, #1
        if (x20 == 0) goto B41;
        if (ArmCondition.LT) goto B42;

    B50:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B50;
        goto B42;

    B52:
        if (x21 == 0) goto B98;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        if (x20 == 0) goto B64;
        goto B58;

    B56:

    B57:
        // cmp w22, w8
        if (ArmCondition.GE) goto B19;

    B58:
        if (x9 == 0) goto B91;
        if (x23 == 0) goto B90;
        // cmp w9, #1
        if (ArmCondition.LT) goto B57;

    B62:
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B62;
        goto B56;

    B64:

    B65:
        if (x11 == 0) goto B91;
        if (x11 == 0) goto B90;
        // cmp w11, #0
        if (ArmCondition.GT) goto B93;
        // cmp w9, w8
        if (ArmCondition.LT) goto B65;
        goto B19;

    B70:
        if (x24 == 0) goto B80;

    B71:
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B79;

    B76:
        CallIndirect(x8);
        if (x0 != 0) goto B18;

    B77:
        UnresolvedCall();
        goto B141;

    B78:

    B79:
        CallIndirect(x8);

    B80:
        if (x23 != 0) goto B101;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B83;
        if (w19 != 0) goto B87;

    B83:
        if (x20 == 0) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        UIUtility.ShowRewardDialog(/* … */);

    B87:
        return;

    B88:
        UnresolvedCall();
        goto B141;

    B89:
        UnresolvedCall();
        goto B141;

    B90:
        UnresolvedCall();
        goto B141;

    B91:
        UnresolvedCall();
        goto B141;

    B92:
        UnresolvedCall();
        goto B141;

    B93:
        UnresolvedCall();
        goto B141;

    B94:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        goto B141;

    B95:
        UnresolvedCall();
        goto B141;

    B96:
        UnresolvedCall();
        goto B141;

    B97:
        UnresolvedCall();
        goto B141;

    B98:
        UnresolvedCall();
        goto B141;

    B99:
        UnresolvedCall();
        goto B141;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B118;
        goto B118;
        goto B118;
        goto B124;
        goto B118;
        goto B118;
        goto B118;

    B118:
        goto B125;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B71;
        goto B80;

    B128:
        goto B130;

    B130:
        if (x8 == 0) goto B138;
        if (x9 == 0) goto B135;

    B133:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B136;
        if (ArmCondition.NE) goto B133;

    B135:
        UnresolvedCall();
        goto B137;

    B136:

    B137:
        CallIndirect(x8);

    B138:
        if (x23 != 0) goto B140;
        UnresolvedCall();

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();
    }

    public void ShowUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B3:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsFillCover.set_FillColor);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateAllReceiveButton()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B11;

    B6:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    private void UpdateCompleteMissionButtunStatus()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B10;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B10:
        if (x0 == 0) goto B13;
        StampMissionData.UpdateProgressData(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.StampCardMissionButton.UpdateView);

    B13:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}

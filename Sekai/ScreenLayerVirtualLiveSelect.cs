// Sekai.ScreenLayerVirtualLiveSelect
namespace Sekai;

class ScreenLayerVirtualLiveSelect
{
    public ScreenLayerVirtualLiveSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeContent(ScreenLayerVirtualLiveSelect.ContentType type)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #2
        VirtualLiveRoomIdCreateContent.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #3
        TailCall(Sekai.RoomIdJoinContent.SetActive);

    B5:
        UnresolvedCall();
    }

    private void CheckRuleSlide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UserDataManager.GetUnreadRuleSlideTopics(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterRuleSlide(/* … */);
        if (x0 == 0) goto B18;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        // cmp w24, w8
        if (ArmCondition.LT) goto B10;
        goto B17;

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void DestroySVLControllers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B23;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B67;

    B54:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B70;

    B55:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B56:
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B57:
        if (w9 == 0) goto B73;

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B74;

    B59:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 == 0) goto B77;

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B61:
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B62:
        if (w9 == 0) goto B80;

    B63:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B51;
        TailJumpIndirect(x3);

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Disconnect(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B51;
        SuperVirtualLive.MatchingController.Destroy(/* … */);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B55;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B32:
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = SuperVirtualLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B72:
        UnresolvedCall();
        if (w9 != 0) goto B58;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B74:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (w9 != 0) goto B60;

    B77:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B45:
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        _ = StreamingLive.LobbyMultiplayController.Instance;
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B79:
        UnresolvedCall();
        if (w9 != 0) goto B63;

    B80:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B64;

    B50:
        return;

    B51:
        UnresolvedCall();
    }

    private void DisablePreDownloadButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    private void ExitCharacterSelectScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.RemoveScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B20;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if (x20 == 0) goto B23;
        ScreenLayerHeader.ShowMenuButton(/* … */);
        ScreenLayerHeader.ShowPlayerInfo(/* … */);

    B20:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.ScreenLayerLive2DCharacter.FadeInScreen);

    B23:
        UnresolvedCall();
    }

    private void FadeInScreen()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B2:
        UnresolvedCall();
    }

    private void FadeOutScreen()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private void FilterPublishedLives()
    {
        // Generated implementations: 3, 960 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        VirtualLiveUtility.GetPublishedLiveMap(/* … */);
        if (w8 == 0) goto B7;

    B3:
        if (x21 != 0) goto B11;
        goto B8;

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
        VirtualLiveUtility.GetPublishedLiveMap(/* … */);
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B26;
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
    }

    private MasterVirtualLive GetSoloVirtualLiveRepresentativeLive(MasterVirtualLive[] lives)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B7:

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B8;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private MasterGameCharacter GetVirtualMessageCharacter(MasterVirtualLive virtualLive)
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
        if (x19 == 0) goto B27;
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        if (w9 == 0) goto B28;
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 != 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;
        goto B14;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B32:
        if (w8 == 0) goto B38;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B34:
        if (w8 == 0) goto B24;

    B35:
        goto B41;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B24:
        UnresolvedCall();
        goto B35;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B18:
        if (w8 == 0) goto B42;

    B40:

    B41:
        CP.LogUtility.LogError(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B42:
        UnresolvedCall();
        goto B40;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B19;
        UserDataManager.RemoveTemporaryCache(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.AddScreen(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.VirtualLiveMessageShopService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.DestroySVLControllers);

    B19:
        UnresolvedCall();
    }

    private void OnClickCell(VirtualLiveSelectData.Setting setting)
    {
        // Async MoveNext: 780 bytes, 34 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskVoid.Forget x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.OnClickGroupingVirtualLiveCell x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.get_IsGroupedVirtualLive x1
        // Generated implementations: 2, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCellInfo(VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B27;
        _ = ApiData.MasterVirtualLiveGroup.IsSoloVirtualLive;
        if (w0 == 0) goto B27;
        ScreenLayerVirtualLiveSelect.GetSoloVirtualLiveRepresentativeLive(/* … */);
        if (x0 == 0) goto B31;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B41;

    B19:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B21:
        if (w8 == 0) goto B48;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B39;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.VirtualLiveInfoDialog.Setup);

    B31:
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B33:
        if (w8 == 0) goto B45;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:

    B39:
        TailCall(CP.LogUtility.LogError);

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B41:
        if (x20 == 0) goto B8;
        TailCall(Sekai.SoloVirtualLiveInfoDialog.Setup);

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B8:
        UnresolvedCall();
    }

    private void OnClickCharacterSelectBackButton()
    {
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.ExitCharacterSelectScreen);
    }

    private void OnClickCreatePrivateRoom(VirtualLiveSelectData.Setting setting)
    {
        if (x0 == 0) goto B7;
        _ = ApiData.MasterVirtualLiveGroup.IsSoloVirtualLive;
        if (w0 == 0) goto B7;
        ScreenLayerVirtualLiveSelect.ShowSoloVirtualLiveCharacterSelect(/* … */);
        return;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    public void OnClickEnterPrivateRoom()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.PreDownload);
    }

    private void OnClickGroupingVirtualLiveCell(VirtualLiveSelectData.Setting setting)
    {
        // Generated implementations: 2, 148 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = ApiData.MasterVirtualLiveGroup.IsSoloVirtualLive;
        if (w0 == 0) goto B50;
        ScreenLayerVirtualLiveSelect.ShowSoloVirtualLiveCharacterSelect(/* … */);
        goto B38;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterPaidVirtualLives(/* … */);
        if (x25 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x26, x8
        if (ArmCondition.HS) goto B44;
        if (x23 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        // cmp x26, x8
        if (ArmCondition.LT) goto B7;
        goto B25;

    B14:
        if (x8 == 0) goto B43;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B17:
        if (w8 == 0) goto B41;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B38;

    B23:
        if (x2 == 0) goto B25;
        ScreenLayerVirtualLiveSelect.ShowVirtualMessageRewatchConfirmDialog(/* … */);
        goto B38;

    B25:
        ScreenLayerVirtualLiveSelect.FadeOutScreen(/* … */);
        if (x0 == 0) goto B43;
        ScreenLayerLive2DCharacter.FadeOutScreen(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B51:
        if (w8 == 0) goto B54;

    B52:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerCommonCharacterSelect.Show(/* … */);

    B38:
        return;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

    B33:
        if (x21 == 0) goto B43;
        ScreenLayerHeader.HideMenuButton(/* … */);
        ScreenLayerHeader.HidePlayerInfo(/* … */);
        if (w8 != 0) goto B52;

    B54:
        UnresolvedCall();
        goto B52;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public UniTaskVoid OnClickPredownload()
    {
        // Async MoveNext: 1288 bytes, 78 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.FilterPublishedLives x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.Download x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.SetupBootData x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask OnDecideVirtualMessageCharacter(MasterGameCharacter gameCharacter, VirtualLiveSelectData.Setting setting)
    {
        // Async MoveNext: 2252 bytes, 122 blocks, 48 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.ExitCharacterSelectScreen x1
        // Async call: Sekai.Service.VirtualLiveMessageShopService.ExecuteAsyncIfNeeded x1
        // Async call: Sekai.VirtualLiveUtility.GoToVirtualLiveScene x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        return;
    }

    private void OnFinishCheerfulCarnivalTutorialStory(MasterEvent eventInSession)
    {
        // Generated implementations: 4, 908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.ShowBackground(/* … */);
        EventUtility.IsParticipatedCheerfulCarnival(/* … */);
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.ShowTutorialSlide);

    B11:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        ScreenLayerVirtualLiveSelect.PlayStateAnimation(/* … */);
        goto B10;

    B9:

    B10:

    B11:
        ScreenLayerVirtualLiveSelect.FilterPublishedLives(/* … */);
        UnresolvedCall();
        CallConstructor<VirtualLive.VirtualLiveAssetLoader>(/* … */);
        UnresolvedCall();
        EventUtility.GetMasterEventInSession(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B23;

    B13:
        MasterDataManager.ExistsMasterEventStoryFromEventId(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B17;
        EventUtility.IsCheerfulCarnival(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.EventUtility.PlayCheerfulCarnivalTutorialStoryIfUnread);

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B22:
        if (x0 != 0) goto B13;

    B23:
        UnresolvedCall();
    }

    private void OnInterruption()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.InterruptionLoading(/* … */);
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.ReloadPublishedLivesAndInitializeAsync);
    }

    private void OnJoinSVLRoom(Nullable<int> virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.VirtualLiveUtility.TransitionLobby);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectSoloVirtualLiveCharacter(MasterGameCharacter gameCharacter, VirtualLiveSelectData.Setting setting, ScreenLayerVirtualLiveSelect.RoomType nextRoomType)
    {
        // Generated implementations: 1, 212 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        VirtualLiveUtility.GetAdmissibleSchedule(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        goto B23;

    B10:
        if (x8 == 0) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B13:
        if (w8 == 0) goto B26;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B23;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B28:
        UnresolvedCall();
    }

    private void OnSelectVirtualMessageCharacter(MasterGameCharacter gameCharacter, VirtualLiveSelectData.Setting setting)
    {
        // Generated implementations: 1, 96 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B11;
        System.String.Format(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B11:
        UnresolvedCall();
    }

    private void OnShowTutorial()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayBeltContentTween(bool inAnim, TweenBase.PlayDirection direction, bool forced = false)
    {
        if (w1 == 0) goto B5;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w20 == 0) goto B9;
        if (x0 != 0) goto B8;
        goto B10;

    B5:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B10;

    B8:
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void PlayExitAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #4
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.PlayStateAnimation);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.ScreenLayer.ExitAnimationDone);
    }

    private void PlayLiveSelectStartAnime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #0x65
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #4
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B11;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B11:
        TailCall(Sekai.ScreenLayerVirtualLiveSelect.PlayStateAnimation);

    B12:
        TailCall(Sekai.ScreenLayer.StartAnimationDone);
    }

    private void PlayStateAnimation(string stateName, Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Animator.HasState(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B22;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Animator.Update(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B22;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);

    B9:
        return;

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    private void PreDownload(bool isCheck = true)
    {
        // Generated implementations: 3, 560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B7;
        if (x23 == 0) goto B8;

    B5:
        if (x21 == 0) goto B11;

    B6:
        VirtualLive.VirtualLiveAssetLoader.Download(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    private UniTaskVoid PreDownloadSpecificVirtualLive(MasterVirtualLive master)
    {
        // Async MoveNext: 1280 bytes, 79 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.PreDownload x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.SetupBootData x1
        // Generated implementations: 2, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void ReloadPublishedLivesAndInitializeAsync()
    {
        ScreenLayerVirtualLiveSelect.FilterPublishedLives(/* … */);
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

    public void SetWaitAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        ScreenLayerVirtualLiveSelect.PlayStateAnimation(/* … */);
        return;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask Setup()
    {
        // Async MoveNext: 1504 bytes, 91 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.VirtualLiveSelectView.Initialize x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowMatchingMenu()
    {
        // Generated implementations: 3, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        ScreenLayerVirtualLiveSelect.ExitCharacterSelectScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        ScreenLayerVirtualLiveSelect.ChangeContent(/* … */);
        if (x0 == 0) goto B20;
        RoomIdJoinContent.Setup(/* … */);
        if (w9 != 0) goto B16;
        goto B9;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        VirtualLiveRoomIdCreateContent.Setup(/* … */);
        if (w9 != 0) goto B16;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        goto B12;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        VirtualLiveUtility.ShowTutorialStoryFromSelect(/* … */);
        if (w9 == 0) goto B9;

    B16:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;

    B12:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void ShowSoloVirtualLiveCharacterSelect(VirtualLiveSelectData.Setting setting, ScreenLayerVirtualLiveSelect.RoomType nextRoomType)
    {
        // Generated implementations: 1, 104 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerVirtualLiveSelect.FadeOutScreen(/* … */);
        if (x0 == 0) goto B16;
        ScreenLayerLive2DCharacter.FadeOutScreen(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x21 == 0) goto B16;
        ScreenLayerHeader.HideMenuButton(/* … */);
        ScreenLayerHeader.HidePlayerInfo(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerCommonCharacterSelect.Show);

    B16:
        UnresolvedCall();
    }

    private void ShowVirtualMessageRewatchConfirmDialog(bool isJoin, MasterVirtualLive virtualLive)
    {
        // Generated implementations: 1, 116 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        ScreenLayerVirtualLiveSelect.GetVirtualMessageCharacter(/* … */);
        // cmp w19, #0
        if (w8 == 0) goto B9;
        WordingManager.Get(/* … */);
        if (x21 != 0) goto B10;
        goto B11;

    B9:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B11;

    B10:
        if (x1 != 0) goto B12;

    B11:

    B12:
        System.String.Format(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B14:
        UnresolvedCall();
    }

    private UniTask WaitInitializeProcess()
    {
        // Async MoveNext: 3216 bytes, 196 blocks, 77 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.EventUtility.GetMasterEventInSession x1
        // Async call: Sekai.EventUtility.IsCheerfulCarnival x1
        // Async call: Sekai.EventUtility.IsPlayableEvent x1
        // Async call: Sekai.EventUtility.SafeDownloadCheerfulCarnivalMinimumRequiredBundles x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.ChangeContent x2
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.CheckRuleSlide x1
        // Async call: Sekai.ScreenLayerVirtualLiveSelect.PlayLiveSelectStartAnime x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.UI.CustomTextMesh.SetWordingText x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.IsNeedDownload x1
        // Async call: Sekai.VirtualLive.VirtualLiveAssetLoader.SetupBootData x1
        // Async call: System.Action..ctor x3
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 4, 3524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}

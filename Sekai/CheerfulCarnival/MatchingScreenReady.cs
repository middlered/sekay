// Sekai.CheerfulCarnival.MatchingScreenReady
namespace Sekai.CheerfulCarnival;

class MatchingScreenReady
{
    public MatchingScreenReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator BlinkVsTeamThumbnailCoroutine()
    {
        // Generated implementations: 6, 572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<BlinkVsTeamThumbnailCoroutine>d__71>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void CloseReadyScreenUI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B6:
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        CheerfulCarnival.MatchingScreenReady.UpdateVisibleButton(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B15;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B10:
        if (x0 == 0) goto B22;
        ScreenLayerLiveBoostPresent.CloseDialog(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();

    B15:
        Multiplay.MultiLiveUtility.RemoveLiveBoostPresent(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ErrorExit()
    {
        return;
    }

    public APIErrorHandleActionAssign ErrorHandledUserBoostGrant(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B11;
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B11:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void ExcuteLiveBonusNoti(string senderUserName, int count)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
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
        if (x0 == 0) goto B17;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        ScreenLayerInsertNoti.UpdateLiveBonusData(/* … */);
        ScreenLayerInsertNoti.ExecuteLiveBonusNotice(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void In()
    {
        // Generated implementations: 4, 576 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B168;
        if (w9 != 0) goto B186;
        UnresolvedCall();

    B186:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x20 == 0) goto B168;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        EventUtility.GetTeamFlagTextureName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B168;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        EventUtility.GetTeamFlagTextureName(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B168;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        EventUtility.GetTeamFlagTextureName(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B168;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B167;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B167;

    B26:
        if (x0 == 0) goto B168;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B167;
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B35;
        // cmp w20, w8
        if (ArmCondition.GE) goto B36;

    B33:
        if (x0 == 0) goto B168;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnDissolution);

    B35:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B33;

    B36:
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.StopRefCoroutine(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B191;
        if (w8 == 0) goto B192;

    B189:
        AssetBundleNames.GetCheerfulCarnivalBGMName(/* … */);
        if (x20 != 0) goto B45;
        goto B168;

    B191:
        UnresolvedCall();
        if (w8 != 0) goto B189;

    B192:
        UnresolvedCall();
        AssetBundleNames.GetCheerfulCarnivalBGMName(/* … */);
        if (x20 == 0) goto B168;

    B45:
        OutGameController.PlayMenuBGM(/* … */);
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B168;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B168;
        UserDataManager.add_OnUpdateUserInformation(/* … */);
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        _ = MultiLive.MultiLiveRoomBase.IsPrivateRoomPublished;
        if ((w0 & (1UL << 0)) != 0) goto B196;
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        // cmp w8, #1
        if (ArmCondition.NE) goto B196;
        goto B69;

    B196:

    B69:
        Multiplay.MultiLiveUtility.ShowLiveBoostPresent(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B168;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        EventUtility.ShowCheerfulCarnivalAnnounce(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B168;
        ScreenLayerCheerfulCarnivalAnnounce.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B78:
        if (x0 == 0) goto B168;
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        CheerfulCarnival.MatchingScreenReady.UpdateVisibleButton(/* … */);
        if (x20 == 0) goto B168;
        // cmp w8, #1
        if (ArmCondition.LT) goto B84;

    B82:
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B82;

    B84:
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w25, #2
        if (ArmCondition.LT) goto B95;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B168;
        CallIndirect(x9);
        if (x0 == 0) goto B168;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);

    B95:
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        MultiLive.MultiLiveRoomBase.GetPartyMembers(/* … */);
        EventUtility.CollectTargetPartyNamesOf(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        CheerfulCarnival.CarnivalRoomBase.GetTeamNameData(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B168;
        CallIndirect(x9);
        if (x0 == 0) goto B168;
        TMPro.TMP_InputField.set_text(/* … */);
        if (x0 == 0) goto B168;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B168;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B168;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B200;
        UnresolvedCall();

    B200:
        if (x0 == 0) goto B168;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B119;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B119:
        if (w8 != 0) goto B203;
        UnresolvedCall();

    B203:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B204;
        UnresolvedCall();

    B204:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();

    B125:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (w8 == 0) goto B155;
        if (x0 == 0) goto B168;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B168;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        CheerfulCarnival.MatchingScreenReady.UpdateReadyButton(/* … */);
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        if (x0 == 0) goto B168;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B168;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B136:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B147;
        if ((w9 & (1UL << 0)) != 0) goto B205;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B141;
        goto B142;

    B205:
        if ((w9 & (1UL << 0)) != 0) goto B142;

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B171;
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B169;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        if (x20 == 0) goto B170;
        // cmp w0, #3
        CheerfulCarnival.MatchingRoomPartyView.SetupReady(/* … */);
        goto B136;

    B147:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B148:
        if (x8 == 0) goto B168;
        if (x20 == 0) goto B168;
        // cmp w8, #1
        if (ArmCondition.LT) goto B160;

    B152:
        if (x0 == 0) goto B168;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B152;
        goto B160;

    B155:
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B168;
        UnityEngine.GameObject.SetActive(/* … */);

    B160:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B168;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B168;
        UserDataManager.GetUserBoostReceived(/* … */);
        if (x0 == 0) goto B168;
        if (x8 == 0) goto B168;
        if (x8 == 0) goto B168;
        CheerfulCarnival.CarnivalRoomBase.SendLiveBonusInfo(/* … */);
        if (x0 == 0) goto B168;
        CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo(/* … */);

    B167:
        return;

    B168:
        UnresolvedCall();

    B169:
        UnresolvedCall();
        goto B173;

    B170:
        UnresolvedCall();
        goto B173;

    B171:
        UnresolvedCall();
        goto B173;

    B172:
        UnresolvedCall();

    B173:
        goto B179;
        goto B179;
        goto B179;
        goto B179;
        goto B179;
        goto B179;

    B179:
        // cmp w1, #1
        if (ArmCondition.NE) goto B182;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B148;
        UnresolvedCall();

    B182:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void InitComponent(MatchingController controller, MatchingRoomPartyView partyView, RectTransform animationRoot, Action onFinished)
    {
        // Generated implementations: 1, 324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MultiLive.MultiLiveRoomBase.MyPlayerIsPurePrivateRoomMember;
        if (w8 == 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetLayerComponent<object>(/* … */);
        TailCall(Unresolved);

    B28:
        UnresolvedCall();
    }

    private IEnumerator MatchingStartAnimation(Action onFinished)
    {
        // Generated implementations: 6, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<MatchingStartAnimation>d__70>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void OnChangeRoomName(PartyNameLotteryResult roomNameData)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B30;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B16:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        if (x0 == 0) goto B30;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        DG.Tweening.ShortcutExtensions.DOPunchScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        TailCall(TMPro.TMP_InputField.set_text);

    B30:
        UnresolvedCall();
    }

    private void OnClickLiveBonusPresentCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingScreenReady.UpdateVisibleButton);

    B4:
        UnresolvedCall();
    }

    private void OnClickReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        // cmp w0, #4
        if (ArmCondition.LT) goto B8;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #3
        if (ArmCondition.GT) goto B11;
        goto B60;

    B8:
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        CheerfulCarnival.CarnivalRoomBase.GetRoomStep(/* … */);
        // cmp w0, #3
        if (ArmCondition.GT) goto B11;

    B60:
        CheerfulCarnival.CarnivalRoomBase.SetPlayerStatus(/* … */);

    B11:
        CheerfulCarnival.MatchingScreenReady.UpdateReadyButton(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B18;
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #3
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.SetupReady);

    B18:
        UnresolvedCall();
    }

    private void OnMoveFailed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.OnDissolution);

    B4:
        UnresolvedCall();
    }

    private void OnPlayerPartyReady(string userId, bool isReady)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.SetupReady);

    B5:
        UnresolvedCall();
    }

    private void OnReadyCountEnd()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B4:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<ToVersusMatchingReady>d__60>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x8 == 0) goto B13;
        _ = ClientConfig.MultiLive.AutoDisconnectTime;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.StartDisconnectCountDownTimer);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B17;

    B13:
        UnresolvedCall();
    }

    private void OnReceiveLiveBonusPresent(string senderUserId, LiveBonusPresentPayload receiveData)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<>c__DisplayClass54_0>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B21;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CP.Realtime.Room.GetPlayer(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B16;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        goto B15;

    B14:

    B15:
        UnresolvedCall();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterBoostPresent(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<PutUserBoostReceiveAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B21;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void OnSelectLiveBonusPresent(MasterBoostPresent boostPresent)
    {
        UnresolvedCall();
        TailCall(Sekai.CheerfulCarnival.MatchingScreenReady.UpdateLiveBonusPresentView);
    }

    private void OnSelectPresentUser(string userId, MasterBoostPresent boostPresent)
    {
        // Generated implementations: 2, 312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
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

    B20:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<>c__DisplayClass51_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        CheerfulCarnival.CarnivalRoomBase.GetLiveBonusInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x9 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w9, w8
        CheerfulCarnival.MatchingRoomPartyView.UpdateLiveBonus(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<PutUserBoostGrantAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B15;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        if (x21 == 0) goto B15;
        APICoreParam.set_ErrorHandlingMessageChange(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnStartVersusMatching()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B14;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CheerfulCarnival.CarnivalRoomBase.GetTeamNameData(/* … */);
        CheerfulCarnival.MatchingScreenReady.UpdatePartyNameRequest(/* … */);

    B11:
        CheerfulCarnival.MatchingScreenReady.CloseReadyScreenUI(/* … */);
        CheerfulCarnival.MatchingScreenReady.PlayMatchingStartAnimation(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();
    }

    private void OnUpdateLiveBonus(string userId, LiveBonusInfo lbInfo)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.UpdateLiveBonus);

    B5:
        UnresolvedCall();
    }

    private void OnUpdateUserInformation(UserInformationModel info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserBoostReceived(/* … */);
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B8;
        TailCall(Sekai.CheerfulCarnival.CarnivalRoomBase.SendLiveBonusInfo);

    B8:
        UnresolvedCall();
    }

    private void OnVersusFixedParty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.HideCountDown(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MultiLive.MultiLiveRoomBase.StopCountDownTimer(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.CloseDialogs(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.ScreenLayerCheerfulCarnivalVersusMatchAnimation.RequestData>(/* … */);
        if (x8 == 0) goto B36;
        if (x22 == 0) goto B36;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        if (x8 == 0) goto B36;
        if (x23 == 0) goto B36;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        if (x8 == 0) goto B36;
        if (x24 == 0) goto B36;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        if (x8 == 0) goto B36;
        if (x25 == 0) goto B36;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        CheerfulCarnival.CarnivalRoomBase.GetMusicId(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        CheerfulCarnival.CarnivalRoomBase.GetPointBonusId(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = CheerfulCarnival.CarnivalRoomBase.IsSameTeamMatch;
        CP.SystemUtility.StopRefCoroutine(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B36;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalVersusMatchAnimation.Setup(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    private void OnVersusScaleUpFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    public void Out()
    {
        // Generated implementations: 1, 40 bytes total.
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

    B2:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B34;
        UserDataManager.remove_OnUpdateUserInformation(/* … */);
        EventUtility.RemoveCheerfulCarnivalAnnounce(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B34;
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        CheerfulCarnival.MatchingScreenReady.UpdateVisibleButton(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B36;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B36:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B34:
        UnresolvedCall();
    }

    private UniTask PlayAnnounceSameTeamMatch(CancellationToken ctx)
    {
        // Async MoveNext: 1172 bytes, 78 blocks, 30 conditional branches.
        // Async call: CP.SystemUtility.StopRefCoroutine x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.CheerfulCarnival.MatchingScreenReady.BlinkVsTeamThumbnailCoroutine x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Async call: UnityEngine.MonoBehaviour.StartCoroutine x1
        // Generated implementations: 2, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayMatchingStartAnimation()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<MatchingStartAnimation>d__70>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
    }

    private IEnumerator SendPresentAfterProcess(string userId, MasterBoostPresent boostPresent)
    {
        // Generated implementations: 6, 356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<SendPresentAfterProcess>d__53>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private IEnumerator ToVersusMatchingReady()
    {
        // Generated implementations: 6, 708 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.MatchingScreenReady.<ToVersusMatchingReady>d__60>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void UpdateLiveBonusPresentView(MatchingScreenReady.LiveBonusPresentViewMode viewMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w19, #1
        if (ArmCondition.GT) goto B21;
        if (w19 == 0) goto B24;
        // cmp w19, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CheerfulCarnival.MatchingRoomPartyView.ShowLiveBonus(/* … */);
        goto B16;

    B21:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #3
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B16;

    B6:
        return;

    B24:
        if (x0 == 0) goto B17;
        CheerfulCarnival.MatchingRoomPartyView.HideLiveBonus(/* … */);
        goto B16;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        CheerfulCarnival.MatchingRoomPartyView.ShowLiveBonusPresent(/* … */);

    B16:
        TailCall(Sekai.CheerfulCarnival.MatchingScreenReady.UpdateVisibleButton);

    B17:
        UnresolvedCall();
    }

    private void UpdatePartyNameRequest(string partyId, PartyNameLotteryResult resultData)
    {
        // Async MoveNext: 516 bytes, 24 blocks, 7 conditional branches.
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CheerfulCarnival.PutUserUpdatePartyNameAPI..ctor x3
        // Generated implementations: 2, 528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdateReadyButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.CarnivalRoomBase.GetPlayerStatus(/* … */);
        if (x0 == 0) goto B7;
        // cmp w20, #4
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        if (x0 == 0) goto B7;
        // cmp w20, #4
        TailCall(Sekai.UI.UIPartsCommonButton.SetImage);

    B7:
        UnresolvedCall();
    }

    private void UpdateVisibleButton(MatchingScreenReady.LiveBonusPresentViewMode viewMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        // cmp w20, #1
        if (ArmCondition.GT) goto B68;
        if (w20 == 0) goto B12;
        // cmp w20, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B78;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B8:
        if (w8 == 0) goto B32;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B42;

    B68:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w20, #3
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B79;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B80;
        goto B52;

    B11:
        return;

    B12:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B82;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B16:
        if (w8 == 0) goto B38;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B42;

    B19:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B83;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;
        goto B52;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B30:
        if (x0 == 0) goto B61;
        ScreenLayerLiveBoostPresent.UpdateVisibleButton(/* … */);
        if (w8 != 0) goto B9;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B33:
        if (x0 == 0) goto B61;
        goto B41;

    B79:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B80:
        if (x0 == 0) goto B61;
        goto B51;

    B82:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B36:
        if (x0 == 0) goto B61;
        ScreenLayerLiveBoostPresent.UpdateVisibleButton(/* … */);
        if (w8 != 0) goto B17;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B39:
        if (x0 == 0) goto B61;

    B41:
        ScreenLayerStamp.set_VisibleOpenButton(/* … */);

    B42:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B49:
        if (x0 == 0) goto B61;

    B51:
        ScreenLayerLiveBoostPresent.UpdateVisibleButton(/* … */);

    B52:
        if (w8 == 0) goto B55;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B56;
        goto B58;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;

    B56:
        if (x0 == 0) goto B61;
        ScreenLayerStamp.set_VisibleOpenButton(/* … */);

    B58:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        TailCall(UnityEngine.GameObject.SetActive);

    B61:
        UnresolvedCall();
    }

    private void VersusMatchTimeout()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B15;
        UnresolvedCall();

    B8:
        Multiplay.MultiLiveUtility.UpdateMultiLivePlayStatus(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = CheerfulCarnival.CarnivalRoomBase.IsDissolutionToRestart;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B15;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.RestartToMatchingYesNo);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.DisconnectToRoomSelect);

    B15:
        UnresolvedCall();
    }

}

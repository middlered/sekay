// Sekai.MusicShopDetailDialog
namespace Sekai;

class MusicShopDetailDialog
{
    public MusicShopDetailDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.Close(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.UnloadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PopBGM(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B9;
        OutGameController.SetupBeatSync(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B9:
        UnresolvedCall();
    }

    private void LoadItems()
    {
        // Generated implementations: 3, 184 bytes total.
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

    B2:
        if (x0 == 0) goto B108;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (w8 == 0) goto B129;
        if (x1 == 0) goto B130;

    B128:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B132;
        goto B108;

    B129:
        UnresolvedCall();
        if (x1 != 0) goto B128;

    B130:
        if (w9 != 0) goto B131;
        UnresolvedCall();

    B131:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B108;

    B132:
        if (x9 == 0) goto B133;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B133:
        UnresolvedCall();
        goto B134;

    B16:

    B134:
        CallIndirect(x9);

    B18:
        if (x20 == 0) goto B100;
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
        if ((w0 & (1UL << 0)) == 0) goto B146;
        if (x20 == 0) goto B102;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B104;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x20 == 0) goto B101;
        _ = MasterMusicDifficultyModel.PlayLevel;
        if (x0 == 0) goto B106;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x0 == 0) goto B103;
        if (x9 == 0) goto B136;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B136:
        UnresolvedCall();
        goto B144;

    B42:

    B144:
        CallIndirect(x9);
        if (x21 == 0) goto B105;
        UIPartsMusicLevelUnit.Setup(/* … */);
        goto B18;

    B146:
        if (x21 == 0) goto B53;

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

    B53:
        if (x20 != 0) goto B109;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B56;
        if (w22 != 0) goto B95;

    B56:
        if (x8 == 0) goto B108;
        if (x8 == 0) goto B108;
        if (w8 == 0) goto B61;
        if (x21 != 0) goto B65;
        goto B62;

    B61:
        UnresolvedCall();
        if (x21 != 0) goto B65;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B108;
        if (w8 == 0) goto B69;
        if (x21 != 0) goto B73;
        goto B70;

    B69:
        UnresolvedCall();
        if (x21 != 0) goto B73;

    B70:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B148;
        PaletteUtility.GetColorCode(/* … */);
        if (x23 == 0) goto B80;

    B77:
        if (x8 == 0) goto B108;
        // cmp w22, w23
        if (ArmCondition.LT) goto B88;
        goto B89;

    B148:
        PaletteUtility.GetColorCode(/* … */);
        if (x23 != 0) goto B77;

    B80:
        if (x8 == 0) goto B96;
        if ((w8 & (1UL << 0)) == 0) goto B97;

    B82:
        if (w8 == 0) goto B98;

    B83:
        if ((w8 & (1UL << 0)) != 0) goto B85;

    B84:
        UnresolvedCall();

    B85:
        if (w8 != 0) goto B139;
        UnresolvedCall();

    B139:
        CP.LogUtility.LogError(/* … */);

    B88:
        PaletteUtility.GetColorCode(/* … */);

    B89:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B108;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B108;
        CallIndirect(x9);
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        WordingManager.Get(/* … */);
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B108;
        CallIndirect(x9);

    B95:
        return;

    B96:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B97:
        UnresolvedCall();
        if (w8 != 0) goto B83;

    B98:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B84;
        goto B85;

    B100:
        UnresolvedCall();
        goto B107;

    B101:
        UnresolvedCall();
        goto B107;

    B102:
        UnresolvedCall();
        goto B107;

    B103:
        UnresolvedCall();
        goto B107;

    B104:
        UnresolvedCall();
        goto B107;

    B105:
        UnresolvedCall();
        goto B107;

    B106:
        UnresolvedCall();

    B107:

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;

    B150:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B46;
        goto B53;

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickAdReward()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        TailCall(Sekai.AdRewardManager.DisplayAd);

    B6:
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

    B2:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserShopRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedLoadBGM(bool isSuccess)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PushBGM);

    B4:
        UnresolvedCall();
    }

    private void OnFinishedPostUserShopAPI(APICore<UserShopRequest, UserShopResponse> apiCore)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void OnHardwareBackKeyProcess()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Common2ButtonDialog.OnHardwareBackKeyProcess);

    B2:
        return;
    }

    private void OnTabSelectIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MusicShopCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B64;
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

    B64:
        UnresolvedCall();
        if (x20 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B63;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        AdRewardManager.GetDailyCount(/* … */);
        if (w0 == 0) goto B9;
        if (w9 == 0) goto B67;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B68;
        goto B19;

    B9:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        goto B24;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B68:
        // cmn w21, #1
        if (ArmCondition.EQ) goto B61;
        if (x0 == 0) goto B63;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B63;
        UIPartsBalloon.set_MessageText(/* … */);

    B19:
        if (x8 == 0) goto B63;

    B70:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B63;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;

    B24:
        UnityEngine.GameObject.SetActive(/* … */);
        MusicShopDetailDialog.UpdateItemInfo(/* … */);
        MusicShopDetailDialog.LoadItems(/* … */);
        if (x0 == 0) goto B63;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B63;
        _ = MasterMusicModel.Id;
        if (x21 == 0) goto B63;
        UI.Dialog.MusicDetail.MusicInformationPage.Initialize(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B63;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B63;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        MusicShopDetailDialog.OnTabSelectIndexChanged(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B63;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B63;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        AssetBundleNames.GetMusicShortName(/* … */);
        UnresolvedCall();
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B63;
        SoundManager.LoadSoundBundleAsync(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B77;
        goto B53;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B77:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B45:
        if (w8 == 0) goto B81;

    B79:
        if (x22 != 0) goto B52;
        goto B63;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B79;

    B81:
        UnresolvedCall();
        if (x22 == 0) goto B63;

    B52:
        UI.UITextureLoader.Load(/* … */);

    B53:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B63;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B63;
        goto B60;

    B58:
        if (x0 == 0) goto B63;

    B60:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B61:
        if (x0 == 0) goto B63;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 != 0) goto B70;

    B63:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeasons(/* … */);
        if (x0 != 0) goto B6;
        goto B63;

    B4:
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

    B5:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeasons(/* … */);
        if (x0 == 0) goto B63;

    B6:
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B63;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B88;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B90;
        if (ArmCondition.NE) goto B11;

    B88:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B54;

    B90:
        CallIndirect(x9);
        if (x0 == 0) goto B54;

    B16:
        goto B18;

    B17:
        if (x21 == 0) goto B54;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B57;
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
        if (x21 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B17;
        _ = MasterMusicVocalModel.IsStreamingLiveVersion;
        if (w0 != 0) goto B17;
        if (x0 == 0) goto B58;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #1
        if (ArmCondition.LT) goto B40;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B40:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B60;
        MusicShopDetailVersionInfoCell.SetUp(/* … */);
        goto B17;

    B44:
        if (x20 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B64;

    B53:
        return;

    B54:
        UnresolvedCall();
        goto B62;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}

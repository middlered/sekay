// Sekai.AnotherVocalPurchaseConfirmDialog
namespace Sekai;

class AnotherVocalPurchaseConfirmDialog
{
    public AnotherVocalPurchaseConfirmDialog()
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
        if (x0 == 0) goto B8;
        SoundManager.UnloadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PopBGM(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.OutGameController.SetupBeatSync);

    B8:
        UnresolvedCall();
    }

    private void OnChangeTab(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;

    B4:
        if (x8 == 0) goto B9;
        // cmp w22, w9
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B9;
        // cmp w20, w22
        UnityEngine.GameObject.SetActive(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, w0
        if (ArmCondition.LT) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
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
        if (x21 == 0) goto B6;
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
        if (x1 == 0) goto B4;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(AnotherVocalShopCellViewData viewData, bool isLongTap = false)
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

    B2:
        UnresolvedCall();
        if (x27 == 0) goto B48;
        UnresolvedCall();
        AnotherVocalPurchaseConfirmDialog.UpdateItemInfo(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMusicShortName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B48;
        SoundManager.LoadSoundBundleAsync(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B19;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B12:
        if (x9 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = MasterMusicVocalModel.Id;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (x0 == 0) goto B48;
        UI.UITextureLoader.Load(/* … */);

    B19:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x28 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B27;

    B25:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B26:
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;

    B27:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B48;
        UserResourcePriceCell.Setup(/* … */);
        if (w8 != 0) goto B26;
        if (x0 != 0) goto B25;
        goto B48;

    B35:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B48;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        AnotherVocalPurchaseConfirmDialog.OnChangeTab(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B48;
        _ = MasterMusicModel.Composer;
        if (x21 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B48;
        _ = MasterMusicModel.Lyricist;
        if (x21 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B48;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B48;
        _ = MasterMusicModel.Arranger;
        if (x19 == 0) goto B48;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B48:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B10;
        _ = MasterMusicModel.AssetBundleName;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B29;
        _ = MasterMusicModel.Title;
        goto B11;

    B10:

    B11:
        if (x20 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(UnityEngine.Debug.Log);

    B17:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = MasterMusicAllModel.ArtistName;
        if (x0 != 0) goto B21;

    B20:

    B21:
        if (x20 == 0) goto B29;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B27;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        MusicUtility.GetVocalOrHyphenText(/* … */);

    B27:
        if (x0 == 0) goto B29;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B29:
        UnresolvedCall();
    }

}

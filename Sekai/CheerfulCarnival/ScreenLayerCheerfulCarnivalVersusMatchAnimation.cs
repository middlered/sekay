// Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalVersusMatchAnimation
namespace Sekai.CheerfulCarnival;

class ScreenLayerCheerfulCarnivalVersusMatchAnimation
{
    public ScreenLayerCheerfulCarnivalVersusMatchAnimation()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private Sprite LoadCardImage(PlayerInfo player)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        if (x22 == 0) goto B14;
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnAnimationFinished()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        AssetManager.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B86;

    B8:
        if (x0 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.GE) goto B18;
        if (x8 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.HS) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalVersusMatchAnimation.LoadCardImage(/* … */);
        if (x21 == 0) goto B86;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B86;
        UI.CustomImage.SnapSize(/* … */);
        if (x8 != 0) goto B8;
        goto B86;

    B18:
        if (x8 == 0) goto B86;

    B19:
        // cmp w9, w10
        if (ArmCondition.GE) goto B24;
        // cmp w9, w10
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B86;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 != 0) goto B19;
        goto B86;

    B24:
        if (x8 == 0) goto B86;

    B26:
        if (x0 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.GE) goto B36;
        if (x8 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.HS) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CheerfulCarnival.ScreenLayerCheerfulCarnivalVersusMatchAnimation.LoadCardImage(/* … */);
        if (x21 == 0) goto B86;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B86;
        // cmp w20, w9
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B86;
        UI.CustomImage.SnapSize(/* … */);
        if (x8 != 0) goto B26;
        goto B86;

    B36:
        if (x8 == 0) goto B86;

    B37:
        // cmp w9, w10
        if (ArmCondition.GE) goto B42;
        // cmp w9, w10
        if (ArmCondition.HS) goto B87;
        if (x0 == 0) goto B86;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 != 0) goto B37;
        goto B86;

    B42:
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        CallIndirect(x9);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        CallIndirect(x9);
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        AssetBundleNames.GetCheerfulEventTeamImageBundleName(/* … */);
        if (x20 == 0) goto B86;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B86;
        if (x9 == 0) goto B86;
        EventUtility.GetTeamFlagTextureName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B86;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B86;
        if (x9 == 0) goto B86;
        EventUtility.GetTeamFlagTextureName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B86;
        UnityEngine.UI.RawImage.set_texture(/* … */);

    B61:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B73;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B86;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B73;

    B71:
        if (x0 == 0) goto B86;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B71;

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B86;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterCheerfulCarnivalLiveTeamPointBonus(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

    private void OnPlayIntroVersusMemberSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void OnPlayMusicDecisionSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void OnRequireBGM()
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

    B2:
        if (x0 == 0) goto B24;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.Title;
        if (x20 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B37;
        if (x0 == 0) goto B46;
        _ = MasterMusicAllModel.MusicVocals;
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B37;

    B14:
        MusicSettingDataList.LoadFromStorage(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x21 == 0) goto B46;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x21 == 0) goto B46;
        if (x0 == 0) goto B46;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B46;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x20 == 0) goto B46;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B24:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 == 0) goto B34;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(CP.LogUtility.LogError);

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B36:
        CallIndirect(x8);
        if (w0 != 0) goto B14;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B46;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B46;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B46;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B42:
        if (w8 == 0) goto B47;
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnRequireSpecialMatch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        // cmp w8, #0x64
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #0x32
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B20;
        goto B23;

    B14:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B18:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;

    B20:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void Setup(ScreenLayerCheerfulCarnivalVersusMatchAnimation.RequestData requestData, Action onFinished)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Action get_OnFinished()
    {
        return Result();
    }

    public void set_OnFinished(Action value)
    {
        TailCall(Unresolved);
    }

}

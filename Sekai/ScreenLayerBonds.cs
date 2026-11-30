// Sekai.ScreenLayerBonds
namespace Sekai;

class ScreenLayerBonds
{
    public ScreenLayerBonds()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B12;

    B10:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;
        goto B8;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ScreenLayerBonds.<SetupLive2DAsync>d__25>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickReward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CommonPhaseRewardDetailDialog.Setup);

    B8:
        UnresolvedCall();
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
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHeader.ShowMenuButton);

    B8:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B8:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 728 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCharacterNameAlphabetAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        AssetManager.LoadAssetBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterNameAlphabetAssetBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        AssetManager.LoadAssetBundleAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        UIPartsCharacterRankBadge.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        UIPartsCharacterRankBadge.Setup(/* … */);
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B24;
        BondsUtility.GetUserBond(/* … */);
        if (x22 == 0) goto B16;
        if (x0 != 0) goto B17;
        goto B24;

    B16:
        if (x0 == 0) goto B24;

    B17:
        BondsExpGauge.Setup(/* … */);
        ScreenLayerBonds.SetBackUnitGround(/* … */);
        ScreenLayerBonds.SetBackUnitGround(/* … */);
        ScreenLayerBonds.SetUnitLogo(/* … */);
        ScreenLayerBonds.SetUnitLogo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x24 == 0) goto B24;
        System.String.Concat(/* … */);
        if (x25 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (x23 == 0) goto B24;
        System.String.Concat(/* … */);
        if (x24 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.ScreenLayerBonds.SetRankLimitText);

    B24:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        return;
    }

    private void SetBackUnitGround(CustomRawImage image, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        System.Enum.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B7;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetRankLimitText(UserCharacter main, UserCharacter partner, UserBonds userBonds)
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
        if (x22 == 0) goto B5;
        BondsUtility.GetBondsRankMax(/* … */);
        if (x0 != 0) goto B6;
        goto B59;

    B5:
        BondsUtility.GetBondsRankMax(/* … */);
        if (x0 == 0) goto B59;

    B6:
        // cmp w20, w8
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B52;
        goto B59;

    B13:
        if (x23 == 0) goto B59;
        if (x22 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B18;
        goto B20;

    B17:
        // cmp w8, w9
        if (ArmCondition.NE) goto B20;

    B18:
        BondsUtility.GetBondsRankMax(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;

    B20:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 != 0) goto B30;
        goto B59;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        goto B28;

    B27:
        System.String.Concat(/* … */);

    B28:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B59;

    B30:
        if (x22 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B34;
        goto B36;

    B33:
        // cmp w8, w9
        if (ArmCondition.NE) goto B36;

    B34:
        BondsUtility.GetBondsRankMax(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;

    B36:
        if (x0 == 0) goto B59;
        goto B49;

    B38:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B42;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        goto B47;

    B46:
        System.String.Concat(/* … */);

    B47:
        if (x0 == 0) goto B59;

    B49:
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B53;
        WebSocketSharp.Ext.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B51:
        if (x0 == 0) goto B59;

    B52:
        TailCall(UnityEngine.GameObject.SetActive);

    B53:
        UnresolvedCall();
        WebSocketSharp.Ext.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B54:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B59;
        TailJumpIndirect(x3);

    B59:
        UnresolvedCall();
    }

    private void SetUnitLogo(UnitLogoLoader logo, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B6;
        if (x19 == 0) goto B6;
        TailCall(Sekai.UnitLogoLoader.Load);

    B6:
        UnresolvedCall();
    }

    private IEnumerator SetupLive2DAsync(int mainId, int partnerId)
    {
        // Generated implementations: 8, 1400 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerBonds.<SetupLive2DAsync>d__25>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}

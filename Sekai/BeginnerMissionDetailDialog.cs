// Sekai.BeginnerMissionDetailDialog
namespace Sekai;

class BeginnerMissionDetailDialog
{
    public BeginnerMissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    private void SetTransitionType(MenuScreenType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SetTransitionV1(BeginnerMissionV1Type type)
    {
        // Generated implementations: 13, 1756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B133;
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

    B133:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, #4
        if (ArmCondition.LE) goto B105;
        // cmp w22, #7
        if (ArmCondition.GT) goto B109;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B50;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B29;
        // cmp w22, #7
        if (ArmCondition.NE) goto B81;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B126;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x23 != 0) goto B104;
        if (w9 != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B104:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B73;

    B69:
        UnresolvedCall();
        goto B72;

    B105:
        // cmp w22, #1
        if (ArmCondition.LE) goto B112;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B46;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B25;
        // cmp w22, #4
        if (ArmCondition.NE) goto B81;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B109:
        // cmp w22, #8
        if (ArmCondition.EQ) goto B63;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B33;
        // cmp w22, #0xb
        if (ArmCondition.NE) goto B81;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B112:
        if (w22 == 0) goto B21;
        // cmp w22, #1
        if (ArmCondition.NE) goto B81;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B117;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x23 != 0) goto B114;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B114:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B118;

    B71:
        UnresolvedCall();

    B72:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B81;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B50:
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B67;

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();

    B67:
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B117:
        UnresolvedCall();
        if (x8 != 0) goto B71;

    B118:
        if (x8 == 0) goto B82;
        if ((w8 & (1UL << 0)) == 0) goto B83;

    B120:
        if (w8 == 0) goto B84;

    B121:
        if ((w8 & (1UL << 0)) != 0) goto B123;

    B122:
        UnresolvedCall();

    B123:
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        goto B128;

    B126:
        UnresolvedCall();
        if (x8 != 0) goto B69;

    B73:
        if (x8 == 0) goto B129;
        if ((w8 & (1UL << 0)) == 0) goto B130;

    B75:
        if (w8 == 0) goto B131;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B127;
        UnresolvedCall();

    B127:

    B128:
        CP.LogUtility.LogError(/* … */);

    B81:
        return;

    B82:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B120;

    B83:
        UnresolvedCall();
        if (w8 != 0) goto B121;

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B122;
        goto B123;

    B129:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B130:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B131:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B86:
        UnresolvedCall();
    }

    public void SetTransitionV2(BeginnerMissionV2Type type)
    {
        // Generated implementations: 17, 2540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B131;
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

    B131:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, #0x10
        if (ArmCondition.HI) goto B100;
        TailJumpIndirect(x10);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x21 == 0) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B111;
        UnresolvedCall();

    B111:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B105;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B87;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        if (x1 != 0) goto B119;
        if (w10 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B119:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B88;
        goto B92;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B105;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B89;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        if (x23 != 0) goto B129;
        if (w9 != 0) goto B128;
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B129:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B90;
        goto B92;
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B86;
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B105;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();

    B86:
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B87:
        UnresolvedCall();
        if (x8 == 0) goto B92;

    B88:
        UnresolvedCall();
        goto B91;

    B89:
        UnresolvedCall();
        if (x8 == 0) goto B92;

    B90:
        UnresolvedCall();

    B91:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B100;

    B92:
        if (x8 == 0) goto B101;
        if ((w8 & (1UL << 0)) == 0) goto B102;

    B94:
        if (w8 == 0) goto B103;

    B95:
        if ((w8 & (1UL << 0)) != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        CP.LogUtility.LogError(/* … */);

    B100:
        return;

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B94;

    B102:
        UnresolvedCall();
        if (w8 != 0) goto B95;

    B103:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B96;
        goto B97;

    B105:
        UnresolvedCall();
    }

    public void Setup(BeginnerMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if (x27 == 0) goto B33;
        if (x0 == 0) goto B33;
        // cmp w8, w23
        // cmp w8, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        if (x24 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        goto B39;

    B37:

    B38:

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B44;

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B10;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        if (x26 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;

    B19:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x23 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp x27, x8
        if (ArmCondition.LT) goto B19;
        goto B37;

    B23:
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        goto B10;

    B44:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B29;
        if (w8 != 0) goto B30;
        BeginnerMissionDetailDialog.SetTransitionV1(/* … */);
        goto B30;

    B29:
        BeginnerMissionDetailDialog.SetTransitionV2(/* … */);

    B30:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    public Action<MenuScreenType> get_OnPreTransitionMethod()
    {
        return Result();
    }

    public BeginnerMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

    private void set_viewData(BeginnerMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}

// Sekai.NormalMissionDetailDialog
namespace Sekai;

class NormalMissionDetailDialog
{
    public NormalMissionDetailDialog()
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

    public void SetTransition()
    {
        // Generated implementations: 19, 3020 bytes total.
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
        if (x20 == 0) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B154;
        if (x8 == 0) goto B154;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B11;
        // cmp w0, w8
        if (ArmCondition.HI) goto B23;
        // cmp w0, w8
        if (ArmCondition.HI) goto B37;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B81;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        goto B98;

    B11:
        // cmp w0, w8
        if (ArmCondition.HI) goto B31;
        // cmp w0, w8
        if (ArmCondition.HI) goto B41;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B86;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x21 == 0) goto B154;
        UnresolvedCall();
        UnresolvedCall();
        goto B141;

    B23:
        // cmp w0, w8
        if (ArmCondition.HI) goto B57;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B89;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B31:
        // cmp w0, w8
        if (ArmCondition.HI) goto B73;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B92;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (x0 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B37:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B97;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B99;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        goto B98;

    B41:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B130;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B112;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B156;
        UnresolvedCall();

    B156:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B154;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B143;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x23 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B144;

    B57:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B136;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B120;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B154;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B146;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x23 != 0) goto B72;
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B147;

    B73:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B159;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B125;
        // cmp w0, w8
        if (ArmCondition.NE) goto B153;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B117;

    B81:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B86:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (x0 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B89:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (x0 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B92:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B99:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B112:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();

    B117:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        FacilityUtility.CheckReleased(/* … */);
        if (w0 == 0) goto B119;

    B118:

    B119:
        goto B142;

    B120:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B125:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        goto B141;

    B97:

    B98:
        TailCall(System.String.op_Equality);

    B130:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B154;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B136:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B139;
        UnresolvedCall();

    B139:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();

    B141:
        CallConstructor<System.Action>(/* … */);

    B142:
        TailCall(Unresolved);

    B159:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B153;
        if (w8 != 0) goto B162;
        UnresolvedCall();

    B162:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B154;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        FacilityUtility.CheckReleased(/* … */);
        if (w0 != 0) goto B118;
        goto B119;

    B143:

    B144:
        UnresolvedCall();
        if (x8 == 0) goto B150;
        UnresolvedCall();
        goto B149;

    B146:

    B147:
        UnresolvedCall();
        if (x8 == 0) goto B150;
        UnresolvedCall();

    B149:
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B153;

    B150:
        UnresolvedCall();
        if (w8 != 0) goto B152;
        UnresolvedCall();

    B152:
        CP.LogUtility.LogError(/* … */);

    B153:
        return;

    B154:
        UnresolvedCall();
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

    private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId)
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

    public void Setup(NormalMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B5;

    B5:
        if (x9 == 0) goto B33;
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
        if (x8 == 0) goto B33;
        if (x23 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B37;

    B35:

    B36:

    B14:
        // cmp w24, w8
        if (ArmCondition.GE) goto B30;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B33;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B14;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B27;
        if (x25 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B23:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x22 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B23;
        goto B35;

    B27:
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        goto B14;

    B30:
        NormalMissionDetailDialog.SetTransition(/* … */);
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

    public NormalMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

    private void set_viewData(NormalMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}

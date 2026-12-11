// Sekai.FacilityReleaseDialog
namespace Sekai;

class FacilityReleaseDialog
{
    public FacilityReleaseDialog()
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

    public void SetTransition(FacilityReleaseDialog.FacilityType type)
    {
        // Generated implementations: 4, 620 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w23, #2
        if (ArmCondition.EQ) goto B37;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B8;
        if (w23 != 0) goto B31;
        if (x0 == 0) goto B36;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        goto B21;

    B8:
        if (x0 == 0) goto B36;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();

    B21:
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B37:
        if (x0 == 0) goto B36;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x1 != 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B31;

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B18;

    B23:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B25:
        if (w8 == 0) goto B34;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B36:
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

    private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B10;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        ScreenLayerHome.ChangeAreaAndFocusShop(/* … */);
        goto B28;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B28:
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(FacilityReleaseDialog.FacilityType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B27;
        if (w20 != 0) goto B9;
        goto B14;

    B27:
        goto B14;

    B6:
        if (w8 == 0) goto B11;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B12;
        goto B28;

    B9:
        goto B14;

    B11:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B28;

    B12:
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B28:

    B14:
        if (x0 == 0) goto B26;
        UI.CustomTextMesh.SetWordingText(/* … */);
        FacilityReleaseDialog.SetTransition(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        UnresolvedCall();
    }

    public Action<MenuScreenType> get_OnPreTransitionMethod()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

}

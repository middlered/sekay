// Sekai.UIPartsTabListUnitLogoCell
namespace Sekai;

class UIPartsTabListUnitLogoCell
{
    public UIPartsTabListUnitLogoCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public override void ChangeNotSelectedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void ChangeSelectDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B18;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B13:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B18:
        return;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B21:
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

    public void ChangeTouchEnable(bool isEnable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B2:
        UnresolvedCall();
    }

    public override void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B14;
        TailCall(Sekai.ReleaseConditionsDialog.Setup);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    public void SetLock(int releaseConditionId)
    {
        ReleaseConditionUtility.IsClear(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsTabListCellBase.Setup(/* … */);
        if (x20 == 0) goto B30;
        // cmp w10, w9
        if (ArmCondition.LO) goto B31;
        // cmp x8, x1
        if (ArmCondition.NE) goto B31;
        if (w1 == 0) goto B12;
        if (x0 == 0) goto B30;
        UnitLogoLoader.Load(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        goto B21;

    B12:
        if (x1 == 0) goto B30;
        // cmp w8, #7
        if (ArmCondition.LT) goto B15;
        System.String.Insert(/* … */);

    B15:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;

    B21:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B25:
        return;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B28:
        if (x0 == 0) goto B30;
        // cmp w21, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

}

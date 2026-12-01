// Sekai.CostumeSelectCell
namespace Sekai;

class CostumeSelectCell
{
    public CostumeSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = MasterCostume3DDataModel.IsUnset;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        if (x2 == 0) goto B24;
        if (x20 == 0) goto B24;
        TailCall(Sekai.CostumeSelectReleaseConditionsSubWindowDialog.Setup);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        TailCall(Sekai.LiveCostumeInfoDialog.Setup);

    B24:
        UnresolvedCall();
    }

    private void SetActiveInfoView()
    {
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsIconInfoView.Show);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsIconInfoView.Hide);

    B6:
        UnresolvedCall();
    }

    private void SetActiveView()
    {
        if (x8 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B27;
        UI.UIPartsIconInfoView.Show(/* … */);
        goto B31;

    B5:
        if (x0 == 0) goto B27;
        UI.UIPartsIconInfoView.Hide(/* … */);

    B31:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.NE) goto B34;
        goto B35;

    B34:

    B35:
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        goto B40;

    B39:

    B40:
        if (x0 == 0) goto B27;
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        CostumeSelectCellIcon.SetUp(/* … */);
        TailCall(Sekai.CostumeSelectCell.SetupFade);

    B27:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;

    B9:
        if (x21 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B19;

    B17:
        if (x21 == 0) goto B13;

    B19:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void SetThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x9 == 0) goto B7;
        UserResourceFactory.CreateThumbnail(/* … */);
        if (x0 == 0) goto B7;
        UIPartsThumbnail.Stretch(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(CostumeSelectCell.ViewData data, TweenRotation newIconMaster, UnitType selectUnitType)
    {
        UnresolvedCall();
        CostumeSelectCell.SetThumbnail(/* … */);
        CostumeSelectCell.SetActiveView(/* … */);
        TailCall(Sekai.CostumeSelectCell.SetCallback);
    }

    private void SetupFade()
    {
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x9 == 0) goto B10;
        if (w8 == 0) goto B8;
        if (w9 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsSwitchFadeController.Reset);

    B8:
        if (x0 == 0) goto B10;
        // cmp w8, #0
        TailCall(Sekai.UIPartsSwitchFadeController.SetupFade);

    B10:
        UnresolvedCall();
    }

    public CostumeSelectCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<CostumeSelectCell.ViewData> get_OnClick()
    {
        return Result();
    }

    private bool get__isActiveFade()
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B7;
        // cmp w8, #0

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_OnClick(Action<CostumeSelectCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}

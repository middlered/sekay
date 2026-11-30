// Sekai.UIPartsRewardSelectDialogCell
namespace Sekai;

class UIPartsRewardSelectDialogCell
{
    public UIPartsRewardSelectDialogCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickItem()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void SetActiveDouble(bool isDouble)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox box, Action onClick, bool isSelectMode, bool isDouble = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B27;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B5;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B28;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UIPartsRewardSelectDialogCell.SetupButton(/* … */);
        if (w21 == 0) goto B23;
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B28;
        if (x8 == 0) goto B27;
        // cmp w8, #0x1a
        goto B24;

    B23:

    B24:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public void Setup(ResourceBoxDetail detail, Action onClick, bool isSelectMode, bool isDouble = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UIPartsRewardSelectDialogCell.SetupButton(/* … */);
        if (w20 == 0) goto B6;
        if (x22 == 0) goto B9;
        _ = UserResource.ResourceType;
        // cmp w0, #0x1a

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private void SetupButton(bool isActiveBg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B5;
        // cmp w19, #0
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}

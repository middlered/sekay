// Sekai.Menu.InventoryCell
namespace Sekai.Menu;

class InventoryCell
{
    public InventoryCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Initialize()
    {
        return;
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Setup(InventoryItemDataBase.Setting data, Action<InventoryItemDataBase.Setting> onClickAction, int lengthBorder = 20)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x20 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B17;
        UIPartsIcon.Setup(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, w21
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B21:
        if (x0 == 0) goto B17;
        UI.CustomImage.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}

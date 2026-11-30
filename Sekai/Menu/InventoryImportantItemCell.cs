// Sekai.Menu.InventoryImportantItemCell
namespace Sekai.Menu;

class InventoryImportantItemCell
{
    public InventoryImportantItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(InventoryItemDataBase.Setting data, Action<InventoryItemDataBase.Setting> onClickAction)
    {
        Menu.InventoryCell.Setup(/* … */);
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        // cmp w8, #0x1e
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

}

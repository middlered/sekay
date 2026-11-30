// Sekai.CostumeShopFilterDialog
namespace Sekai;

class CostumeShopFilterDialog
{
    public CostumeShopFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Initialize(int currentIndex, Action<int> onClickOK)
    {
        if (x0 == 0) goto B2;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B3;
        if (x0 == 0) goto B4;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        CallIndirect(x8);

    B3:
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

}

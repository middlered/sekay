// Sekai.Mysekai.MysekaiConvertRandomBlueprintSelectCell
namespace Sekai.Mysekai;

class MysekaiConvertRandomBlueprintSelectCell
{
    public MysekaiConvertRandomBlueprintSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertRandomBlueprintSelectCellData cellData)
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
        if (x20 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B9;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupSelected()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

}

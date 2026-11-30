// Sekai.Mysekai.MysekaiConvertRandomRecordSelectCell
namespace Sekai.Mysekai;

class MysekaiConvertRandomRecordSelectCell
{
    public MysekaiConvertRandomRecordSelectCell()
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

    public void Setup(MysekaiConvertRandomRecordSelectCellData cellData)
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
        if (x20 == 0) goto B18;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B18;
        UI.UITextureLoader.Load(/* … */);
        // cmp w1, #7
        if (ArmCondition.EQ) goto B6;
        if (w1 != 0) goto B11;

    B6:
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.Show(/* … */);
        if (x0 == 0) goto B18;
        UnitLogoLoader.Hide(/* … */);
        if (x0 != 0) goto B15;
        goto B18;

    B11:
        if (x0 == 0) goto B18;
        UnitLogoLoader.Load(/* … */);
        if (x0 == 0) goto B18;
        UnitLogoLoader.Show(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.Hide(/* … */);
        if (x0 == 0) goto B18;

    B15:
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B18:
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

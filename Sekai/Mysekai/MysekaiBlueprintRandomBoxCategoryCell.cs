// Sekai.Mysekai.MysekaiBlueprintRandomBoxCategoryCell
namespace Sekai.Mysekai;

class MysekaiBlueprintRandomBoxCategoryCell
{
    public MysekaiBlueprintRandomBoxCategoryCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void Setup(string iconAssetBundleFileName, MysekaiBlueprintRandomBoxCategoryCell.SizeType sizeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if (x0 == 0) goto B15;

    B6:
        UI.UITextureLoader.Load(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B11;
        if (w20 != 0) goto B14;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B11:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

}

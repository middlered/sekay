// Sekai.Mysekai.UIPartsMysekaiConvertItem
namespace Sekai.Mysekai;

class UIPartsMysekaiConvertItem
{
    public UIPartsMysekaiConvertItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B3:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void Setup(IMysekaiConvertItemModel convertItemModel)
    {
        if (x1 == 0) goto B3;
        Mysekai.UIPartsMysekaiConvertItem.SetupImage(/* … */);
        Mysekai.UIPartsMysekaiConvertItem.SetupThumbnail(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsThumbnail.Hide);

    B4:
        UnresolvedCall();
    }

    private void SetupImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B8:
        UnresolvedCall();
    }

    private void SetupThumbnail(IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B28;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B29;
        // cmp x8, x9
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B26;
        goto B15;

    B28:
        _ = Mysekai.MysekaiConvertItemModelBase.HasMultipleObtainResources;
        if (w0 == 0) goto B30;
        if (x21 == 0) goto B26;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B24;

    B29:
        _ = Mysekai.MysekaiConvertBlueprintItemModel.IsRandomBox;
        if (w0 == 0) goto B30;
        if (x21 == 0) goto B26;

    B15:
        UIPartsItemThumbnail.Setup(/* … */);
        goto B24;

    B30:
        _ = Mysekai.MysekaiConvertItemModelBase.SingleObtainResource;
        if (x21 == 0) goto B26;
        UIPartsItemThumbnail.Setup(/* … */);

    B24:
        if (x0 == 0) goto B26;
        TailCall(Sekai.UIPartsThumbnail.Show);

    B26:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

}

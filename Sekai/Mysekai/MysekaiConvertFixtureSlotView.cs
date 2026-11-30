// Sekai.Mysekai.MysekaiConvertFixtureSlotView
namespace Sekai.Mysekai;

class MysekaiConvertFixtureSlotView
{
    public MysekaiConvertFixtureSlotView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Mysekai.MysekaiConvertFixtureSlotView.DisposeImage(/* … */);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B4:
        UnresolvedCall();
    }

    private void DisposeImage()
    {
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B4;

    B6:
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B12:
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B15;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void Setup(int slotId, IMysekaiConvertItemModel convertItemModel)
    {
        Mysekai.MysekaiConvertFixtureSlotView.SetupImage(/* … */);
        Mysekai.MysekaiConvertFixtureSlotView.SetupSlotNumber(/* … */);
        if (x20 == 0) goto B6;
        if (x19 == 0) goto B4;
        Mysekai.UIPartsMysekaiConvertItem.SetupImage(/* … */);
        Mysekai.UIPartsMysekaiConvertItem.SetupThumbnail(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B6:
        UnresolvedCall();
    }

    public void SetupEmpty(int slotId)
    {
        Mysekai.MysekaiConvertFixtureSlotView.SetupImage(/* … */);
        Mysekai.MysekaiConvertFixtureSlotView.SetupSlotNumber(/* … */);
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.Hide);

    B5:
        UnresolvedCall();
    }

    private void SetupImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x24 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.UI.Image.set_sprite(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B8;

    B12:
        if (x25 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B15;

    B19:
        if (x25 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B22;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B30;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B30:
        UnresolvedCall();
    }

    private void SetupSlotNumber(int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}

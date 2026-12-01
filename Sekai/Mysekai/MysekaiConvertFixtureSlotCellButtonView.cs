// Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView
namespace Sekai.Mysekai;

class MysekaiConvertFixtureSlotCellButtonView
{
    public MysekaiConvertFixtureSlotCellButtonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.DisposeImage);
    }

    private void DisposeImage()
    {
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B6:
        UnresolvedCall();
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayConvertStart()
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.RefreshInProcessing);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void RefreshInProcessing(bool isReceivable)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel slotModel, Action onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.SetupImage(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.GT) goto B15;
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.SetupInReady(/* … */);
        goto B10;

    B15:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.SetupInComplete(/* … */);
        goto B10;

    B5:
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.SetupInLocked(/* … */);
        goto B10;

    B7:
        if (x0 == 0) goto B11;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.RefreshInProcessing(/* … */);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B11:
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B10:
        UnresolvedCall();
    }

    private void SetupInComplete()
    {
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void SetupInLocked()
    {
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void SetupInProcessing(bool isReceivable)
    {
        if (x0 == 0) goto B2;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.RefreshInProcessing);

    B2:
        UnresolvedCall();
    }

    private void SetupInReady()
    {
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

}

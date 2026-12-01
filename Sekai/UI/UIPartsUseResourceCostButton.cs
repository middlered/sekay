// Sekai.UI.UIPartsUseResourceCostButton
namespace Sekai.UI;

class UIPartsUseResourceCostButton
{
    public UIPartsUseResourceCostButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private CustomTextMesh GetCostQuantityText(bool isCostPaid)
    {
        if ((w1 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public void Refresh(ResourceType costResourceType, int costResourceId, int costResourceQuantity, string buttonText, bool highlight)
    {
        if (x0 == 0) goto B13;
        UI.ResourceIconLoader.Load(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x21 == 0) goto B13;
        UI.UIPartsCommonButton.GetSpriteName(/* … */);
        SpriteAtlasUtility.GetSprite(/* … */);
        UnityEngine.UI.Image.set_sprite(/* … */);

    B19:
        UI.UIPartsCommonButton.SetGlowCoverColor(/* … */);
        // cmp w19, #7
        if (ArmCondition.NE) goto B6;
        if (x8 != 0) goto B7;
        goto B13;

    B6:
        if (x8 == 0) goto B13;

    B7:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w19, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w19, #7
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnClick()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}

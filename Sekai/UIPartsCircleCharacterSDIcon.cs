// Sekai.UIPartsCircleCharacterSDIcon
namespace Sekai;

class UIPartsCircleCharacterSDIcon
{
    public UIPartsCircleCharacterSDIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B2:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B2:
        UnresolvedCall();
    }

    public void RefreshIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x21 == 0) goto B16;
        _ = Character2DModel.Exist;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        CallConstructor<SDGameCharacterIconConfiguration>(/* … */);
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B14;
        goto B16;

    B11:
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomImage.Hide);

    B13:
        CallIndirect(x8);
        if (x21 == 0) goto B16;

    B14:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.UI.CustomImage.Show);

    B16:
        UnresolvedCall();
    }

    public void Setup(int gameCharacterUnitId)
    {
        TailCall(Sekai.UIPartsCircleCharacterSDIcon.RefreshIcon);
    }

}

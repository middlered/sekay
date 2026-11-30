// Sekai.Mysekai.CharacterBandIcon
namespace Sekai.Mysekai;

class CharacterBandIcon
{
    public CharacterBandIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.CharacterBandIcon.Dispose);
    }

    public void Setup(Character2DModel character2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SDGameCharacterIconConfiguration>(/* … */);
        if (x21 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x22 != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B32;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B9:
        return;

    B10:
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B26;
        goto B32;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B18:
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B29;
        goto B32;

    B25:
        CallIndirect(x8);
        if (x21 == 0) goto B32;

    B26:
        AtlasImage.set_SpriteName(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B31;
        goto B32;

    B28:
        CallIndirect(x8);
        if (x21 == 0) goto B32;

    B29:
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x22 == 0) goto B32;
        UnityEngine.UI.Image.set_sprite(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;

    B31:
        TailCall(UnityEngine.GameObject.SetActive);

    B32:
        UnresolvedCall();
    }

    public void Setup(int gameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        if (x0 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        TailCall(Sekai.Mysekai.CharacterBandIcon.Setup);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}

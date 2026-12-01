// Sekai.UIPartsCharacterIcon
namespace Sekai;

class UIPartsCharacterIcon
{
    public UIPartsCharacterIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void ApplySerializeFieldIconSettings()
    {
        UIPartsCharacterIcon.UpdateIcon(/* … */);
        TailCall(Sekai.UIPartsCharacterIcon.UpdateSize);
    }

    private void Awake()
    {
        if (x0 == 0) goto B9;
        UI.CustomImage.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomImage.Hide);

    B9:
        UnresolvedCall();
    }

    public void Empty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B4:
        UnresolvedCall();
    }

    public void HideAssetBundleIconImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.Hide);

    B8:
        UnresolvedCall();
    }

    public void Mob()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B4:
        UnresolvedCall();
    }

    public void Mob(UIPartsCharacterIcon.Size size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        AtlasImage.set_SpriteName(/* … */);
        TailCall(Sekai.UIPartsCharacterIcon.UpdateSize);

    B4:
        UnresolvedCall();
    }

    private void SetAreaTimeType(AreaTimeType areaTimeType)
    {
        return;
    }

    private void SetAssetBundleIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w9 == 0) goto B26;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B24;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B14;
        goto B22;

    B13:
        CallIndirect(x8);
        if (x22 == 0) goto B22;

    B14:
        UnresolvedCall();
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B22;

    B20:
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B21:
        CallIndirect(x8);
        if (x19 != 0) goto B20;

    B22:
        UnresolvedCall();
    }

    public void SetGrayMask(bool flag)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void Setup(Color color)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    private void Setup(UIPartsCharacterIcon.Size size)
    {
        TailCall(Sekai.UIPartsCharacterIcon.UpdateSize);
    }

    private void Setup(int characterId)
    {
        TailCall(Sekai.UIPartsCharacterIcon.UpdateIcon);
    }

    public void Setup(IUIPartsCharacterIconConfiguration configuration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        UIPartsCharacterIcon.SetupIconSprite(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        TailCall(Sekai.UIPartsCharacterIcon.UpdateSize);

    B18:
        UnresolvedCall();
    }

    public void Setup(int characterId, Color color)
    {
        UIPartsCharacterIcon.UpdateIcon(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void Setup(int characterId, UIPartsCharacterIcon.Size size)
    {
        if (x0 == 0) goto B2;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UIPartsCharacterIcon.UpdateIcon(/* … */);
        UIPartsCharacterIcon.UpdateSize(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(int characterId, UIPartsCharacterIcon.Size size, Color color)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UIPartsCharacterIcon.UpdateIcon(/* … */);
        UIPartsCharacterIcon.UpdateSize(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void Setup(int characterId, UIPartsCharacterIcon.Size size, SupportUnitType supportUnitType, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w23, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, #4
        if (ArmCondition.HI) goto B11;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        GameCharacterIconConfiguration.GetGameCharacterMikuIconName(/* … */);
        if (x23 == 0) goto B18;
        goto B16;

    B9:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UIPartsCharacterIcon.UpdateIcon(/* … */);
        goto B17;

    B11:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        GameCharacterIconConfiguration.GetGameCharacterIconName(/* … */);
        if (x22 == 0) goto B18;

    B16:
        AtlasImage.set_SpriteName(/* … */);

    B17:
        UIPartsCharacterIcon.UpdateSize(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupIconSprite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B14;

    B8:
        if (x0 == 0) goto B35;
        UI.CustomImage.Hide(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B12:
        TailCall(Sekai.UIPartsCharacterIcon.SetAssetBundleIcon);

    B13:
        CallIndirect(x8);
        if (w8 != 0) goto B8;

    B14:
        if (x0 == 0) goto B35;
        UI.CustomImage.Show(/* … */);
        if (x21 == 0) goto B35;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B27;
        goto B35;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B24:
        if (x0 == 0) goto B35;
        UI.CustomImage.Show(/* … */);
        TailCall(Sekai.UIPartsCharacterIcon.SetAssetBundleIcon);

    B26:
        CallIndirect(x8);
        if (x20 == 0) goto B35;

    B27:
        AtlasImage.set_SpriteName(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B30:
        return;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B33:
        if (x0 == 0) goto B35;
        TailCall(Sekai.UI.CustomImage.Hide);

    B35:
        UnresolvedCall();
    }

    private void ShowAssetBundleIconImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.Show);

    B8:
        UnresolvedCall();
    }

    protected void UpdateIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B13;
        if (w21 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        GameCharacterIconConfiguration.GetGameCharacterIconName(/* … */);
        if (x20 == 0) goto B18;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B18;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B13:
        return;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B18:
        UnresolvedCall();
    }

    private void UpdateSize()
    {
        // cmp w8, #3
        if (ArmCondition.GT) goto B25;
        // cmp w8, #1
        if (ArmCondition.GT) goto B28;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B25:
        // cmp w8, #5
        if (ArmCondition.GT) goto B30;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #5
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B28:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B30:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #7
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B11:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B13:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B15:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        goto B19;

    B17:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;

    B19:
        TailCall(UnityEngine.Transform.set_localScale);

    B10:
        return;

    B20:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public UIPartsCharacterIcon.Size get_IconSize()
    {
        return Result();
    }

    public void set_CharacterId(int value)
    {
        TailCall(Sekai.UIPartsCharacterIcon.UpdateIcon);
    }

    public void set_IconSize(UIPartsCharacterIcon.Size value)
    {
        TailCall(Sekai.UIPartsCharacterIcon.UpdateSize);
    }

}

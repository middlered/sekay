// Sekai.MusicSelectUnitTab
namespace Sekai;

class MusicSelectUnitTab
{
    public MusicSelectUnitTab()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private MusicSelectUnitTab.Kind GetKind(CategoryTabType type)
    {
        // cmn w8, #6
        return Result();
    }

    private string GetSpriteName(CategoryTabType tabType, MusicSelectUnitTab.Status status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        // cmp w20, #4
        if (ArmCondition.GT) goto B45;
        // cmp w20, #1
        if (ArmCondition.LE) goto B51;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #4
        if (ArmCondition.NE) goto B20;
        if (w19 != 0) goto B28;
        goto B57;

    B45:
        // cmp w20, #6
        if (ArmCondition.LE) goto B55;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #8
        if (ArmCondition.EQ) goto B60;
        // cmp w20, #0x11
        if (ArmCondition.NE) goto B20;
        if (w19 != 0) goto B28;
        goto B57;

    B51:
        if (w20 == 0) goto B6;
        // cmp w20, #1
        if (ArmCondition.NE) goto B20;
        if (w19 != 0) goto B28;
        goto B57;

    B55:
        // cmp w20, #5
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #6
        if (ArmCondition.NE) goto B20;
        if (w19 != 0) goto B28;
        goto B57;

    B6:
        if (w19 != 0) goto B28;
        goto B57;

    B8:
        if (w19 != 0) goto B28;
        goto B57;

    B10:
        if (w19 != 0) goto B28;
        goto B57;

    B12:
        if (w19 != 0) goto B28;
        goto B57;

    B14:
        if (w19 != 0) goto B28;

    B57:
        goto B33;

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B22:
        if (w8 == 0) goto B36;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);

    B60:
        if (w19 == 0) goto B57;

    B28:
        // cmp w19, #1
        if (ArmCondition.NE) goto B61;
        goto B33;

    B61:

    B33:
        System.String.Concat(/* … */);
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;
    }

    private string GetText(CategoryTabType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if (ArmCondition.LE) goto B30;
        // cmp w8, #5
        if (ArmCondition.HS) goto B36;
        if (w8 == 0) goto B7;
        MusicUtility.GetMyList(/* … */);
        if (x0 != 0) goto B8;
        goto B10;

    B30:
        if (w19 == 0) goto B11;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B14;
        // cmp w19, #8
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B26;

    B36:
        // cmp w19, #0x10
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #0x11
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        goto B26;

    B7:
        UnresolvedCall();
        MusicUtility.GetMyList(/* … */);
        if (x0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B10;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B26;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B26;

    B17:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        TailCall(Sekai.WordingManager.Get);
    }

    public string GetText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #7
        if (ArmCondition.HI) goto B5;
        if (x0 == 0) goto B17;
        TailJumpIndirect(x2);

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B22;

    B0:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B0;

    B22:
        UnresolvedCall();
        goto B0;

    B17:
        UnresolvedCall();
    }

    private void OnClickTab()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void SetTabText(string text)
    {
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        if (x19 == 0) goto B4;
        if (x0 == 0) goto B4;
        // cmp w8, #4
        // cmp w8, #3
        TailCall(Sekai.UI.CustomTextMesh.set_FontSize);

    B4:
        UnresolvedCall();
    }

    public void Setup(CategoryTabType tabType, Action<CategoryTabType> onClick)
    {
        // Generated implementations: 2, 120 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.HI) goto B8;
        MusicSelectUnitTab.GetSpriteName(/* … */);
        if (x21 == 0) goto B32;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B32;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B32;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 != 0) goto B33;
        goto B32;

    B8:
        MusicSelectUnitTab.GetText(/* … */);
        if (x0 == 0) goto B32;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B32;
        // cmp w8, #4
        // cmp w8, #3
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (x0 == 0) goto B32;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B32;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B32;

    B33:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x19 == 0) goto B31;
        if (w8 == 0) goto B35;
        if (x1 != 0) goto B37;
        goto B20;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B20:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        if (x1 != 0) goto B42;
        goto B40;

    B39:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B40:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    public void SwitchActive(MusicSelectUnitTab.Status status)
    {
        // Generated implementations: 2, 128 bytes total.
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
        // cmp w8, #5
        if (ArmCondition.HI) goto B31;
        MusicSelectUnitTab.GetSpriteName(/* … */);
        if (x19 == 0) goto B30;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B31:
        if (x20 == 0) goto B32;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B32:
        // cmp w21, #1
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x19 == 0) goto B30;
        TailJumpIndirect(x2);

    B30:
        UnresolvedCall();
    }

    public void UpdateText(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #7
        if (ArmCondition.HI) goto B7;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        // cmp w8, #4
        // cmp w8, #3
        TailCall(Sekai.UI.CustomTextMesh.set_FontSize);

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        goto B10;

    B18:
        UnresolvedCall();
    }

    public CategoryTabType get_CategoryTabType()
    {
        return Result();
    }

    private Action<CategoryTabType> get_onClickTab()
    {
        return Result();
    }

    private void set_CategoryTabType(CategoryTabType value)
    {
        return;
    }

    private void set_onClickTab(Action<CategoryTabType> value)
    {
        TailCall(Unresolved);
    }

}

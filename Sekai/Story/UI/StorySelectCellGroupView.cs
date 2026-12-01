// Sekai.Story.UI.StorySelectCellGroupView
namespace Sekai.Story.UI;

class StorySelectCellGroupView
{
    public StorySelectCellGroupView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCellViews(IReadOnlyList<StorySelectCell.ViewData> cellViewDataList)
    {
        // Generated implementations: 1, 28 bytes total.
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
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B83;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        if (x21 == 0) goto B75;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x21 == 0) goto B77;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B78;
        // cmp w10, w9
        if (ArmCondition.LO) goto B74;
        // cmp x8, x1
        if (ArmCondition.NE) goto B74;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B26:

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (x9 == 0) goto B110;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B110:
        UnresolvedCall();
        goto B111;

    B33:

    B111:
        CallIndirect(x9);

    B35:
        if (x21 != 0) goto B84;
        if (x20 == 0) goto B83;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x20 == 0) goto B80;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B81;
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B44;

    B64:
        if (x20 == 0) goto B72;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);

    B72:
        if (x19 != 0) goto B85;
        return;

    B74:
        UnresolvedCall();
        goto B82;

    B75:
        UnresolvedCall();
        goto B82;

    B76:
        UnresolvedCall();
        goto B82;

    B77:
        UnresolvedCall();
        goto B82;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;
        goto B100;
        goto B104;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B65;
        goto B72;

    B103:
        UnresolvedCall();
        goto B107;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B106:
        UnresolvedCall();

    B107:
        UnresolvedCall();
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

    public void Setup(StorySelectCellGroupView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B28;

    B24:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        goto B30;

    B27:
        if (w22 == 0) goto B24;

    B28:
        if (x0 == 0) goto B16;
        WorldBloom.UI.StoryCellChapterHeaderView.Setup(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;

    B30:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        Story.UI.StorySelectCellGroupView.SetupMargin(/* … */);
        Story.UI.StorySelectCellGroupView.CreateCellViews(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupMargin(StorySelectCellGroupView.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B36;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B20;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        goto B12;

    B9:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;

    B12:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B22:
        if (w8 == 0) goto B34;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B36:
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

    public Action<StorySelectCell.ViewData> get_OnClickCell()
    {
        return Result();
    }

    public void set_OnClickCell(Action<StorySelectCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}

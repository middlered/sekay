// Sekai.UIPartsWorldBloomEventTopGroup
namespace Sekai;

class UIPartsWorldBloomEventTopGroup
{
    public UIPartsWorldBloomEventTopGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.WorldBloom.UIPartsChapterDetailPanel.Dispose);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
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

    private void OnClickChapterTabCell(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        // cmp w21, w19
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B11:
        return;

    B12:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B35;
        UI.WorldBloom.UIPartsWorldBloomChapterCellGroup.UpdateAllCellBaseImageAlpha(/* … */);
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B35;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B22;
        goto B35;

    B21:
        CallIndirect(x8);
        if (x8 == 0) goto B35;

    B22:
        if (x21 == 0) goto B35;
        UI.WorldBloom.UIPartsChapterDetailPanel.Setup(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B11;
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B35;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B33:
        CallIndirect(x8);
        return;

    B34:
        CallIndirect(x8);
        if (x0 != 0) goto B33;

    B35:
        UnresolvedCall();
    }

    public void Setup(UIPartsWorldBloomEventTopGroupViewModel viewModel, Action onRankingButton, Action<int> onSupportButton, Action<int> onChangeChapterNo)
    {
        // Generated implementations: 2, 416 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x23 == 0) goto B50;
        if (w8 == 0) goto B6;
        if (x26 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x26 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x26 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x26 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;

    B19:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B50;
        if (x26 == 0) goto B50;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B37;
        goto B50;

    B52:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;

    B30:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B43;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B54:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B50;
        UI.WorldBloom.UIPartsWorldBloomChapterCellGroup.Setup(/* … */);
        goto B45;

    B36:
        CallIndirect(x8);
        if (x8 == 0) goto B50;

    B37:
        if (x25 == 0) goto B50;
        UI.WorldBloom.UIPartsChapterDetailPanel.Setup(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);

    B45:
        _ = EventUtility.CheckExistInSession;
        UnresolvedCall();
        CallConstructor<UI.WorldBloom.UIPartsTotalRankingGroup.ViewData>(/* … */);
        if (x25 == 0) goto B50;
        if (x24 == 0) goto B50;
        UI.WorldBloom.UIPartsTotalRankingGroup.Setup(/* … */);
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B50:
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

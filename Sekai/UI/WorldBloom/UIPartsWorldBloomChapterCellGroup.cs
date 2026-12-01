// Sekai.UI.WorldBloom.UIPartsWorldBloomChapterCellGroup
namespace Sekai.UI.WorldBloom;

class UIPartsWorldBloomChapterCellGroup
{
    public UIPartsWorldBloomChapterCellGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddCell(int index)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private UIPartsWorldBloomChapterCell GetCellPrefab(UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType chapterCountType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B6;
        if (w20 != 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    public void Setup(IReadOnlyList<UIPartsWorldBloomChapterCell.ViewData> viewDataList, int startIndex, UIPartsWorldBloomEventTopGroupViewModel.ChapterCountType chapterCountType)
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
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.WorldBloom.UIPartsWorldBloomChapterCellGroup.GetCellPrefab(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B23;

    B20:

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        // cmp w22, w8
        if (ArmCondition.GE) goto B43;
        if (x0 == 0) goto B48;
        // cmp w8, w22
        if (ArmCondition.GT) goto B29;
        UI.WorldBloom.UIPartsWorldBloomChapterCellGroup.AddCell(/* … */);
        if (x0 == 0) goto B48;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B61;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B31;

    B61:
        UnresolvedCall();
        CallIndirect(x8);
        if (x24 != 0) goto B36;
        goto B48;

    B62:
        CallIndirect(x8);
        if (x24 == 0) goto B48;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 != 0) goto B20;
        goto B23;

    B43:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B47;
        CallIndirect(x9);

    B47:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateAllCellBaseImageAlpha(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w19, w21
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public Action<int> get_OnClickCell()
    {
        return Result();
    }

    public void set_OnClickCell(Action<int> value)
    {
        TailCall(Unresolved);
    }

}

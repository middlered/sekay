// Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScorePublishTagView
{
    public MusicScorePublishTagView()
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

    private void ClearAllTagCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B17;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B17:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x19 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        goto B25;

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnresolvedCall();

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B4;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.Dispose);
    }

    private void OnTagCellRemoveClicked(int tagId)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void RefreshTagUI(int currentTagCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B14;
        // cmp w8, w19
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B14;
        // cmp w19, #0
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B14:
        UnresolvedCall();
    }

    public void RefreshTags(List<int> selectedTagIds)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B27;
        if (w8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        if (x0 == 0) goto B45;
        if (x8 == 0) goto B26;
        // cmp w27, #1
        if (ArmCondition.LT) goto B28;
        goto B11;

    B9:
        UnresolvedCall();

    B10:
        // cmp w27, w22
        if (ArmCondition.EQ) goto B28;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        // cmp w22, w28
        if (ArmCondition.GE) goto B20;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B26;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagCell.Setup(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B10;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B26;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagCell.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B9;

    B26:
        UnresolvedCall();

    B27:
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.ClearAllTagCells(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTagUI);

    B28:
        // cmp w28, w27
        if (ArmCondition.LE) goto B44;
        // cmp w21, w27
        if (ArmCondition.LT) goto B44;

    B31:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B42;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B36:
        if (x22 == 0) goto B26;
        if (x0 == 0) goto B39;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B39:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.Destroy(/* … */);

    B42:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        // cmp w21, w27
        if (ArmCondition.GE) goto B31;

    B44:
        MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.RefreshTagUI(/* … */);
        return;

    B45:
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.ClearAllTagCells);
    }

    public void Setup(Action<int> onTagRemoved, Action onTagSelectStartButtonClicked)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Publish.MusicScorePublishTagView.<>c__DisplayClass7_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

}

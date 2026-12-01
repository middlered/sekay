// Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectList
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreTagSelectList
{
    public MusicScoreTagSelectList()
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

    private void BuildTagsFromMaster()
    {
        // Generated implementations: 3, 1060 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x21 != 0) goto B30;
        goto B27;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectList.UpdateTagsEnabledState);

    B31:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B9;
        // cmp w8, w9
        // cmp w8, #0
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Copy(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreTagSelectListCell.Setup(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreTagSelectListCell.Refresh);

    B9:
        UnresolvedCall();
    }

    private void OnToggleChanged(int tagId, bool isOn)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreTagSelectList.<>c__DisplayClass14_0>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B14;
        if (w20 == 0) goto B9;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        goto B11;

    B9:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B11:

    B12:
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.UpdateTagsEnabledState(/* … */);
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.RefreshAllCells(/* … */);
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x9 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B3:
        UnresolvedCall();
    }

    private void RefreshAllCells()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void Setup(int[] alreadySelectedTagIds, Action onSelectionChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (x21 != 0) goto B9;
        goto B12;

    B8:
        if (x21 == 0) goto B12;

    B9:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B12:
        UnresolvedCall();
        MusicScoreMaker.OutGame.MusicScoreTagSelectList.BuildTagsFromMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    private void UpdateTagsEnabledState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x10 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x11 == 0) goto B11;
        // cmp w20, w9
        if (ArmCondition.NE) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_IsValidSelection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public List<int> get_SelectedTagIds()
    {
        return Result();
    }

    private void set_SelectedTagIds(List<int> value)
    {
        TailCall(Unresolved);
    }

}

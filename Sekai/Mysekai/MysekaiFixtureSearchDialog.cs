// Sekai.Mysekai.MysekaiFixtureSearchDialog
namespace Sekai.Mysekai;

class MysekaiFixtureSearchDialog
{
    public MysekaiFixtureSearchDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B3:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        Common2ButtonDialog.OnClickOK(/* … */);
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CharacterFilterContent.GetUnCheckedIds(/* … */);
        Mysekai.MysekaiFixtureFilteredData.SetUnCheckedCharacterData(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        Mysekai.MysekaiFixtureFilteredData.SaveToStorage(/* … */);
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (x19 == 0) goto B4;
        Mysekai.FixtureTagSearch.RefreshFilterView(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.HashTagList.RefreshListView(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.HashTagList.RefreshListView);

    B4:
        UnresolvedCall();
    }

    public void OnSelectedTab(int index)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        // cmp w21, w20
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Setup(Action onApplyFilter, bool isShowNotCreatedFilter, MysekaiFixtureFilteredData.SearchTargetType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiFixtureFilteredData.Clone(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Mysekai.FixtureTagSearch.Setup(/* … */);
        if (x20 == 0) goto B11;
        if (x22 == 0) goto B11;
        CharacterUtility.UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(/* … */);
        if (x19 == 0) goto B11;
        CharacterFilterContent.Setup(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.CharacterFilterContent.SetCheckValueByToggleEnabled);

    B11:
        UnresolvedCall();
    }

}

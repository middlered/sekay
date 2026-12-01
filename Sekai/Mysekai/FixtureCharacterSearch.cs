// Sekai.Mysekai.FixtureCharacterSearch
namespace Sekai.Mysekai;

class FixtureCharacterSearch
{
    public FixtureCharacterSearch()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public int[] GetUnCheckedIds()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.GetUnCheckedIds);

    B5:
        UnresolvedCall();
    }

    public void Setup(MysekaiFixtureFilteredData filteredData)
    {
        if (x1 == 0) goto B4;
        CharacterUtility.UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(/* … */);
        if (x21 == 0) goto B4;
        CharacterFilterContent.Setup(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.CharacterFilterContent.SetCheckValueByToggleEnabled);

    B4:
        UnresolvedCall();
    }

}

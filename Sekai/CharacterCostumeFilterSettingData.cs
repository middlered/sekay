// Sekai.CharacterCostumeFilterSettingData
namespace Sekai;

class CharacterCostumeFilterSettingData
{
    public CharacterCostumeFilterSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public PossessionState get_PossessionStateFilter()
    {
        return Result();
    }

    public bool get_SortOrderByAsc()
    {
        return Result();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        return Result();
    }

    public void set_PossessionStateFilter(PossessionState value)
    {
        return;
    }

    public void set_SortOrderByAsc(bool value)
    {
        return;
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

}

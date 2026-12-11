// Sekai.CharacterFilterDialog
namespace Sekai;

class CharacterFilterDialog
{
    public CharacterFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public int[] GetCheckedIds()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.GetCheckedIds);

    B5:
        UnresolvedCall();
    }

    public bool GetOtherChecked()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.GetOtherChecked);

    B5:
        UnresolvedCall();
    }

    public void HideUnit()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.HideUnit);

    B5:
        UnresolvedCall();
    }

    public void Setup(int[] enableCharacterIds, int[] fixedCharacterIds, bool isOtherChecked = true)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterFilterContent.Setup);

    B5:
        UnresolvedCall();
    }

}

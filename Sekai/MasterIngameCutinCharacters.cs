// Sekai.MasterIngameCutinCharacters
namespace Sekai;

class MasterIngameCutinCharacters
{
    public MasterIngameCutinCharacters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B5;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}

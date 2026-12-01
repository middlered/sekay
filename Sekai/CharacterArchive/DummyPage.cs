// Sekai.CharacterArchive.DummyPage
namespace Sekai.CharacterArchive;

class DummyPage
{
    public DummyPage()
    {
        TailCall(Sekai.CharacterArchive.CharacterArchivePageBase..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void Refresh()
    {
        return;
    }

    public override void SetPageActions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public override void SetPageInputs()
    {
        return;
    }

}

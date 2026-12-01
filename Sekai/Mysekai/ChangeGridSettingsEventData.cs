// Sekai.Mysekai.ChangeGridSettingsEventData
namespace Sekai.Mysekai;

class ChangeGridSettingsEventData
{
    static ChangeGridSettingsEventData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private ChangeGridSettingsEventData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}

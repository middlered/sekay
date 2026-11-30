// Sekai.MasterLiveMission
namespace Sekai;

class MasterLiveMission
{
    public MasterLiveMission()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if (x0 == 0) goto B2;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B2:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}

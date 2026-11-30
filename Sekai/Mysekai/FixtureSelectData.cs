// Sekai.Mysekai.FixtureSelectData
namespace Sekai.Mysekai;

class FixtureSelectData
{
    public FixtureSelectData(MysekaiUniqueID uniqueID)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiUniqueID get_UID()
    {
        return Result();
    }

    private void set_UID(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}

// Sekai.ApiData.MasterMysekaiFixtureIdleTimeline
namespace Sekai.ApiData;

class MasterMysekaiFixtureIdleTimeline
{
    public MasterMysekaiFixtureIdleTimeline()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiFixtureIdleTimelineType get_FixtureIdleTimelineType()
    {
        return Result();
    }

    private void set_FixtureIdleTimelineType(MysekaiFixtureIdleTimelineType value)
    {
        return;
    }

}

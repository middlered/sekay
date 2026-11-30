// Sekai.Mysekai.OnHousingEditLayoutResponseEventData
namespace Sekai.Mysekai;

class OnHousingEditLayoutResponseEventData
{
    public OnHousingEditLayoutResponseEventData(int siteId, UserMysekaiHousingEditLayoutResponse response)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UserMysekaiHousingEditLayoutResponse get_Response()
    {
        return Result();
    }

    public int get_SiteId()
    {
        return Result();
    }

    private void set_Response(UserMysekaiHousingEditLayoutResponse value)
    {
        TailCall(Unresolved);
    }

    private void set_SiteId(int value)
    {
        return;
    }

}

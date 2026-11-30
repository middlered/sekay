// Sekai.Mysekai.CustomFurnitureSelectorEventData
namespace Sekai.Mysekai;

class CustomFurnitureSelectorEventData
{
    public CustomFurnitureSelectorEventData(MasterResource resource)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public MasterResource get_resource()
    {
        return Result();
    }

}

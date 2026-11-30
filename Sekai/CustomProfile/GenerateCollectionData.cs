// Sekai.CustomProfile.GenerateCollectionData
namespace Sekai.CustomProfile;

class GenerateCollectionData
{
    public GenerateCollectionData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public GenerateCollectionData(CollectionData data)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public GenerateCollectionData(GenerateCollectionData data)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public GenerateCollectionData(int id, int targetId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}

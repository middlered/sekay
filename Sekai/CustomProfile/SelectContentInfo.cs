// Sekai.CustomProfile.SelectContentInfo
namespace Sekai.CustomProfile;

class SelectContentInfo
{
    public SelectContentInfo(ContentType type, ResourceCollectionType resourceCollectionType, byte[] data)
    {
        TailCall(Unresolved);
    }

    public SelectContentInfo(ContentType type, byte[] data)
    {
        TailCall(Unresolved);
    }

    public bool get_IsValid()
    {
        if (w8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

}

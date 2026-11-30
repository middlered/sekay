// Sekai.SnippetMasterCostume3dModelDefaultHairCacheData
namespace Sekai;

class SnippetMasterCostume3dModelDefaultHairCacheData
{
    public SnippetMasterCostume3dModelDefaultHairCacheData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public SnippetMasterCostume3dModelDefaultHairCacheData(int arraySize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

}

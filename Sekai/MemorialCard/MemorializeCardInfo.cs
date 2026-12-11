// Sekai.MemorialCard.MemorializeCardInfo
namespace Sekai.MemorialCard;

class MemorializeCardInfo
{
    public MemorializeCardInfo(MasterCard masterCard, MasterCardMemorialization masterCardMemorialization)
    {
        if (x2 == 0) goto B2;
        TailCall(Sekai.MemorialCard.MemorializeCardInfo..ctor);

    B2:
        UnresolvedCall();
    }

    public MemorializeCardInfo(MasterCard masterCard, string memorialPhrase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMemorialVoiceBundleName(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

}

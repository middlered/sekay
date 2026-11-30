// Sekai.AssetBundleElement
namespace Sekai;

class AssetBundleElement
{
    public AssetBundleElement()
    {
        TailCall(System.Object..ctor);
    }

    public AssetBundleElement(AssetBundleElement element)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.AssetBundleElement.Copy);
    }

    public void Copy(AssetBundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x1 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B7:
        // cmp x9, x10
        if (ArmCondition.GE) goto B12;
        if (x10 == 0) goto B11;
        // cmp x9, x11
        if (ArmCondition.HS) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        UnresolvedCall();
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

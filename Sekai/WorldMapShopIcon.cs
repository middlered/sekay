// Sekai.WorldMapShopIcon
namespace Sekai;

class WorldMapShopIcon
{
    public WorldMapShopIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(MasterShop masterShop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B15:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}

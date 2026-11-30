// Sekai.VirtualLivePenlightSelectorUnitIconConfiguration
namespace Sekai;

class VirtualLivePenlightSelectorUnitIconConfiguration
{
    public VirtualLivePenlightSelectorUnitIconConfiguration(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public SpriteAtlas get_Atlas()
    {
        return Result();
    }

    public PenlightColorData get_ColorData()
    {
        return Result();
    }

    public bool get_ExistMasterPenlightColor()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterPenlightColorModel.get_IsExist);

    B2:
        return Result();
    }

    public bool get_ExistMasterSubGameCharacterPenlightColor()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterSubGameCharacterPenlightColorModel.get_IsExist);

    B2:
        return Result();
    }

    public MasterPenlightColorModel get_MasterPenlightColor()
    {
        return Result();
    }

    public MasterSubGameCharacterPenlightColorModel get_MasterSubGameCharacterPenlightColor()
    {
        return Result();
    }

}

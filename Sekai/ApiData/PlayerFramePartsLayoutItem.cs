// Sekai.ApiData.PlayerFramePartsLayoutItem
namespace Sekai.ApiData;

class PlayerFramePartsLayoutItem
{
    public PlayerFramePartsLayoutItem()
    {
        TailCall(System.Object..ctor);
    }

    public PlayerFramePartPosition get_Position()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

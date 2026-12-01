// Sekai.UIPartsIcon.IconSetting
namespace Sekai;

class UIPartsIcon.IconSetting
{
    static IconSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w10 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w10 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();
    }

    public IconSetting()
    {
        TailCall(System.Object..ctor);
    }

}

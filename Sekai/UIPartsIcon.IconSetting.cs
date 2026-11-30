// Sekai.UIPartsIcon.IconSetting
namespace Sekai;

class UIPartsIcon.IconSetting
{
    static IconSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    public IconSetting()
    {
        TailCall(System.Object..ctor);
    }

}

// Sekai.Extensions.MusicCategoryExtensions
namespace Sekai.Extensions;

class MusicCategoryExtensions
{
    public static string GetCategoryName(MusicCategory musicCategory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #3
        if (ArmCondition.NE) goto B4;
        goto B5;

    B4:

    B5:
        System.Enum.ToString(/* … */);
        return Result();
    }

}

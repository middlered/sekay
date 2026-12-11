// Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Model;

class ScreenLayerMusicScoreMakerSearchModel
{
    public ScreenLayerMusicScoreMakerSearchModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public MusicScoreMakerSearchConfig.CategoryInfo[] GetCategoryInfoArray()
    {
        if (x19 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B19;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B19:
        UnresolvedCall();
    }

    public Defines.ContentType GetDefaultContentType(Defines.CategoryType categoryType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        MusicScoreMaker.OutGame.Search.MusicScoreMakerSearchConfig.GetDefaultContentType(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public void SetCurrentCategory(Defines.CategoryType category)
    {
        return;
    }

    public Defines.CategoryType get_CurrentCategory()
    {
        return Result();
    }

    private void set_CurrentCategory(Defines.CategoryType value)
    {
        return;
    }

}

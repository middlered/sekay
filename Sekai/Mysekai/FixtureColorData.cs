// Sekai.Mysekai.FixtureColorData
namespace Sekai.Mysekai;

class FixtureColorData
{
    public FixtureColorData(Texture2D texture, Dictionary<AdditionalTextureConstants.AdditionalTextureType, List<Texture2D>> additionalTexturesDict)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public FixtureColorData(Texture2D texture, Dictionary<AdditionalTextureConstants.AdditionalTextureType, List<Texture2D>> additionalTexturesDict, string colorCode, int colorTextureId, bool isSetDisableCover = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w24, #0
        if (ArmCondition.LE) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B13;

    B4:
        goto B22;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B7:
        if (w8 == 0) goto B25;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B4;

    B13:
        UnityEngine.ColorUtility.TryParseHtmlString(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B16:
        if (w8 == 0) goto B29;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
    }

}

// Sekai.GachaMemberDetailEpisode
namespace Sekai;

class GachaMemberDetailEpisode
{
    public GachaMemberDetailEpisode()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        GachaMemberDetailEpisodeCharacter.Dispose(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetEpisode(List<Character2DModel> episodeCharacters, GachaMemberDetailEpisodeCharacter episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x19 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (x19 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.GachaMemberDetailEpisodeCharacter.Setup);

    B9:
        UnresolvedCall();
    }

    public void Setup(List<List<Character2DModel>> episodeCharacters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B11;

    B5:
        // cmp w21, w9
        if (ArmCondition.GE) goto B12;
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        if (x22 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        GachaMemberDetailEpisode.SetEpisode(/* … */);
        if (x8 != 0) goto B5;
        goto B21;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x20 == 0) goto B21;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B17:
        if (x22 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B14;
        goto B13;

    B21:
        UnresolvedCall();
    }

}

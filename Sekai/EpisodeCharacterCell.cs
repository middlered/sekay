// Sekai.EpisodeCharacterCell
namespace Sekai;

class EpisodeCharacterCell
{
    public EpisodeCharacterCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(EpisodeCharacterCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnitLogoLoader.Load(/* … */);
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B22;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B20;
        _ = MasterGameCharacter.SupportUnitType;
        _ = MasterCharacter2D.UnitType;
        if (x21 == 0) goto B21;
        UIPartsCharacterIcon.Setup(/* … */);
        goto B6;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}

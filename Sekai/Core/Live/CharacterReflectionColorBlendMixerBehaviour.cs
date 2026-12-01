// Sekai.Core.Live.CharacterReflectionColorBlendMixerBehaviour
namespace Sekai.Core.Live;

class CharacterReflectionColorBlendMixerBehaviour
{
    public CharacterReflectionColorBlendMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B25:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B26:

    B5:
        return;

    B9:
        if (x8 == 0) goto B20;

    B27:
        // cmp w21, w9
        if (ArmCondition.GE) goto B25;
        if (x0 == 0) goto B20;
        Core.CharacterModel.UpdateReflectionColorBlend(/* … */);
        if (x8 != 0) goto B27;
        goto B20;

    B15:
        if (x8 == 0) goto B20;

    B17:
        // cmp w20, w9
        if (ArmCondition.GE) goto B26;
        if (x0 == 0) goto B20;
        Core.MusicItemModel.UpdateReflectionColorBlend(/* … */);
        if (x8 != 0) goto B17;

    B20:
        UnresolvedCall();
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B4:
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        // cmp w9, w20
        if (ArmCondition.NE) goto B29;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B31;

    B29:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B10:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B30:

    B31:
        return;

    B14:
        if (x8 == 0) goto B25;

    B16:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B25;
        Core.CharacterModel.UpdateReflectionColorBlend(/* … */);
        if (x8 != 0) goto B16;
        goto B25;

    B20:
        if (x8 == 0) goto B25;

    B22:
        // cmp w21, w9
        if (ArmCondition.GE) goto B30;
        if (x0 == 0) goto B25;
        Core.MusicItemModel.UpdateReflectionColorBlend(/* … */);
        if (x8 != 0) goto B22;

    B25:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, List<CharacterModel> characterModelList, List<MusicItemModel> musicItemModelList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x21 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B9;
        goto B12;

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B14;

    B12:
        UnresolvedCall();

    B13:

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

}

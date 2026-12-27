namespace AnakinsQoL.Internal;

// Only for local packages that have no Workshop ID. Use the registered,
// case-sensitive internal name. Never infer an owner from a display name.
internal static class ReviewedHudCopies
{
    internal static string SearchName(ulong id) => id switch
    {
        2562968836UL => "AdvancedWorldGen",
        2563309347UL => "MagicStorage",
        2563862309UL => "StarsAbove",
        2564381975UL => "CheatExtensions",
        2570931073UL => "Fargowiltas",
        2782337219UL => "FargowiltasMusic",
        2797518634UL => "ImproveGame",
        2802867430UL => "FargoSeeds",
        2815540735UL => "FargowiltasSouls",
        2824688072UL => "CalamityMod",
        2824688266UL => "CalamityModMusic",
        2825151264UL => "CalamityCN",
        2838015851UL => "CatalystMod",
        2847120725UL => "FargoChinese",
        2890863160UL => "FasterUI",
        2909886416UL => "ThoriumMod",
        3001692619UL => "ConciseModList",
        3026604494UL => "BInfoAcc",
        3044249615UL => "FargowiltasCrossmod",
        3175563903UL => "TepigCore",
        3175569149UL => "Terratweaks",
        3222493606UL => "Luminance",
        3299699015UL => "ModFolder",
        3349758108UL => "fgpt",
        3443694510UL => "AutoReforge",
        3455924006UL => "WeaponOutLite",
        3478363753UL => "Daybreak",
        3488801006UL => "WeaponOutLiteCN",
        3493069544UL => "CharCreationPreset",
        3631557282UL => "AccBag",
        3732711988UL => "MagicStorageModListTweaks",
        3751487992UL => "SettingsOverhaul",
        3767720306UL => "MagicStorageEnhanced",
        3785078221UL => "tOptimization",
        3817076614UL => "TerraPlayerBot",
        3849511589UL => "MovementSpeedLimiter",
        3850014669UL => "ProjectileEffectOpacity",
        3850561384UL => "LiveModConfig",
        3854015368UL => "EquipmentVanitySwitch",
        3858586480UL => "BossFocus",
        3860534726UL => "ProjectZenith",
        3863511478UL => "StarsAboveCNUltra",
        _ => ""
    };

    internal static ulong Resolve(ulong published, string name)
    {
        if (published != 0) return published;
        return name switch
        {
            "AdvancedWorldGen" => 2562968836UL,
            "StarsAbove" => 2563862309UL,
            "CheatExtensions" => 2564381975UL,
            "Fargowiltas" => 2570931073UL,
            "FargowiltasMusic" => 2782337219UL,
            "FargoSeeds" => 2802867430UL,
            "FargowiltasSouls" => 2815540735UL,
            "CalamityMod" => 2824688072UL,
            "CalamityModMusic" => 2824688266UL,
            "CalamityCN" => 2825151264UL,
            "CatalystMod" => 2838015851UL,
            "FargoChinese" => 2847120725UL,
            "FasterUI" => 2890863160UL,
            "ThoriumMod" => 2909886416UL,
            "ConciseModList" => 3001692619UL,
            "BInfoAcc" => 3026604494UL,
            "FargowiltasCrossmod" => 3044249615UL,
            "TepigCore" => 3175563903UL,
            "Terratweaks" => 3175569149UL,
            "Luminance" => 3222493606UL,
            "ModFolder" => 3299699015UL,
            "fgpt" => 3349758108UL,
            "AutoReforge" => 3443694510UL,
            "WeaponOutLite" => 3455924006UL,
            "Daybreak" => 3478363753UL,
            "WeaponOutLiteCN" => 3488801006UL,
            "CharCreationPreset" => 3493069544UL,
            "AccBag" => 3631557282UL,
            "MagicStorageModListTweaks" => 3732711988UL,
            "SettingsOverhaul" => 3751487992UL,
            "MagicStorageEnhanced" => 3767720306UL,
            "tOptimization" => 3785078221UL,
            "TerraPlayerBot" => 3817076614UL,
            "BossFocus" => 3858586480UL,
            _ => 0UL
        };
    }
}

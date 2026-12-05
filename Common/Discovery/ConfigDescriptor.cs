using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Discovery;

// Keep descriptors independent of the UI. Do not retain them across mod reloads.
internal sealed record ConfigEntry(MemberInfo Member, Type ValueType, bool UnverifiedCustomEditor = false, string Section = null);
internal sealed record ConfigDescriptor(ModConfig Config, IReadOnlyList<ConfigEntry> Entries);

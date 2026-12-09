using System;
using System.Collections.Generic;
using System.Linq;

namespace LiveModConfig.Common.Editing;

// Pure transaction observation policy used by the native clone/save path.
internal static class ConfigTransactionPolicy
{
    internal static bool ApplyTargets<T>(IReadOnlyList<(T Entry, object Value)> targets,
        Func<T, object> read, Action<T, object> write)
    {
        foreach (var target in targets)
            if (!Equals(read(target.Entry), target.Value))
                write(target.Entry, target.Value);
        return targets.All(target => Equals(read(target.Entry), target.Value));
    }

    internal static bool Observed<T>(IReadOnlyList<(T Entry, object Value)> changes,
        bool complete, Func<T, object> read) =>
        complete && changes.Count > 0 &&
        changes.All(change => Equals(read(change.Entry), change.Value));
}

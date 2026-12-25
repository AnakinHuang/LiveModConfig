using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Editing;

namespace LiveModConfig.Common.UI;

// One snapshot per visible configuration. The current tab can change via
// a native update or a server reply while a numeric edit is still open.
internal sealed class MovementEditorScope
{
    private readonly ConfigDescriptor page;
    private readonly ConfigEntry entry;
    private object value;
    internal int Revision { get; private set; }
    internal bool Current => value != null && Equals(value, Read());
    internal string Caption => value == null ? "" : ConfigLocalization.EnumText(page.Config, entry.ValueType, value);

    internal MovementEditorScope(ConfigDescriptor page, ConfigEntry entry)
    {
        this.page = page;
        this.entry = entry;
        value = Read();
    }

    private object Read()
    {
        try { return ConfigEditor.Read(page.Config, entry); }
        catch { return null; }
    }

    internal bool Refresh()
    {
        object next = Read();
        if (Equals(value, next)) return false;
        value = next;
        Revision++;
        return true;
    }
}

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Ships.Interface.Services;
using Ships.Interface.Settings;
using StellarWorks.API;

namespace Ponder.Runtime
{
    internal static class PreviewParts
    {
        private static readonly PartSettingsProvider Provider = new();
        internal static IReadOnlyCollection<PartSettings> All => Provider.GetAllPartSettings();

        internal static ContentId NativeId(ushort id) => new("native", id.ToString(CultureInfo.InvariantCulture));

        internal static string Key(PartSettings settings) =>
            settings.name.Contains(":") ? settings.name : NativeId(settings.id).ToString();

        internal static PartSettings Find(ContentId part)
        {
            if (!Plugin.WorldReady || part.Owner == null)
            {
                return null;
            }

            if (part.Owner == "native")
            {
                return ushort.TryParse(part.Name, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                    ? All.FirstOrDefault(settings => settings != null && settings.id == id && !settings.name.Contains(":"))
                    : null;
            }

            var key = part.ToString();
            return All.FirstOrDefault(settings => settings != null && settings.name == key);
        }
    }
}

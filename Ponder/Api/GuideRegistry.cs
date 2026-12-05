using System;
using System.Linq;
using System.Reflection;
using Ponder.Core;
using StellarWorks.API;

namespace Ponder
{
    /// <summary>A mod-owned collection of client-local guides.</summary>
    public sealed class GuideRegistry
    {
        public string ModId
        {
            get;
        }
        public Assembly Assembly
        {
            get;
        }

        internal GuideRegistry(string id, Assembly assembly)
        {
            ModId = id;
            Assembly = assembly;
        }

        /// <summary>Registers one titled guide on its target StellarWorks content keys.
        /// Ponder matches those keys to the active world's build-menu parts.</summary>
        public void RegisterGuide(GuideDefinition definition)
        {
            PonderRegistry.MainThread();
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            PonderRegistry.Identifier(definition.Id);
            if (definition.NativeParts != null && (ModId != "ponder" || Assembly != typeof(PonderRegistry).Assembly))
            {
                throw new ArgumentException("Native targets are reserved for Ponder's bundled guides.");
            }

            if (definition.NativeParts != null && definition.Parts?.Length > 0)
            {
                throw new ArgumentException("A bundled guide cannot mix native targets with StellarWorks target keys.");
            }

            var targets = definition.NativeParts ?? definition.Parts?.Select(key =>
            {
                var part = ContentId.Parse(key);
                if (part.Owner == "native")
                {
                    throw new ArgumentException("Native targets are reserved for Ponder's bundled guides.");
                }

                return part;
            }).ToArray();
            if (string.IsNullOrWhiteSpace(definition.Title) || definition.BuildScene == null || targets == null || targets.Length == 0 || definition.Steps == null || definition.Steps.Any(s => s == null))
            {
                throw new ArgumentException("A guide needs a title, target parts, scene builder and timed steps.");
            }

            var steps = definition.Steps.Select(s => new GuideStep { Caption = s.Caption ?? "", Duration = s.Duration }).ToArray();
            _ = new GuideClock(steps.Select(s => s.Duration).ToArray());
            var entry = new RegisteredGuide(ModId + ":" + definition.Id, definition.Title, steps, definition.BuildScene, definition.Sample);
            PonderRegistry.Catalog.Add(entry.Key, targets.Select(target => target.ToString()).ToArray(), entry);
        }
    }
}

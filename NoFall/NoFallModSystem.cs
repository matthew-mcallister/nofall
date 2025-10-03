using Vintagestory.API.Server;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace NoFall;

public class NoFallModSystem : ModSystem
{
    private ICoreServerAPI? sapi;

    public override void StartServerSide(ICoreServerAPI api)
    {
        sapi = api;

        // Apply to new spawns and to entities loaded from save
        sapi.Event.OnEntitySpawn += OnEntityReady;
        sapi.Event.OnEntityLoaded += OnEntityReady;

        // Optional: also apply to all entities currently in memory after world is ready
        // to catch anything created before this mod loaded during server boot.
        sapi.Event.SaveGameLoaded += () =>
        {
            foreach (var ent in sapi.World.LoadedEntities.Values)
            {
                OnEntityReady(ent);
            }
        };
    }

    public override void Dispose()
    {
        if (sapi != null)
        {
            sapi.Event.OnEntitySpawn -= OnEntityReady;
            sapi.Event.OnEntityLoaded -= OnEntityReady;
        }
    }

    private void OnEntityReady(Entity entity)
    {
        if (entity == null) return;

        // Preserve normal behavior for players
        if (entity is EntityPlayer) return;

        // Prevent this entity’s collisions from triggering neighbor updates (e.g., unstable block falling)
        entity.ImpactBlockUpdateChance = 0f;
    }
}

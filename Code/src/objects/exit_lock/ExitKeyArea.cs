namespace Floodwaters.Objects;

public class ExitKeyArea : UpdatableAndDeletable {
	private readonly PlacedObject pObj;

	private ExitKeyData Data => this.pObj.data as ExitKeyData;

	public ExitKeyArea(Room room, PlacedObject pObj) {
		this.room = room;
		this.pObj = pObj;

		if (this.Data.saveSpecific ? room.game.rainWorld.progression.miscProgressionData.HasRegionExitKey("", this.Data.key) : room.game.rainWorld.progression.miscProgressionData.HasRegionExitKey(room.world.name, this.Data.key)) {
			this.Destroy();
		}
	}

	public override void Update(bool eu) {
		if (this.slatedForDeletetion) {
			return;
		}

		base.Update(eu);

		foreach (AbstractCreature creature in this.room.game.session.Players) {
			if (creature.realizedCreature == null || !creature.realizedCreature.Consious || (creature.realizedCreature as Player).dangerGrasp != null || creature.realizedCreature.room != this.room) {
				continue;
			}

			if (new Rect(this.pObj.pos, this.Data.handlePos).Contains(creature.realizedCreature.mainBodyChunk.pos)) {
				this.Unlock();
				return;
			}
		}
	}

	public void Unlock() {
		this.room.game.rainWorld.progression.miscProgressionData.AddRegionExitKey(this.Data.saveSpecific ? "" : this.room.world.name, this.Data.key);
		foreach (ExitLock exitLock in this.room.updateList.OfType<ExitLock>()) {
			exitLock.Refresh();
		}
		if (this.room.game.cameras[0].hud != null && this.room.game.cameras[0].hud.textPrompt != null && this.Data.announcement.Length > 0) {
			this.room.game.cameras[0].hud.textPrompt.AddMessage(this.room.game.manager.rainWorld.inGameTranslator.Translate(this.Data.announcement), 20, 160, darken: true, hideHud: true);
		}
		this.Destroy();
	}
}
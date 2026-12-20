namespace Floodwaters.Objects;

public class Icicle : Spear, IReactToNoises {
	private Color blackColor;
	private Color snowColor;
	private bool allowStuck = false;
	private int fallDelay = -1;

	public Icicle(AbstractPhysicalObject abstractPhysicalObject) : base(abstractPhysicalObject, abstractPhysicalObject.world) {
		this.doNotTumbleAtLowSpeed = true;
		this.alwaysStickInWalls = true;
		this.buoyancy = 1.1f;
	}

	public override void PlaceInRoom(Room placeRoom) {
		this.allowStuck = true;
		base.PlaceInRoom(placeRoom);
		this.allowStuck = false;
	}

	public override void Update(bool eu) {
		base.Update(eu);

		this.spearDamageBonus = 0.5f;
		if (this.fallDelay > 0) {
			this.fallDelay--;
			if (this.fallDelay == 0) {
				this.Fall();
			}
		}
	}

	public override bool HitSomething(SharedPhysics.CollisionResult result, bool eu) {
		if (result.obj == null) {
			return false;
		}
		if (result.obj.abstractPhysicalObject.rippleLayer != this.abstractPhysicalObject.rippleLayer && !result.obj.abstractPhysicalObject.rippleBothSides && !this.abstractPhysicalObject.rippleBothSides) {
			return false;
		}

		bool b = base.HitSomething(result, eu);
		this.Shatter();
		return b;
	}

	public override void Grabbed(Creature.Grasp grasp) {
		if (grasp.grabber is Player) {
			for (int i = 0; i < this.room.game.cameras.Length; i++) {
				this.room.game.cameras[i].MoveObjectToContainer(base.graphicsModule, null);
			}
		}

		base.Grabbed(grasp);
	}

	public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) {
		Random.State state = Random.state;
		Random.InitState(this.abstractSpear.ID.RandomSeed);
		sLeaser.sprites = new FSprite[1];
		sLeaser.sprites[0] = TriangleMesh.MakeGridMesh("Icicle" + Mathf.FloorToInt(Random.value * 6f), 1);
		float w = Mathf.Lerp(1.5f, 3f, Random.value);
		float h = Mathf.Lerp(20f, 32f, Random.value);
		TriangleMesh.QuadGridMesh([ new Vector2(-w, -h), new Vector2(-w, h), new Vector2(w, h), new Vector2(w, -h) ], sLeaser.sprites[0] as TriangleMesh, 1);
		Random.state = state;

		this.AddToContainer(sLeaser, rCam, null);
	}

	public override void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette) {
		base.ApplyPalette(sLeaser, rCam, palette);

		Color snow = palette.texture.GetPixel(6, 1);
		Color snowLight = palette.texture.GetPixel(6, 9);
		this.snowColor = Color.Lerp(Color.Lerp(snow, snowLight, 0.75f), Color.white, 0.75f);
		this.blackColor = palette.blackColor;
	}

	public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos) {
		base.DrawSprites(sLeaser, rCam, timeStacker, camPos);

		TriangleMesh mesh = sLeaser.sprites[0] as TriangleMesh;
		if (this.blink > 0 && Random.value < 0.5f) {
			mesh.color = this.blackColor;
		}
		else {
			mesh.color = Color.white;
		}
		mesh.verticeColors[0] = IceCube.GetIceColor(1f, rCam, this.snowColor);
		mesh.verticeColors[1] = IceCube.GetIceColor(1f, rCam, this.snowColor);
		mesh.verticeColors[2] = IceCube.GetIceColor(0.5f, rCam, this.snowColor);
		mesh.verticeColors[3] = IceCube.GetIceColor(0.5f, rCam, this.snowColor);
	}

	public void Fall() {
		if (this.stuckInWall == null)
			return;

		this.thrownBy = null;
		this.thrownPos = this.firstChunk.pos;
		this.throwDir = new IntVector2(0, -1);
		this.firstFrameTraceFromPos = null;
		this.ChangeOverlap(newOverlap: true);
		this.firstChunk.vel.x = 0f;
		this.firstChunk.vel.y = this.throwDir.y * 5f;
		this.overrideExitThrownSpeed = 0f;
		this.ChangeMode(Mode.Thrown);
		this.setRotation = this.throwDir.ToVector2();
		this.rotationSpeed = 0f;
		this.meleeHitChunk = null;
	}

	public void Shatter() {
		this.room?.PlaySound(Enums.IceShatter, base.firstChunk.pos);
		for (int n = 40; n > 0; n--) {
			this.room.AddObject(new Spark(base.firstChunk.pos, Custom.RNV(), Color.white, null, 20, 50));
		}
		this.Destroy();
	}

	public override void ChangeMode(Mode newMode) {
		if (this.allowStuck) {
			base.ChangeMode(newMode);
			if (newMode == Mode.StuckInWall) {
				this.setRotation = this.setRotation.HasValue ? -this.setRotation : null;
				if (this.stuckInWall.HasValue) {
					this.stuckInWall = this.stuckInWall.Value with { x = this.stuckInWall.Value.x + Random.Range(-10f, 10f) };
				}
				this.addPoles = false;
			}
			return;
		}

		if (newMode == Mode.StuckInCreature || newMode == Mode.StuckInWall) {
			this.room?.PlaySound(newMode == Mode.StuckInCreature ? SoundID.Spear_Stick_In_Creature : SoundID.Spear_Bounce_Off_Wall, base.firstChunk.pos);
			this.Shatter();
			return;
		}

		base.ChangeMode(newMode);
	}

	public void NoiseInRoom(InGameNoise noise) {
		if (this.fallDelay != -1 || this.stuckInWall == null)
			return;

		float str = noise.strength / Mathf.Max((noise.pos - this.firstChunk.pos).magnitude / 400f, 1f);
		if (str >= 1400f) {
			this.fallDelay = Random.Range(5, 20);
		}
	}

	public class AbstractIcicle : AbstractSpear {
		public AbstractIcicle(World world, Spear realizedObject, WorldCoordinate pos, EntityID ID) : base(world, realizedObject, pos, ID, false) {
			this.type = Enums.Icicle;
		}
	}
}
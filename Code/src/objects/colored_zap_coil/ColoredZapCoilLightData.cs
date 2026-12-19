namespace Floodwaters.Objects;

public class ColoredZapCoilLightData : PlacedObject.ResizableObjectData {
	public Vector2 panelPos = new Vector2(100f, 50f);
	public Color color = Color.red;

	public ColoredZapCoilLightData(PlacedObject owner) : base(owner) {
		this.handlePos = new Vector2(300f, 0f);
	}

	public override void FromString(string s) {
		base.FromString(s);

		try {
			string[] array = Regex.Split(s, "~");
			this.panelPos.x = float.Parse(array[2], NumberStyles.Any, CultureInfo.InvariantCulture);
			this.panelPos.y = float.Parse(array[3], NumberStyles.Any, CultureInfo.InvariantCulture);
			this.color.r = float.Parse(array[4], NumberStyles.Any, CultureInfo.InvariantCulture);
			this.color.g = float.Parse(array[5], NumberStyles.Any, CultureInfo.InvariantCulture);
			this.color.b = float.Parse(array[6], NumberStyles.Any, CultureInfo.InvariantCulture);
			this.unrecognizedAttributes = SaveUtils.PopulateUnrecognizedStringAttrs(array, 4);
		} catch (Exception) {}
	}

	public override string ToString() {
		string text = this.BaseSaveString() + string.Format(CultureInfo.InvariantCulture, "~{0}~{1}~{2}~{3}~{4}",
			this.panelPos.x,
			this.panelPos.y,
			this.color.r,
			this.color.g,
			this.color.b
		);
		text = SaveState.SetCustomData(this, text);
		return SaveUtils.AppendUnrecognizedStringAttrs(text, "~", this.unrecognizedAttributes);
	}
}
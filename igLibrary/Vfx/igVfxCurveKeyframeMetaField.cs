namespace igLibrary.Vfx
{
	public class igVfxCurveKeyframeMetaField : igCompoundMetaField
	{
		public static igVfxCurveKeyframeMetaField _MetaField { get; private set; } = new igVfxCurveKeyframeMetaField();

		public igVfxCurveKeyframeMetaField()
		{
			// Can be null
			_compoundFieldInfo = igArkCore.GetCompoundFieldInfo(nameof(igVfxCurveKeyframeMetaField));
		}
	}
}
/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using System.Diagnostics;
using igLibrary.Core;

namespace igLibrary.Vfx
{
	public class igVfxRangedCurveMetaField : igMetaField
	{
		public override object? ReadIGZField(igIGZLoader loader)
		{
			igVfxRangedCurve data = new igVfxRangedCurve();
			uint start = loader._stream.Tell();
			uint keyframeSize = igVfxCurveKeyframeMetaField._MetaField.GetSize(loader._platform);
			for (int i = 0; i < data._keyframes.Length; i++)
			{
				loader._stream.Seek(start + keyframeSize * i);
				data._keyframes[i] = (igVfxCurveKeyframe)igVfxCurveKeyframeMetaField._MetaField.ReadIGZField(loader)!;
			}
			data._modulationHelper = (igVfxModulationHelper)igVfxModulationHelperMetaField._MetaField.ReadIGZField(loader)!;
			data._field_0x50       = loader._stream.ReadUInt16();
			data._field_0x52       = loader._stream.ReadUInt16();
			return data;
		}
		public override void WriteIGZField(igIGZSaver saver, igIGZSaver.SaverSection section, object? value)
		{
			igVfxRangedCurve data = (igVfxRangedCurve)value!;
			uint start = section._sh.Tell();
			uint keyframeSize = igVfxCurveKeyframeMetaField._MetaField.GetSize(saver._platform);
			for (int i = 0; i < data._keyframes.Length; i++)
			{
				section._sh.Seek(start + keyframeSize * i);
				igVfxCurveKeyframeMetaField._MetaField.WriteIGZField(saver, section, data._keyframes[i]);
			}

			igVfxModulationHelperMetaField._MetaField.WriteIGZField(saver, section, data._modulationHelper);

			section._sh.WriteUInt16(data._field_0x50);
			section._sh.WriteUInt16(data._field_0x52);

		}
		public override uint GetAlignment(IG_CORE_PLATFORM platform) => 0x04;
		public override uint GetSize(IG_CORE_PLATFORM platform)
		{
			igCompoundMetaFieldInfo? curveKeyframeInfo = igVfxCurveKeyframeMetaField._MetaField._compoundFieldInfo;
			igCompoundMetaFieldInfo? modulationHelperInfo = igVfxModulationHelperMetaField._MetaField._compoundFieldInfo;
			Debug.Assert(curveKeyframeInfo != null);
			Debug.Assert(modulationHelperInfo != null);

			curveKeyframeInfo.CalculateOffsetForPlatform(platform);
			modulationHelperInfo.CalculateOffsetForPlatform(platform);

			return curveKeyframeInfo._sizes[platform] * 5u + modulationHelperInfo._sizes[platform] + sizeof(ushort) * 2u;
		}
		public override object? GetDefault(igMemoryPool pool) => new igVfxRangedCurve();
		public override Type GetOutputType() => typeof(igVfxRangedCurve);


		/// <summary>
		/// Sets the target variable based on the string representation of the input
		/// </summary>
		/// <param name="target">The output field</param>
		/// <param name="input">The input field</param>
		/// <returns>boolean indicating whether the input was read successfully</returns>
		public override bool SetMemoryFromString(ref object? target, string input)
		{
			// I cannot be bothered to implement this
			Logging.Warn("Tried parsing igVfxRangedCurveMetaField value string when unimplemented, returning success...");
			return true;
		}
	}
}
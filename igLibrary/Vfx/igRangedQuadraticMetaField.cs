/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using igLibrary.Core;

namespace igLibrary.Vfx
{
	public class igRangedQuadraticMetaField : igMetaField
	{
		public override object? ReadIGZField(igIGZLoader loader)
		{
			igRangedQuadratic data = new igRangedQuadratic();
			data._field0x00 = loader._stream.ReadSingle();
			data._field0x04 = loader._stream.ReadSingle();
			data._field0x08 = loader._stream.ReadSingle();
			data._field0x0C = loader._stream.ReadSingle();
			data._field0x10 = loader._stream.ReadSingle();
			data._field0x14 = loader._stream.ReadSingle();
			data._field0x18 = loader._stream.ReadSingle();
			data._field0x1C = loader._stream.ReadSingle();
			return data;
		}
		public override void WriteIGZField(igIGZSaver saver, igIGZSaver.SaverSection section, object? value)
		{
			igRangedQuadratic data = (igRangedQuadratic)value!;
			section._sh.WriteSingle(data._field0x00);
			section._sh.WriteSingle(data._field0x04);
			section._sh.WriteSingle(data._field0x08);
			section._sh.WriteSingle(data._field0x0C);
			section._sh.WriteSingle(data._field0x10);
			section._sh.WriteSingle(data._field0x14);
			section._sh.WriteSingle(data._field0x18);
			section._sh.WriteSingle(data._field0x1C);
		}
		public override uint GetAlignment(IG_CORE_PLATFORM platform) => 0x04;
		public override uint GetSize(IG_CORE_PLATFORM platform) => 0x20;
		public override Type GetOutputType() => typeof(igRangedQuadratic);


		/// <summary>
		/// Sets the target variable based on the string representation of the input
		/// </summary>
		/// <param name="target">The output field</param>
		/// <param name="input">The input field</param>
		/// <returns>boolean indicating whether the input was read successfully</returns>
		public override bool SetMemoryFromString(ref object? target, string input)
		{
			string[] floats = input.Split(',');
			if (floats.Length != 8) return false;

			igRangedQuadratic tempTarget;

			if (!float.TryParse(floats[0], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x00)) return false;
			if (!float.TryParse(floats[1], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x04)) return false;
			if (!float.TryParse(floats[2], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x08)) return false;
			if (!float.TryParse(floats[3], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x0C)) return false;
			if (!float.TryParse(floats[4], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x10)) return false;
			if (!float.TryParse(floats[5], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x14)) return false;
			if (!float.TryParse(floats[6], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x18)) return false;
			if (!float.TryParse(floats[7], Localisation.kENNumberStyles, Localisation.kENCultureInfo, out tempTarget._field0x1C)) return false;

			target = tempTarget;

			return true;
		}
	}
}
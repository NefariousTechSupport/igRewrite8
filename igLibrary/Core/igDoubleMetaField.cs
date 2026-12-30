/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using System.Diagnostics;

namespace igLibrary.Core
{
	public class igDoubleMetaField : igMetaField
	{
		public static igDoubleMetaField _MetaField { get; private set; } = new igDoubleMetaField();
		public override object? ReadIGZField(igIGZLoader loader) => loader._stream.ReadDouble();
		public override void WriteIGZField(igIGZSaver saver, igIGZSaver.SaverSection section, object? value) => section._sh.WriteDouble((double)value);




		/// <summary>
		/// Writes a field to an IGX file
		/// </summary>
		/// <param name="refname">The refname of the current object being written</param>
		/// <param name="saver">The IGX to write the data to</param>
		/// <param name="value">The value to write</param>
		/// <param name="attributeName">Overridable attrbute name, specify null for the default</param>
		public override void WriteIGXField(string refname, igIGXSaver saver, object? value, string? attributeName = null)
		{
			Debug.Assert(value != null);

			saver.Document.WriteAttributeString(attributeName ?? "value", Localisation.ConvertToString((double)value));
		}


		public override uint GetAlignment(IG_CORE_PLATFORM platform)
		{
			if(platform == IG_CORE_PLATFORM.IG_CORE_PLATFORM_ASPEN || platform == IG_CORE_PLATFORM.IG_CORE_PLATFORM_OSX) return 4;
			return 8;
		}
		public override uint GetSize(IG_CORE_PLATFORM platform) => 8;
		public override Type GetOutputType() => typeof(double);
		public override void DumpDefault(igArkCoreFile saver, StreamHelper sh)
		{
			sh.WriteUInt32(8);
			sh.WriteDouble((double)_default);
		}
		public override void UndumpDefault(igArkCoreFile loader, StreamHelper sh)
		{
			_default = sh.ReadDouble();
		}


		/// <summary>
		/// Sets the target variable based on the string representation of the input
		/// </summary>
		/// <param name="target">The output field</param>
		/// <param name="input">The input field</param>
		/// <returns>boolean indicating whether the input was read successfully</returns>
		public override bool SetMemoryFromString(ref object? target, string input)
		{
			if (!double.TryParse(input, Localisation.kENNumberStyles, Localisation.kENCultureInfo, out double buffer))
			{
				return false;
			}
			target = buffer;
			return true;
		}
	}
}
/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Core
{
	public class igStringMetaField : igRefMetaField
	{
		public static igStringMetaField _MetaField { get; private set; } = new igStringMetaField();
		public override object? ReadIGZField(igIGZLoader loader)
		{
			uint basePos = loader._stream.Tell();
			bool isRef = loader._runtimeFields._stringRefs.BinarySearch(basePos) >= 0;
			bool isTable = loader._runtimeFields._stringTables.BinarySearch(basePos) >= 0;

			string? data = null;
			ulong raw = loader.ReadRawOffset();

			if(isRef)
			{
				ulong offset = loader.DeserializeOffset(raw);
				loader._stream.Seek(offset);
				data = loader._stream.ReadString();
			}
			else if (isTable)
			{
				data = loader._stringList[(int)raw];
			}
			
			loader._stream.Seek(basePos + igAlchemyCore.GetPointerSize(loader._platform));

			return data;
		}
		public override void WriteIGZField(igIGZSaver saver, igIGZSaver.SaverSection section, object? value)
		{
			uint basePos = section._sh.Tell();
			
			if(value == null)
			{
				saver.WriteRawOffset(0, section);
			}
			else
			{
				igBuildDependencyAttribute? dependencyAttribute1 = GetAttribute<igBuildDependencyAttribute>();
				CBuildDependencyAttribute? dependencyAttribute2 = GetAttribute<CBuildDependencyAttribute>();
				if(dependencyAttribute1 != null) dependencyAttribute1.GenerateBuildDependancies(saver, (string)value);
				if(dependencyAttribute2 != null) dependencyAttribute2.GenerateBuildDependancies(saver, value);

				//why use string refs when you can use the string table
				//Because alchemy sucks
				if(igAlchemyCore.isPlatform64Bit(saver._platform))
				{
					int index = saver._stringList.FindIndex(x => x == (string)value);
					if(index < 0)
					{
						index = saver._stringList.Count;
						saver._stringList.Add((string)value);
					}
					saver.WriteRawOffset((ulong)index, section);
					section._runtimeFields._stringTables.Add(basePos);
				}
				else
				{
					if(!saver._stringRefList.TryGetValue((string)value, out uint offset))
					{
						igIGZSaver.SaverSection stringSection = saver.GetSaverSection(igMemoryContext.Singleton.GetMemoryPoolByName("String"));
						stringSection._sh.Seek(stringSection.FindFreeMemory((byte)((saver._version < 7) ? 1u : 2u)));
						offset = saver.SerializeOffset(stringSection._sh.Tell(), stringSection);
						saver._stringRefList.Add((string)value, offset);
						stringSection._sh.WriteString((string)value);
						stringSection.PushAlignment((saver._version < 7) ? 1u : 2u);
					}
					section._runtimeFields._stringRefs.Add(basePos);
					section._sh.WriteUInt32(offset);
				}
			}
		}


		/// <summary>
		/// Whether or not an IGX value should be written
		/// </summary>
		/// <param name="value">The value to write</param>
		public override bool ShouldWriteIGXField(object? value)
		{
			return value != null;
		}


		/// <summary>
		/// Writes a field to an IGX file
		/// </summary>
		/// <param name="refname">The refname of the current object being written</param>
		/// <param name="saver">The IGX to write the data to</param>
		/// <param name="value">The value to write</param>
		/// <param name="attributeName">Overridable attrbute name, specify null for the default</param>
		public override void WriteIGXField(string refname, igIGXSaver saver, object? value, string? attributeName = null)
		{
			saver.Document.WriteAttributeString(attributeName ?? "value", (string?)value);
		}


		public override uint GetAlignment(IG_CORE_PLATFORM platform) => igAlchemyCore.GetPointerSize(platform);
		public override uint GetSize(IG_CORE_PLATFORM platform) => igAlchemyCore.GetPointerSize(platform);
		public override Type GetOutputType() => typeof(string);
		public override void DumpDefault(igArkCoreFile saver, StreamHelper sh)
		{
			sh.WriteUInt32(4);
			saver.SaveString(sh, (string?)_default);
		}
		public override void UndumpDefault(igArkCoreFile loader, StreamHelper sh)
		{
			_default = loader.ReadString(sh);
		}


		/// <summary>
		/// Sets the target variable based on the string representation of the input
		/// </summary>
		/// <param name="target">The output field</param>
		/// <param name="input">The input field</param>
		/// <returns>boolean indicating whether the input was read successfully</returns>
		public override bool SetMemoryFromString(ref object? target, string input)
		{
			target = input;
			return true;
		}
	}
}
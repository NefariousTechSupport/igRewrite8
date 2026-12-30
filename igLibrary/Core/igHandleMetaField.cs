/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using System.Reflection;

namespace igLibrary.Core
{
	public class igHandleMetaField : igRefMetaField
	{
		public igMetaObject _metaObject;

		public override void DumpArkData(igArkCoreFile saver, StreamHelper sh)
		{
			base.DumpArkData(saver, sh);

			saver.SaveString(sh, _metaObject._name);
		}
		public override void UndumpArkData(igArkCoreFile loader, StreamHelper sh)
		{
			base.UndumpArkData(loader, sh);

			_metaObject = igArkCore.GetObjectMeta(loader.ReadString(sh));
		}
		public override object ReadIGZField(igIGZLoader loader)
		{
			if(loader._runtimeFields._handles.BinarySearch(loader._stream.Tell64()) < 0) return null;

			uint raw = loader._stream.ReadUInt32();
			if((raw & 0x80000000) != 0)
			{
				return loader._namedHandleList[(int)(raw & 0x3FFFFFFF)];
			}
			else
			{
				return loader._externalList[(int)(raw & 0x3FFFFFFF)];
			}
		}

		public override void WriteIGZField(igIGZSaver saver, igIGZSaver.SaverSection section, object? value)
		{
			if(value == null) return;

			igHandle hnd = (igHandle)value;
			bool namedExternal = hnd._alias._string != null && hnd._namespace._string != null;
			List<igHandle> handleList = null;

			if(!namedExternal) handleList = saver._externalList;
			else
			{
				//I hate this
				handleList = new List<igHandle>();
				for(int i = 0; i < saver._namedList.Count; i++)
				{
					if(!saver._namedList[i].Item2) continue;
					handleList.Add(saver._namedList[i].Item1);
				}
			}

			int handleIndex = handleList.FindIndex(x => x == hnd);
			if(handleIndex < 0)
			{
				handleIndex = handleList.Count;
				if(!namedExternal) handleList.Add(hnd);
				else               saver._namedList.Add((hnd, true));
			}
			section._runtimeFields._handles.Add(section._sh.Tell64());
			if(namedExternal) section._sh.WriteUInt32(0x80000000u | (uint)handleIndex);
			else              section._sh.WriteUInt32((uint)handleIndex);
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
			igHandle? handle = (igHandle?)value;
			saver.Document.WriteAttributeString(attributeName ?? "ref", handle?.ToString() ?? "null");
		}


		public override Type GetOutputType() => typeof(igHandle);


		/// <summary>
		/// Sets the target variable based on the string representation of the input
		/// </summary>
		/// <param name="target">The output field</param>
		/// <param name="input">The input field</param>
		/// <returns>boolean indicating whether the input was read successfully</returns>
		public override bool SetMemoryFromString(ref object? target, string input)
		{
			target = new igHandle(input);
			return true;
		}
	}
}
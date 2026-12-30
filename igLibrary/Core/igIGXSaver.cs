/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/

using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;


namespace igLibrary.Core
{
	public class igIGXSaver
	{
		public enum IGXSaverError
		{
			Success,
			XmlSyntaxError,
		}


		public XmlWriter Document
		{
			get
			{
				Debug.Assert(_document != null);
				return _document;
			}
		}


		XmlWriter? _document;
		igObjectDirectory? _directory;
		Dictionary<igObject, string> _objects = new Dictionary<igObject, string>();
		LinkedList<(string refname, igObject obj)> _queuedObjects = new LinkedList<(string, igObject)>();


		public void WriteFile(igObjectDirectory dir, string path)
		{
			FileStream fs = File.Create(path);
			WriteFile(dir, fs);
			fs.Close();
		}


		public void WriteFile(igObjectDirectory dir, Stream dst)
		{
			_directory = dir;
			_document = XmlWriter.Create(dst);
			_document.WriteStartElement("igx");

			for (int o = 0; o < dir._objectList._count; o++)
			{
				AddObjectToQueue(dir._nameList![o]._string, dir._objectList[o]);
			}

			while (_queuedObjects.First != null)
			{
				WriteObject(
					_queuedObjects.First.Value.refname,
					_queuedObjects.First.Value.obj,
					dir._objectList.Contains(_queuedObjects.First.Value.obj)
				);
			}

			_document.WriteEndElement(); // igx
		}


		public void WriteObjectRef(string refname, igObject? obj)
		{
			Debug.Assert(_document != null);
			Debug.Assert(_directory != null);

			if (obj == null)
			{
				return;
			}

			string? qualifiedRefName = null;

			if (qualifiedRefName == null && _objects.TryGetValue(obj, out string? writtenName))
			{
				qualifiedRefName = "this." + writtenName;
			}

			if (qualifiedRefName == null)
			{
				igExternalReferenceSystem.Singleton._globalSet.MakeReference(obj, null, out igHandleName name);
				if(name._ns._hash != 0)
				{
					// We found an external
					qualifiedRefName = name._ns._string + "." + name._name._string;
				}
			}

			if (qualifiedRefName == null)
			{
				igHandle hnd = igObjectHandleManager.Singleton.GetHandle(obj);
				if (hnd != null && hnd._namespace._hash != _directory._name._hash)
				{
					// We found an external
					qualifiedRefName = hnd._namespace._string + "." + hnd._alias._string;
				}
			}

			if (qualifiedRefName == null)
			{
				qualifiedRefName = "this." + refname;
				AddObjectToQueue(refname, obj);
			}

			_document.WriteAttributeString("refname", qualifiedRefName);
		}


		private void AddObjectToQueue(string refname, igObject obj)
		{
			_queuedObjects.AddLast((refname, obj));
			_objects.Add(obj, refname);
		}


		private void WriteObject(string refname, igObject obj, bool root = false)
		{
			Debug.Assert(_document != null);

			_document.WriteStartElement("object");
			_document.WriteAttributeString("refname", refname);
			_document.WriteAttributeString("type", obj.GetMeta()._name);
			if (root)
			{
				_document.WriteAttributeString("root", root.ToString());
			}

			if (obj is IigDataList dataList)
			{
				_document.WriteAttributeString("count", dataList.GetCount().ToString());

				igMetaField? itemField = obj.GetMeta().GetFieldByName("_data");
				FieldInfo? itemFieldInfo = itemField?._fieldHandle;

				if (itemField != null && itemFieldInfo != null)
				{
					for (int l = 0; l < dataList.GetCount(); l++)
					{
						_document.WriteStartElement("listitem");
						itemField.WriteIGXField(refname + "_" + l.ToString(), this, itemFieldInfo.GetValue(obj));
						_document.WriteEndElement(); // listitem
					}
				}
			}
			else if (obj is IigHashTable hashTable)
			{
				_document.WriteAttributeString("count", hashTable.GetHashItemCount().ToString());

				igMetaField keyField   = hashTable.GetKeyElementType();
				igMetaField valueField = hashTable.GetValueElementType();

				FieldInfo?   keyFieldInfo =   keyField._fieldHandle;
				FieldInfo? valueFieldInfo = valueField._fieldHandle;

				if (keyFieldInfo != null && valueFieldInfo != null)
				{
					for (int l = 0; l < hashTable.GetHashItemCount(); l++)
					{
						_document.WriteStartElement("dictitem");
						  keyField.WriteIGXField(refname + $"dictitemkey{l}",   this,   keyFieldInfo.GetValue(obj), "key");
						valueField.WriteIGXField(refname + $"dictitemvalue{l}", this, valueFieldInfo.GetValue(obj));
						_document.WriteEndElement(); // dictitem
					}
				}
			}
			else
			{
				// Normal objects

				igMetaObject metaObject = obj.GetMeta();

				for (int f = 0; f < metaObject._metaFields.Count; f++)
				{
					igMetaField metaField = metaObject._metaFields[f];

					if (metaField is igStaticMetaField)        continue;
					if (metaField is igPropertyFieldMetaField) continue;
					if (!metaField._properties._persistent)    continue;

					FieldInfo? field = metaField._fieldHandle;
					if (field == null)
					{
						continue;
					}

					if (metaField.ShouldWriteIGXField(field.GetValue(obj)))
					{
						_document.WriteStartElement("var");
						_document.WriteAttributeString("name", metaField._fieldName);
						metaField.WriteIGXField(refname, this, field.GetValue(obj));
						_document.WriteEndElement(); // var
					}
				}
			}

			_document.WriteEndElement(); // object
		}
	}
}
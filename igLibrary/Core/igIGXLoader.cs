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
using System.Reflection.Metadata;
using System.Xml;
using System.Xml.Linq;


namespace igLibrary.Core
{
	public class igIGXLoader
	{
		public enum IGXLoaderError
		{
			Success,
			XmlSyntaxError,
			MissingRootNode,
			InvalidRootNode,
			ExpectedObjectNode,
			ObjectMissingRefNameAttribute,
			ObjectMissingTypeAttribute,
			ObjectInvalidTypeAttribute,
			ObjectDuplicateRefName,
			FieldUnexpectedNode,
			FieldMissingNameAttribute,
			FieldInvalidNameAttribute,
			FieldMissingValueAttribute,
			FieldMultipleValueAttributes,
			FieldInvalidValueAttribute,
			FieldReferencedNonExistentObject,
			FieldUnexpectedListItem,
			FieldUnexpectedDictItem,
			FieldDictItemMissingKey,
			InvalidBoolAttribute,
		}


		XDocument? _document;
		igObjectDirectory? _directory;
		Dictionary<string, igObject> _objects = new Dictionary<string, igObject>();


		private IGXLoaderError LogError(IGXLoaderError error, XObject element, string path)
		{
			IXmlLineInfo lineInfo = element;
			if (lineInfo.HasLineInfo())
			{
				Logging.Error("Encountered error {0} at {1}:{2}:{3}", error, path, lineInfo.LineNumber, lineInfo.LinePosition);
			}
			else
			{
				Logging.Error("Encountered error {0} at {1}", error, path);
			}
			return error;
		}


		/// <summary>
		/// Reads an IGX file into an <c>igObjectDirectory</c>
		/// </summary>
		/// <param name="dir"></param>
		/// <param name="path"></param>
		public void ReadFile(igObjectDirectory dir, string path)
		{
			igFile file = new igFile();
			file.Open(path);
			dir._fd = file._file;
			_directory = dir;

			ReadFileInternal(path);
		}


		/// <summary>
		/// Reads an IGX file into an <c>igObjectDirectory</c>
		/// </summary>
		private IGXLoaderError ReadFileInternal(in string path)
		{
			Debug.Assert(_directory != null);

			_document = XDocument.Load(_directory._fd._handle, LoadOptions.PreserveWhitespace | LoadOptions.SetLineInfo);
			_directory._useNameList = true;
			_directory._nameList = new igNameList();

			if (_document.Root == null)
			{
				return LogError(IGXLoaderError.MissingRootNode, _document, path);
			}

			if (_document.Root.Name != "igx")
			{
				return LogError(IGXLoaderError.InvalidRootNode, _document.Root, path);
			}

			igMemoryPool? pool = igMemoryContext.Singleton.GetMemoryPoolByName("Default");
			Debug.Assert(pool != null);

			// Pass 1: Set up types
			foreach (XElement objectElem in _document.Root.Elements())
			{
				if (objectElem.Name != "object")
				{
					return LogError(IGXLoaderError.ExpectedObjectNode, objectElem, path);
				}

				XAttribute? typeAttr = objectElem.Attribute("type");
				if (typeAttr == null)
				{
					return LogError(IGXLoaderError.ObjectMissingTypeAttribute, objectElem, path);
				}
				igMetaObject? type = igArkCore.GetObjectMeta(typeAttr.Value);
				if (type == null)
				{
					return LogError(IGXLoaderError.ObjectInvalidTypeAttribute, typeAttr, path);
				}

				type.GatherDependancies();
			}

			igArkCore.FlushPendingTypes();

			// Pass 2: Instantiate
			foreach (XElement objectElem in _document.Root.Elements())
			{
				if (objectElem.Name != "object")
				{
					return LogError(IGXLoaderError.ExpectedObjectNode, objectElem, path);
				}

				XAttribute? refnameAttr = objectElem.Attribute("refname");
				if (refnameAttr == null)
				{
					return LogError(IGXLoaderError.ObjectMissingRefNameAttribute, objectElem, path);
				}

				// Already did type checks in Pass 1
				XAttribute? typeAttr = objectElem.Attribute("type");
				Debug.Assert(typeAttr != null);
				igMetaObject? type = igArkCore.GetObjectMeta(typeAttr.Value);
				Debug.Assert(type != null);

				XAttribute? rootAttr = objectElem.Attribute("root");
				bool root = false;
				if (rootAttr != null && !bool.TryParse(rootAttr.Value, out root))
				{
					return LogError(IGXLoaderError.InvalidBoolAttribute, rootAttr, path);
				}

				igObject obj = type.ConstructInstance(pool);
				if (!_objects.TryAdd(refnameAttr.Value, obj))
				{
					return LogError(IGXLoaderError.ObjectDuplicateRefName, refnameAttr, path);
				}

				if (root)
				{
					_directory._objectList.Append(obj);
					_directory._nameList.Append(new igName(refnameAttr.Value));
				}
			}

			// Pass 2: Read fields
			foreach (XElement objectElem in _document.Root.Elements())
			{
				XAttribute? refnameAttr = objectElem.Attribute("refname")!;
				// We already read it once so it's bound to exist
				Debug.Assert(refnameAttr != null);

				igObject obj = _objects[refnameAttr.Value];
				igMetaObject meta = obj.GetMeta();

				foreach (XElement fieldElem in objectElem.Elements())
				{
					if (fieldElem.Name == "var")
					{
						XAttribute? fieldNameAttr = fieldElem.Attribute("name");
						if (fieldNameAttr == null)
						{
							return LogError(IGXLoaderError.FieldMissingNameAttribute, objectElem, path);
						}

						igMetaField? field = meta.GetFieldByName(fieldNameAttr.Value);
						if (field == null)
						{
							return LogError(IGXLoaderError.FieldInvalidNameAttribute, fieldNameAttr, path);
						}

						XAttribute? valueAttr = fieldElem.Attribute("value");
						XAttribute? refAttr = fieldElem.Attribute("ref");
						if (refAttr != null && valueAttr != null)
						{
							return LogError(IGXLoaderError.FieldMultipleValueAttributes, fieldElem, path);
						}

						XAttribute? attribute = valueAttr ?? refAttr;

						// Attrbute might be null, in which case there's no value.
						if (attribute != null)
						{
							IGXLoaderError err = ReadField(attribute.Value, field, out object? value, path, attribute);
							if (err != IGXLoaderError.Success)
							{
								return err;
							}

							field._fieldHandle!.SetValue(obj, value);
						}
					}
					else if (fieldElem.Name == "listitem")
					{
						if (obj is not IigDataList dataList)
						{
							return LogError(IGXLoaderError.FieldUnexpectedListItem, fieldElem, path);
						}
						igMemoryRefMetaField? dataField = meta.GetFieldByName("_data") as igMemoryRefMetaField;
						Debug.Assert(dataField != null);

						XAttribute? valueAttr = fieldElem.Attribute("value");
						XAttribute? refAttr = fieldElem.Attribute("ref");
						if (refAttr == null && valueAttr == null)
						{
							return LogError(IGXLoaderError.FieldMissingValueAttribute, fieldElem, path);
						}
						if (refAttr != null && valueAttr != null)
						{
							return LogError(IGXLoaderError.FieldMultipleValueAttributes, fieldElem, path);
						}

						XAttribute? attribute = valueAttr ?? refAttr;
						Debug.Assert(attribute != null);

						IGXLoaderError err = ReadField(attribute.Value, dataField._memType, out object? value, path, attribute);
						if (err != IGXLoaderError.Success)
						{
							return err;
						}

						dataList.Append(value);
					}
					else if (fieldElem.Name == "dictitem")
					{
						if (obj is not IigHashTable hashTable)
						{
							return LogError(IGXLoaderError.FieldUnexpectedDictItem, fieldElem, path);
						}
						igMemoryRefMetaField? valuesField = meta.GetFieldByName("_values") as igMemoryRefMetaField;
						igMemoryRefMetaField? keysField   = meta.GetFieldByName("_keys") as igMemoryRefMetaField;
						Debug.Assert(valuesField != null);
						Debug.Assert(keysField   != null);

						XAttribute? keyAttr   = fieldElem.Attribute("key");
						XAttribute? valueAttr = fieldElem.Attribute("value");
						XAttribute? refAttr   = fieldElem.Attribute("ref");
						if (keyAttr == null && keyAttr == null)
						{
							return LogError(IGXLoaderError.FieldDictItemMissingKey, fieldElem, path);
						}
						if (refAttr == null && valueAttr == null)
						{
							return LogError(IGXLoaderError.FieldMissingValueAttribute, fieldElem, path);
						}
						if (refAttr != null && valueAttr != null)
						{
							return LogError(IGXLoaderError.FieldMultipleValueAttributes, fieldElem, path);
						}

						XAttribute? valueAttribute = valueAttr ?? refAttr;
						Debug.Assert(valueAttribute != null);

						IGXLoaderError err = ReadField(valueAttribute.Value, valuesField._memType, out object? value, path, valueAttribute);
						if (err != IGXLoaderError.Success)
						{
							return err;
						}

						err = ReadField(keyAttr.Value, keysField._memType, out object? key, path, keyAttr);
						if (err != IGXLoaderError.Success)
						{
							return err;
						}

						Debug.Assert(key != null);

						hashTable.Add(key, value);
					}
					else if (fieldElem.Name == "comment")
					{
						// Nothing to do...
					}
					else
					{
						return LogError(IGXLoaderError.FieldUnexpectedNode, fieldElem, path);
					}
				}
			}

			return IGXLoaderError.Success;
		}


		private IGXLoaderError ReadField(string valueString, igMetaField fieldType, out object? value, in string path, XObject xmlObject)
		{
			value = null;

			if (fieldType is igObjectRefMetaField || fieldType is igHandleMetaField)
			{
				igHandle? referencedHandle = null;
				igObject? referencedObject = null;
				if (valueString.StartsWith("this."))
				{
					if (!_objects.TryGetValue(valueString.Substring(5), out referencedObject))
					{
						return LogError(IGXLoaderError.FieldReferencedNonExistentObject, xmlObject, path);
					}
				}
				else
				{
					referencedHandle = igObjectHandleManager.Singleton.LookupHandle(new igHandleName(valueString));
					referencedObject = referencedHandle.GetObjectAlias<igObject>();
				}

				if (fieldType is igObjectRefMetaField)
				{
					value = referencedObject;
				}
				else if (fieldType is igHandleMetaField)
				{
					value = referencedHandle;
				}
			}
			else
			{
				bool successful = fieldType.SetMemoryFromString(ref value, valueString);
				if (!successful)
				{
					return LogError(IGXLoaderError.FieldInvalidValueAttribute, xmlObject, path);
				}
			}

			return IGXLoaderError.Success;
		}
	}
}
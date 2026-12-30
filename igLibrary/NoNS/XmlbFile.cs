/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using System.Xml;

namespace igLibrary
{
	/// <summary>
	/// proprietary binary Xml file format
	/// </summary>
	public class XmlbFile
	{
		private const uint kLEMagicCookie = 0xB1110000;
		private const uint kBEMagicCookie = 0x000011B1;

		private StreamHelper _sh;
		private igFileDescriptor _fd;
		private XmlDocument _doc;


		/// <summary>
		/// Constructor
		/// </summary>
		public XmlbFile()
		{
		}


		/// <summary>
		/// Reads an xmlb file
		/// </summary>
		/// <param name="path">The file path</param>
		/// <returns>an <c>XmlDocument</c> if the file was read properly, else null</returns>
		public XmlDocument? ReadFile(string path)
		{
			igFile file = new igFile();
			file.Open(path);
			_fd = file._file;
			_sh = new StreamHelper(_fd._handle);
			_doc = new XmlDocument();

			if (ReadFileInternal())
			{
				return _doc;
			}
			else
			{
				return null;
			}
		}


		/// <summary>
		/// Reads an xmlb file
		/// </summary>
		/// <returns>Whether the file was read successfully</returns>
		private bool ReadFileInternal()
		{
			_sh._endianness = StreamHelper.Endianness.Big;
			_sh.Seek(0);

			uint magic = _sh.ReadUInt32();

			if (magic == kLEMagicCookie)
			{
				_sh._endianness = StreamHelper.Endianness.Little;
			}
			else if (magic == kBEMagicCookie)
			{
				_sh._endianness = StreamHelper.Endianness.Big;
			}
			else
			{
				return false;
			}

			uint version = _sh.ReadUInt32();
			if (version != 1)
			{
				return false;
			}

			ReadElement(_doc);

			return true;
		}


		/// <summary>
		/// Reads a string from the xmlb file
		/// </summary>
		/// <returns>The string</returns>
		private string ReadXmlbString()
		{
			uint offset = _sh.ReadUInt32();
			uint end = _sh.Tell();

			_sh.Seek(offset);
			string str = _sh.ReadString();

			_sh.Seek(end);
			return str;
		}


		/// <summary>
		/// Reads an xml element from the current position in the stream
		/// </summary>
		/// <param name="parent">The parent xml node to add this element to</param>
		private void ReadElement(XmlNode parent)
		{
			string name = ReadXmlbString();
			int nextSibling = _sh.ReadInt32();
			int firstChild  = _sh.ReadInt32();
			uint numAttributes = _sh.ReadUInt32();

			XmlElement element = _doc.CreateElement(name);

			for (uint a = 0; a < numAttributes; a++)
			{
				string attributeName = ReadXmlbString();
				string attributeValue = ReadXmlbString();
				XmlAttribute attribute = _doc.CreateAttribute(attributeName);
				attribute.Value = attributeValue;
				element.Attributes.Append(attribute);
			}

			parent.AppendChild(element);
			if (nextSibling >= 0)
			{
				_sh.Seek(nextSibling);
				ReadElement(parent);
			}
			if (firstChild >= 0)
			{
				_sh.Seek(firstChild);
				ReadElement(element);
			}
		}
	}
}
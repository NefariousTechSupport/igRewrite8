/*
	Copyright (c) 2022-2026, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Core
{
	public class igIGXObjectLoader : igObjectLoader
	{
		public override string GetLoaderExtension() => "igx";
		public override string GetLoaderName() => "Alchemy XML";
		public override string GetLoaderType() => "Alchemy";
		public override uint GetTestFileMemorySize() => 6;
		public override void ReadFile(igObjectDirectory dir, string filePath, igBlockingType blockingType)
		{
			igIGXLoader loader = new igIGXLoader();
			dir._type = igObjectDirectory.FileType.kIGX;
			loader.ReadFile(dir, filePath);
		}
	}
}
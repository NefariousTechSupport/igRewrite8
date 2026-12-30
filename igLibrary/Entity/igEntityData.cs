/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Entity
{
	// inherits from igDynamicObject in SSF and inherits from igObject after SSF.
	// just always inherit from igDynamicObject
	public class igEntityData : igDynamicObject
	{
		public igObject _componentData;
		public float _scale;
	}
}
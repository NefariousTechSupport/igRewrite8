/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


using igLibrary.Entity;

namespace igLibrary
{
	public class CEntityComponentData : igComponentData
	{
		// _isEnabled initially was here in Swap Force but got moved to igComponentData
		public bool _wasEnabled = true;
	}
}
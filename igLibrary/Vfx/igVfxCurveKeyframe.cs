/*
	Copyright (c) 2022-2025, The igLibrary Contributors.
	igLibrary and its libraries are free software: You can redistribute it and
	its libraries under the terms of the Apache License 2.0 as published by
	The Apache Software Foundation.
	Please see the LICENSE file for more details.
*/


namespace igLibrary.Vfx
{
	[igStruct]
	public struct igVfxCurveKeyframe
	{
		// After Swap-Force, the 5 floats were turned into sbytes, and the
		// _range and _linear fields were added, presumably to allow for more
		// mileage from sbytes, we're currently storing both but in the future
		// we should just use the Swap-Force version and convert to and fro when
		// serialising/deserialising.

		// Struct in Swap-Force

		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSwapForce, "_x")]
		public float _x_uncompressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSwapForce, "_y")]
		public float _y_uncompressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSwapForce, "_variance")]
		public float _variance_uncompressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSwapForce, "_data1")]
		public float _data1_uncompressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSwapForce, "_data2")]
		public float _data2_uncompressed;

		// Struct after Swap-Force

		public float _range;
		public bool _linear;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSuperchargers, "_x")]
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersImaginators,   "_x")]
		public sbyte _x_compressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSuperchargers, "_y")]
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersImaginators,   "_y")]
		public sbyte _y_compressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSuperchargers, "_variance")]
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersImaginators,   "_variance")]
		public sbyte _variance_compressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSuperchargers, "_data1")]
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersImaginators,   "_data1")]
		public sbyte _data1_compressed;
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersSuperchargers, "_data2")]
		[igSerialiseAs(igArkCore.EGame.EV_SkylandersImaginators,   "_data2")]
		public sbyte _data2_compressed;
	}
}
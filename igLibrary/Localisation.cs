using System.Globalization;
using System.Runtime.CompilerServices;


namespace igLibrary
{
	/// <summary>
	/// Localisation constatants
	/// </summary>
	internal static class Localisation
	{
		// These exist to fix #102, otherwise people in other countries may get weird bugs
		public const NumberStyles kENNumberStyles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign; 
		public static readonly CultureInfo kENCultureInfo = CultureInfo.CreateSpecificCulture("en");

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(byte value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(sbyte value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(ushort value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(short value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(uint value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(int value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(ulong value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(long value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(float value)
		{
			return value.ToString(kENCultureInfo);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static string ConvertToString(double value)
		{
			return value.ToString("0.00000000", kENCultureInfo);
		}
	}
}
// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi;

using time = time_package;
using conv = global::go.github.com.go_openapi.swag.conv_package;
using global::go.github.com.go_openapi.swag;

partial class swag_package {

public static bool IsFloat64AJSONInteger(float64 f) { return conv.IsFloat64AJSONInteger(f); }

public static (bool, error) ConvertBool(@string str) { return conv.ConvertBool(str); }

public static (float32, error) ConvertFloat32(@string str) { return conv.ConvertFloat<float32>(str); }

public static (float64, error) ConvertFloat64(@string str) { return conv.ConvertFloat<float64>(str); }

public static (int8, error) ConvertInt8(@string str) { return conv.ConvertInteger<int8>(str); }

public static (int16, error) ConvertInt16(@string str) { return conv.ConvertInteger<int16>(str); }

public static (int32, error) ConvertInt32(@string str) { return conv.ConvertInteger<int32>(str); }

public static (int64, error) ConvertInt64(@string str) { return conv.ConvertInteger<int64>(str); }

public static (uint8, error) ConvertUint8(@string str) { return conv.ConvertUinteger<uint8>(str); }

public static (uint16, error) ConvertUint16(@string str) { return conv.ConvertUinteger<uint16>(str); }

public static (uint32, error) ConvertUint32(@string str) { return conv.ConvertUinteger<uint32>(str); }

public static (uint64, error) ConvertUint64(@string str) { return conv.ConvertUinteger<uint64>(str); }

public static @string FormatBool(bool value) { return conv.FormatBool(value); }

public static @string FormatFloat32(float32 value) { return conv.FormatFloat(value); }

public static @string FormatFloat64(float64 value) { return conv.FormatFloat(value); }

public static @string FormatInt8(int8 value) { return conv.FormatInteger(value); }

public static @string FormatInt16(int16 value) { return conv.FormatInteger(value); }

public static @string FormatInt32(int32 value) { return conv.FormatInteger(value); }

public static @string FormatInt64(int64 value) { return conv.FormatInteger(value); }

public static @string FormatUint8(uint8 value) { return conv.FormatUinteger(value); }

public static @string FormatUint16(uint16 value) { return conv.FormatUinteger(value); }

public static @string FormatUint32(uint32 value) { return conv.FormatUinteger(value); }

public static @string FormatUint64(uint64 value) { return conv.FormatUinteger(value); }

public static ж<@string> String(@string v) { return conv.Pointer(v); }

public static @string StringValue(ж<@string> v) { return conv.Value(v); }

public static slice<ж<@string>> StringSlice(slice<@string> src) { return conv.PointerSlice(src); }

public static slice<@string> StringValueSlice(slice<ж<@string>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<@string>> StringMap(map<@string, @string> src) { return conv.PointerMap(src); }

public static map<@string, @string> StringValueMap(map<@string, ж<@string>> src) { return conv.ValueMap(src); }

public static ж<bool> Bool(bool v) { return conv.Pointer(v); }

public static bool BoolValue(ж<bool> v) { return conv.Value(v); }

public static slice<ж<bool>> BoolSlice(slice<bool> src) { return conv.PointerSlice(src); }

public static slice<bool> BoolValueSlice(slice<ж<bool>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<bool>> BoolMap(map<@string, bool> src) { return conv.PointerMap(src); }

public static map<@string, bool> BoolValueMap(map<@string, ж<bool>> src) { return conv.ValueMap(src); }

public static ж<nint> Int(nint v) { return conv.Pointer(v); }

public static nint IntValue(ж<nint> v) { return conv.Value(v); }

public static slice<ж<nint>> IntSlice(slice<nint> src) { return conv.PointerSlice(src); }

public static slice<nint> IntValueSlice(slice<ж<nint>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<nint>> IntMap(map<@string, nint> src) { return conv.PointerMap(src); }

public static map<@string, nint> IntValueMap(map<@string, ж<nint>> src) { return conv.ValueMap(src); }

public static ж<int32> Int32(int32 v) { return conv.Pointer(v); }

public static int32 Int32Value(ж<int32> v) { return conv.Value(v); }

public static slice<ж<int32>> Int32Slice(slice<int32> src) { return conv.PointerSlice(src); }

public static slice<int32> Int32ValueSlice(slice<ж<int32>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<int32>> Int32Map(map<@string, int32> src) { return conv.PointerMap(src); }

public static map<@string, int32> Int32ValueMap(map<@string, ж<int32>> src) { return conv.ValueMap(src); }

public static ж<int64> Int64(int64 v) { return conv.Pointer(v); }

public static int64 Int64Value(ж<int64> v) { return conv.Value(v); }

public static slice<ж<int64>> Int64Slice(slice<int64> src) { return conv.PointerSlice(src); }

public static slice<int64> Int64ValueSlice(slice<ж<int64>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<int64>> Int64Map(map<@string, int64> src) { return conv.PointerMap(src); }

public static map<@string, int64> Int64ValueMap(map<@string, ж<int64>> src) { return conv.ValueMap(src); }

public static ж<uint16> Uint16(uint16 v) { return conv.Pointer(v); }

public static uint16 Uint16Value(ж<uint16> v) { return conv.Value(v); }

public static slice<ж<uint16>> Uint16Slice(slice<uint16> src) { return conv.PointerSlice(src); }

public static slice<uint16> Uint16ValueSlice(slice<ж<uint16>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<uint16>> Uint16Map(map<@string, uint16> src) { return conv.PointerMap(src); }

public static map<@string, uint16> Uint16ValueMap(map<@string, ж<uint16>> src) { return conv.ValueMap(src); }

public static ж<nuint> Uint(nuint v) { return conv.Pointer(v); }

public static nuint UintValue(ж<nuint> v) { return conv.Value(v); }

public static slice<ж<nuint>> UintSlice(slice<nuint> src) { return conv.PointerSlice(src); }

public static slice<nuint> UintValueSlice(slice<ж<nuint>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<nuint>> UintMap(map<@string, nuint> src) { return conv.PointerMap(src); }

public static map<@string, nuint> UintValueMap(map<@string, ж<nuint>> src) { return conv.ValueMap(src); }

public static ж<uint32> Uint32(uint32 v) { return conv.Pointer(v); }

public static uint32 Uint32Value(ж<uint32> v) { return conv.Value(v); }

public static slice<ж<uint32>> Uint32Slice(slice<uint32> src) { return conv.PointerSlice(src); }

public static slice<uint32> Uint32ValueSlice(slice<ж<uint32>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<uint32>> Uint32Map(map<@string, uint32> src) { return conv.PointerMap(src); }

public static map<@string, uint32> Uint32ValueMap(map<@string, ж<uint32>> src) { return conv.ValueMap(src); }

public static ж<uint64> Uint64(uint64 v) { return conv.Pointer(v); }

public static uint64 Uint64Value(ж<uint64> v) { return conv.Value(v); }

public static slice<ж<uint64>> Uint64Slice(slice<uint64> src) { return conv.PointerSlice(src); }

public static slice<uint64> Uint64ValueSlice(slice<ж<uint64>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<uint64>> Uint64Map(map<@string, uint64> src) { return conv.PointerMap(src); }

public static map<@string, uint64> Uint64ValueMap(map<@string, ж<uint64>> src) { return conv.ValueMap(src); }

public static ж<float32> Float32(float32 v) { return conv.Pointer(v); }

public static float32 Float32Value(ж<float32> v) { return conv.Value(v); }

public static slice<ж<float32>> Float32Slice(slice<float32> src) { return conv.PointerSlice(src); }

public static slice<float32> Float32ValueSlice(slice<ж<float32>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<float32>> Float32Map(map<@string, float32> src) { return conv.PointerMap(src); }

public static map<@string, float32> Float32ValueMap(map<@string, ж<float32>> src) { return conv.ValueMap(src); }

public static ж<float64> Float64(float64 v) { return conv.Pointer(v); }

public static float64 Float64Value(ж<float64> v) { return conv.Value(v); }

public static slice<ж<float64>> Float64Slice(slice<float64> src) { return conv.PointerSlice(src); }

public static slice<float64> Float64ValueSlice(slice<ж<float64>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<float64>> Float64Map(map<@string, float64> src) { return conv.PointerMap(src); }

public static map<@string, float64> Float64ValueMap(map<@string, ж<float64>> src) { return conv.ValueMap(src); }

public static ж<time.Time> Time(time.Time v) { return conv.Pointer(v); }

public static time.Time TimeValue(ж<time.Time> v) { return conv.Value(v); }

public static slice<ж<time.Time>> TimeSlice(slice<time.Time> src) { return conv.PointerSlice(src); }

public static slice<time.Time> TimeValueSlice(slice<ж<time.Time>> src) { return conv.ValueSlice(src); }

public static map<@string, ж<time.Time>> TimeMap(map<@string, time.Time> src) { return conv.PointerMap(src); }

public static map<@string, time.Time> TimeValueMap(map<@string, ж<time.Time>> src) { return conv.ValueMap(src); }

} // end swag_package

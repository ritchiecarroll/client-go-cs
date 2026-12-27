// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag;

partial class pools_package {

internal const bool debugBuild = false;

public const bool DebugBuild = /* debugBuild */ false;

partial struct tracker<T> {
}

internal static void register⁔<T>(/*this*/ tracker<T> _) { }

internal static void onBorrow⁔<T>(/*this*/ tracker<T> _Δp0, ж<T> _Δp1) { }

internal static void onRedeem⁔<T>(/*this*/ tracker<T> _Δp0, ж<T> _Δp1) { }

internal static Action borrowRedeemer⁔<T>(/*this*/ tracker<T> _Δp0, ж<T> _Δp1, Action cached) { return cached; }

public static bool AssertNoLeaks(TB _) { return true; }

public static void ResetTracking() { }

} // end pools_package

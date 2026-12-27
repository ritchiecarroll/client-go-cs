// Copyright 2013 Google Inc. All Rights Reserved.
// Copyright 2022 The Kubernetes Authors.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

namespace go.k8s.io.klog.v2.@internal;

using strings = strings_package;

partial class severity_package {

partial struct Severity /*num:int32*/;

public static Severity InfoLog => /* iota */ 0;
public static Severity WarningLog => 1;
public static Severity ErrorLog => 2;
public static Severity FatalLog => 3;
public static UntypedInt NumSeverity => 4;

public static readonly @string Char = "IWEF"u8;

public static readonly ж<slice<@string>> ᏑName = new StaticBox<slice<@string>>(new golib.SparseArray<@string>{
    [InfoLog] = "INFO",
    [WarningLog] = "WARNING",
    [ErrorLog] = "ERROR",
    [FatalLog] = "FATAL"
}.slice());
public static ref slice<@string> Name => ref ((StaticBox<slice<@string>>)ᏑName).ValueSlot;

public static (Severity, bool) ByName(@string s) {
    s = strings.ToUpper(s);
    foreach (var (i, name) in range(Name)) {
        if (name == s) {
            return ((Severity)(int32)i, true);
        }
    }
    return (0, false);
}

} // end severity_package

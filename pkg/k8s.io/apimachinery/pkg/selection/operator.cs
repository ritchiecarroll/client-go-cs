/*
Copyright 2016 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg;

partial class selection_package {

partial struct Operator /*@string*/;

public static readonly Operator DoesNotExist = "!"u8;
public static readonly Operator ΔEquals = "="u8;
public static readonly Operator DoubleEquals = "=="u8;
public static readonly Operator In = "in"u8;
public static readonly Operator NotEquals = "!="u8;
public static readonly Operator NotIn = "notin"u8;
public static readonly Operator Exists = "exists"u8;
public static readonly Operator GreaterThan = "gt"u8;
public static readonly Operator LessThan = "lt"u8;

} // end selection_package

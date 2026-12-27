/*
Copyright 2021 The Kubernetes Authors.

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

global using Logger = go.github.com.go_logr.logr_package.Logger;
global using LogSink = go.github.com.go_logr.logr_package.LogSink;
global using RuntimeInfo = go.github.com.go_logr.logr_package.RuntimeInfo;

namespace go.k8s.io.klog.v2;

using logr = github.com.go_logr.logr_package;
using github.com.go_logr;

partial class klog_package {

public static readonly ж<Func<logr.LogSink, logr.Logger>> ᏑNew = new StaticBox<Func<logr.LogSink, logr.Logger>>(logr.New);
public static ref Func<logr.LogSink, logr.Logger> New => ref ((StaticBox<Func<logr.LogSink, logr.Logger>>)ᏑNew).ValueSlot;

} // end klog_package
